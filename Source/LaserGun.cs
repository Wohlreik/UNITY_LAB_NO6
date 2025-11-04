using UnityEngine;

[RequireComponent(typeof(ProjectilesPool))]
[RequireComponent(typeof(LaserGunHandler))]
public class LaserGun : Weapon {
	private ProjectilesPool _pool;
	private LaserGunHandler _handler;

	private void Start() {
		_pool = GetComponent<ProjectilesPool>();
		_handler = GetComponent<LaserGunHandler>();
	}

	public override void Fire(Ammunition ammunition) {
		base.Fire(ammunition);
		_pool.CreateProjectile(firePoint.position, firePoint.forward);
		_handler.Shot(firePoint, damage);
	}

	public override WeaponType GetWeaponType()
		=> WeaponType.LaserGun;
}