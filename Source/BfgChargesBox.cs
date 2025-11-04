using UnityEngine;

public class BfgChargesBox : MonoBehaviour, IItem {
	[SerializeField] [Range(1, 3)] private int bfgChargesAmount;
	
	private void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			OnPickUp(other.gameObject);
		}
	}
	
	public void OnPickUp(GameObject player) {
		if (player.GetComponent<Ammunition>().AddAmmo(WeaponType.BigFuckingGun, bfgChargesAmount)) {
			Destroy(gameObject);
		}
	}
	
	public void SetPosition(Vector3 position)
		=> transform.position = position;
}