using UnityEngine;

public class WeaponManipulator : MonoBehaviour {
	[SerializeField] private Ammunition ammunition;
	
	private Weapon _currentWeapon;
	
	private bool _isFiring;

	private void Update() {
		if (_currentWeapon != null) {
			if (_isFiring) {
				if (ammunition.CheckAmmo(_currentWeapon.GetWeaponType())) {
					if (_currentWeapon.canFire) {
						_currentWeapon.Fire(ammunition);
						if (!_currentWeapon.firingEffect.isPlaying && _currentWeapon.firingEffect != null) {
							_currentWeapon.firingEffect.Play(true);
						}
					}
				}
				else if (_currentWeapon != null && _currentWeapon.firingEffect != null) {
					_currentWeapon.firingEffect.Stop();
				}
			}
		}
	}

	public void SetActiveWeapon(in Weapon selectedWeapon) {
		EndFiring();
		_currentWeapon = selectedWeapon;
	}

	public void StartFiring() {
		_isFiring = true;
		if (_currentWeapon.firingEffect != null && _currentWeapon.canFire) {
			_currentWeapon.firingEffect.Play();
		}
	}

	public void EndFiring() {
		_isFiring = false;
		if (_currentWeapon != null) {
			if (_currentWeapon.firingEffect != null) {
				_currentWeapon.firingEffect.Stop();
			}
		}
	}
}