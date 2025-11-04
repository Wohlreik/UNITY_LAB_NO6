using System;

using UnityEngine;

public class LaserGunHandler : MonoBehaviour {
	[SerializeField] private LayerMask enemy;
	[SerializeField] [Range(1, 7)] private int piercingPower = 2;

	public void Shot(Transform firePoint, float damage) {
		Ray ray = new(firePoint.position, firePoint.forward);
		RaycastHit[] hits = Physics.RaycastAll(ray, 100F, enemy);
		Array.Sort(hits, (nearest, farthest) => nearest.distance.CompareTo(farthest.distance));
		if (hits.Length > 0) {
			for (int i = 0; i < Mathf.Min(piercingPower, hits.Length); ++i) {
				HealthSystem enemyHealth = hits[i].transform.GetComponent<HealthSystem>();
				if (enemyHealth != null) {
					enemyHealth.DecreaseHealth(damage);
				}
			}
		}
	}
}