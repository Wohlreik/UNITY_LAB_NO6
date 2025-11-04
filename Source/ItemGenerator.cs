using System.Collections.Generic;

using UnityEngine;

public class ItemGenerator : MonoBehaviour {
	[SerializeField] private List<ItemProbability> itemFactoriesProb = new();

	[SerializeField] private float spawnInterval = 10F;
	[SerializeField] [Range(0, 100)] private int dropProbability;
	
	[HideInInspector] public bool isSpawning = true;
	
	private readonly List<ItemFactory> _itemFactories = new();

	private float _timer;
	
	private void Start() {
		float probabilitySum = default;
		foreach (var item in itemFactoriesProb) {
			probabilitySum += item.probability;
		}
		foreach (var item in itemFactoriesProb) {
			item.probability = Mathf.Floor(item.probability / probabilitySum * 100);
		}
		foreach (var item in itemFactoriesProb) {
			_itemFactories.Add(item.factory);
		}
	}

	private void Update() {
		_timer += Time.deltaTime;
		if (isSpawning && _timer > spawnInterval) {
			_timer = 0F;
			SpawnRandomItem();
		}
	}

	private int GetRandomFactory() {
		float probability = Random.Range(0.0F, 1.0F);
		return probability switch {
			<= 0.1F => 0,
			<= 0.4F and > 0.1F => 1,
			<= 0.7F and > 0.4F => 2,
			<= 0.9F and > 0.7F => 3,
			<= 1F and > 0.9F => 4,
			_ => default
		};
	}
	
	public void SpawnRandomItem() {
		ItemFactory factory = _itemFactories[GetRandomFactory()];
		IItem item = factory.GetItem();
		Vector3 direction = new(Random.insideUnitCircle.x, 1F, Random.insideUnitCircle.y);
		direction = direction.normalized * Random.Range(3, 6);
		Vector3 position = new Vector3(Random.Range(-20F, 20F), 0F, Random.Range(-20F, 20F)) + direction;
		position.y = 1.25F;
		item.SetPosition(position);
	}

	public void SpawnRandomItemAt(Vector3 spawnPosition) {
		int isDrop = Random.Range(0, 100);
		if (isDrop > dropProbability) {
			return;
		}
		ItemFactory factory = _itemFactories[GetRandomFactory()];
		IItem item = factory.GetItem();
		Vector3 direction = new(Random.insideUnitCircle.x, 1F, Random.insideUnitCircle.y);
		direction = direction.normalized * Random.Range(3, 6);
		Vector3 position = new Vector3(spawnPosition.x, 0F, spawnPosition.z) + direction;
		position.y = 1.25F;
		item.SetPosition(position);
	}
}