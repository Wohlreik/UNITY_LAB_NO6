using System.Collections.Generic;

using UnityEngine;

public class Incubator : MonoBehaviour {
	[SerializeField] private List<EnemyFactory> enemyFactories = new();
	
	[SerializeField] private PlayerHandler player;
	[SerializeField] private Scoreboard board;
	[SerializeField] private ItemGenerator generator;
	
	[SerializeField] private float spawnRate = 1F;
	
	[HideInInspector] public bool isSpawning = true;
	
	private EnemyFactory _factory;
	private BloodSpritesPool _pool;

	private Vector3 _enemyPosition;
	private float _timer;
	private int _damageBoost, _healthBoost;
	
	private void Start()
		=> _pool = GetComponent<BloodSpritesPool>();
	
	private void Update() {
		_timer += Time.deltaTime;
		if (isSpawning && _timer >= spawnRate) {
			_timer = 0F;
			SpawnRandomEnemy();
		}
	}

	private void LateUpdate() {
		if (board.GetScores() + 1 % 50 == 0) {
			_damageBoost += 6;
			_healthBoost += 60;
			if (spawnRate > 0.4F) {
				spawnRate -= 0.5F;
			}
		}
	}

	private static Vector3 SetPosition() {
		Vector3 direction = new(Random.insideUnitCircle.x, 1F, Random.insideUnitCircle.y);
		direction = direction.normalized * Random.Range(3, 6);
		Vector3 position = new Vector3(Random.Range(-20F, 20F), 0F, Random.Range(-20F, 20F)) + direction;
		position.y = 1.25F;
		return position;
	}
	
	private void SpawnRandomEnemy() {
		_factory = enemyFactories[Random.Range(0, enemyFactories.Count)];
		IEnemy enemy = _factory.GetEnemy();
		enemy.Player = player.transform;
		enemy.EnemyHealth.MaximunHealth = enemy.EnemyHealth.CurrentHealth + _healthBoost;
		enemy.Damage += _damageBoost;
		_enemyPosition = SetPosition();
		enemy.PositionAndRotation(_enemyPosition, Quaternion.identity);
		HealthSystem enemyHealth = enemy.EnemyHealth;
		enemyHealth.death.AddListener(board.ScoresUp);
		enemyHealth.deathPositionSpawned.AddListener(generator.SpawnRandomItemAt);
		enemyHealth.deathPositionSpawned.AddListener(_pool.CreateBloodSprite);
	}
}