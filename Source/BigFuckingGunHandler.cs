using UnityEngine;

public class BigFuckingGunHandler : MonoBehaviour {
	[SerializeField] private LayerMask enemy;
	[SerializeField] private float radius = 18F;

	public void Shot(Transform firePoint, float damage) {
		Collider[] colliders = Physics.OverlapSphere(firePoint.position, radius, enemy);
		if (colliders.Length > 0) {
			foreach (var blastedEnemy in colliders) {
				HealthSystem enemyHealth = blastedEnemy.GetComponent<HealthSystem>();
				if (enemyHealth != null) {
					enemyHealth.DecreaseHealth(damage);
				}
			}
		}
	}
}