using UnityEngine;

public class WeaponSelector : MonoBehaviour {
	[SerializeField] private Transform weaponHolderPoint;

	private int _selectedWeaponIndex;
	
	private void HideAllWeapons() {
		foreach (Transform weapon in weaponHolderPoint) {
			weapon.gameObject.SetActive(false);
		}
	}
	
	public Weapon SelectNextWeapon() {
		HideAllWeapons();
		++_selectedWeaponIndex;
		if (_selectedWeaponIndex > weaponHolderPoint.childCount - 1) {
			_selectedWeaponIndex = 0;
		}
		GameObject weaponObject = weaponHolderPoint.GetChild(_selectedWeaponIndex).gameObject;
		weaponObject.SetActive(true);
		return weaponObject.GetComponent<Weapon>();
	}

	public Weapon SelectPrevWeapon() {
		HideAllWeapons();
		--_selectedWeaponIndex;
		if (_selectedWeaponIndex < 0) {
			_selectedWeaponIndex = weaponHolderPoint.childCount - 1;
		}
		GameObject weaponObject = weaponHolderPoint.GetChild(_selectedWeaponIndex).gameObject;
		weaponObject.SetActive(true);
		return weaponObject.GetComponent<Weapon>();
	}

	public Weapon SelectWeaponByIndex(in int index) {
		HideAllWeapons();
		if (index > -1 && index < weaponHolderPoint.childCount) {
			_selectedWeaponIndex = index;
			weaponHolderPoint.GetChild(_selectedWeaponIndex).gameObject.SetActive(true);
		}
		return weaponHolderPoint.GetChild(_selectedWeaponIndex).gameObject.GetComponent<Weapon>();
	}
}