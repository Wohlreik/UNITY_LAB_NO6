using UnityEngine;

public class LaserChargesBox : MonoBehaviour, IItem {
	[SerializeField] [Range(1, 80)] private int laserAmount;

	private void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			OnPickUp(other.gameObject);
		}
	}
	
	public void OnPickUp(GameObject player) {
		if (player.GetComponent<Ammunition>().AddAmmo(WeaponType.LaserGun, laserAmount)) {
			Destroy(gameObject);
		}
	}
	
	public void SetPosition(Vector3 position)
		=> transform.position = position;
}