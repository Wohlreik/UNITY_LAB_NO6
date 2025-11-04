using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour {
	[SerializeField] [Range(1, 1000)] private int maximumHealth;
	[SerializeField] [Range(0, 1000)] private int currentHealth;

	public UnityEvent<int, int> healthChanged;
	public UnityEvent<Vector3> deathPositionSpawned;
	public UnityEvent death;
	public UnityEvent hitTaken;

	public int MaximunHealth {
		get => maximumHealth;
		set => maximumHealth = value;
	}
	
	public int CurrentHealth => currentHealth;
	
	private void Start()
		=> healthChanged?.Invoke(currentHealth, maximumHealth);

	public bool ChangeHealth(int amount) {
		if (currentHealth == maximumHealth) {
			return false;
		}
		currentHealth += amount;
		if (currentHealth >= maximumHealth) {
			currentHealth = maximumHealth;
		}
		if (currentHealth <= 0) {
			currentHealth = 0;
		}
		healthChanged?.Invoke(currentHealth, maximumHealth);
		return true;
	}

	public void DecreaseHealth(float amount) {
		if (currentHealth <= 0) {
			return;
		}
		hitTaken?.Invoke();
		currentHealth = Mathf.FloorToInt(currentHealth - amount);
		if (currentHealth <= 0) {
			currentHealth = 0;
		}
		healthChanged?.Invoke(currentHealth, maximumHealth);
		if (currentHealth <= 0) {
			death?.Invoke();
			deathPositionSpawned?.Invoke(transform.position);
		}
	}
}