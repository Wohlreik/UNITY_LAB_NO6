using UnityEngine;

public class PlasmaChargesBox : MonoBehaviour, IItem {
	[SerializeField] [Range(1, 40)] private int plasmaAmount;

	private void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			OnPickUp(other.gameObject);
		}
	}
	
	public void OnPickUp(GameObject player) {
		if (player.GetComponent<Ammunition>().AddAmmo(WeaponType.PlasmaGun, plasmaAmount)) {
			Destroy(gameObject);
		}
	}
	
	public void SetPosition(Vector3 position)
		=> transform.position = position;
}