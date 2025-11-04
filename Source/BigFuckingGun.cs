using UnityEngine;

[RequireComponent(typeof(BigFuckingGunHandler))]
public class BigFuckingGun : Weapon {
	private BigFuckingGunHandler _handler;

	private void Start()
		=> _handler = GetComponent<BigFuckingGunHandler>();

	public override void Fire(Ammunition ammunition) {
		base.Fire(ammunition);
		_handler.Shot(firePoint, damage);
	}

	public override WeaponType GetWeaponType()
		=> WeaponType.BigFuckingGun;
}