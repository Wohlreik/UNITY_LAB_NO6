using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

public class Ammunition : MonoBehaviour {
	[SerializeField] private List<WeaponAmmo> ammoList = new();
	
	public Dictionary<WeaponType, int> ammoDictionary;

	public UnityEvent ammoChanged;
	
	private void Start() {
		ListToDictionary();
		ammoChanged?.Invoke();
	}

	private void ListToDictionary() {
		ammoDictionary = new Dictionary<WeaponType, int>();
		foreach (var currentAmmo in ammoList) {
			if (!ammoDictionary.ContainsKey(currentAmmo.type)) {
				ammoDictionary.Add(currentAmmo.type, currentAmmo.ammoCount);
			}
		}
		ammoList.Clear();
	}

	public bool CheckAmmo(WeaponType type) {
		if (!ammoDictionary.TryGetValue(type, out var value)) {
			return false;
		}
		if (value < 1) {
			return false;
		}
		return true;
	}

	public bool GetAmmo(WeaponType type) {
		if (!ammoDictionary.TryGetValue(type, out var value)) {
			return false;
		}
		if (value < 1) {
			return false;
		}
		--ammoDictionary[type];
		ammoChanged?.Invoke();
		return true;
	}

	public bool AddAmmo(WeaponType type, int amount) {
		if (!ammoDictionary.ContainsKey(type)) {
			return false;
		}
		ammoDictionary[type] += amount;
		ammoChanged?.Invoke();
		return true;
	}
}