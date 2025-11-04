using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(ProjectilesPool))]
[RequireComponent(typeof(PlasmaGunHandler))]
public class PlasmaGun : Weapon {
	private ProjectilesPool _pool;
	private PlasmaGunHandler _handler;

	private void Start() {
		_pool = GetComponent<ProjectilesPool>();
		_handler = GetComponent<PlasmaGunHandler>();
	}
	
	public override void Fire(Ammunition ammunition) {
		base.Fire(ammunition);
		List<Vector3> directions = _handler.Shot(firePoint, damage);
		foreach (var projDirection in directions) {
			_pool.CreateProjectile(firePoint.position, projDirection);
		}
	}
	
	public override WeaponType GetWeaponType()
		=> WeaponType.PlasmaGun;
}