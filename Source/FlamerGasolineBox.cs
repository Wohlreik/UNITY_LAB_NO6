using UnityEngine;

public class FlamerGasolineBox : MonoBehaviour, IItem {
	[SerializeField] [Range(1, 100)] private int gasolineAmount;
	
	private void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			OnPickUp(other.gameObject);
		}
	}
	
	public void OnPickUp(GameObject player) {
		if (player.GetComponent<Ammunition>().AddAmmo(WeaponType.FlameThrower, gasolineAmount)) {
			Destroy(gameObject);
		}
	}
	
	public void SetPosition(Vector3 position)
		=> transform.position = position;
}