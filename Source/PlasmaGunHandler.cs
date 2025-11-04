using System;
using System.Collections.Generic;

using UnityEngine;

using Random = UnityEngine.Random;

public class PlasmaGunHandler : MonoBehaviour {
	[SerializeField] private LayerMask enemy;
	[SerializeField] private int plasmaParticles = 16;
	[SerializeField] private float spread = 30F;
	[SerializeField] private int piercingPower = 4;

	public List<Vector3> Shot(Transform firePoint, float damage) {
		List<Vector3> directions = new();
		for (int i = 0; i < plasmaParticles; ++i) {
			float angle = Random.Range(-spread / 2F, spread / 2F);
			Quaternion particleDirection = Quaternion.Euler(0F, angle, 0F);
			Vector3 newParticleDirection = particleDirection * firePoint.forward;
			directions.Add(newParticleDirection);
		}
		foreach (var direction in directions) {
			Ray ray = new(firePoint.position + direction, firePoint.forward);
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
		return directions;
	}
}