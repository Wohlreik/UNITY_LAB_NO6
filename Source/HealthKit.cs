using UnityEngine;

public class HealthKit : MonoBehaviour, IItem {
	[SerializeField] [Range(1, 100)] private int healAmount;

	private void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			OnPickUp(other.gameObject);
		}
	}
	
	public void OnPickUp(GameObject player) {
		if (player.GetComponent<HealthSystem>().ChangeHealth(healAmount)) {
			Destroy(gameObject);
		}
	}
	
	public void SetPosition(Vector3 position)
		=> transform.position = position;
}