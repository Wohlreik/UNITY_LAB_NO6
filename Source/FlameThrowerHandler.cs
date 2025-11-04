using UnityEngine;

public class FlameThrowerHandler : MonoBehaviour {
	[SerializeField] private LayerMask enemy;
	[SerializeField] private float radius = 2F;

	public void Shot(Transform firePoint, float damage) {
		Collider[] colliders = Physics.OverlapCapsule(firePoint.position, firePoint.forward * 4F, radius, enemy);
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