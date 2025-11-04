using System.Collections;

using UnityEngine;

public abstract class Weapon : MonoBehaviour, IWeapon {
	public Transform firePoint;
	public ParticleSystem firingEffect;
	public float damage;
	public float fireRate;
	[HideInInspector] public bool canFire = true;

	private void Awake() {
		if (firingEffect == null) {
			return;
		}
		if (firingEffect.isPlaying) {
			firingEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		ParticleSystem.MainModule main = firingEffect.main;
		main.duration = 1F / fireRate;
	}

	private void OnEnable() {
		if (!canFire) {
			StartCoroutine(LaunchCooldown());
		}
	}

	public virtual void Fire(Ammunition ammunition) {
		if (!ammunition.GetAmmo(GetWeaponType())) {
			return;
		}
		canFire = false;
		StartCoroutine(LaunchCooldown());
	}

	public abstract WeaponType GetWeaponType();
	
	private IEnumerator LaunchCooldown() {
		yield return new WaitForSeconds(1F / fireRate);
		canFire = true;
	}
}