using UnityEngine;

[RequireComponent(typeof(FlameThrowerHandler))]
public class FlameThrower : Weapon {
	private FlameThrowerHandler _handler;

	private void Start()
		=> _handler = GetComponent<FlameThrowerHandler>();

	public override void Fire(Ammunition ammunition) {
		base.Fire(ammunition);
		_handler.Shot(firePoint, damage);
	}

	public override WeaponType GetWeaponType()
		=> WeaponType.FlameThrower;
}