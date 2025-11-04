using System.Collections.Generic;

using TMPro;

using UnityEngine;

public class AmmunitionGui : MonoBehaviour {
	[SerializeField] private Ammunition ammunition;
	[SerializeField] private List<WeaponGui> weaponGui;
	
	private Dictionary<WeaponType, TMP_Text> _weaponDictionary;

	private void Start()
		=> ListToDictionary();
	
	private void ListToDictionary() {
		_weaponDictionary = new Dictionary<WeaponType, TMP_Text>();
		foreach (var guiElement in weaponGui) {
			if (!_weaponDictionary.ContainsKey(guiElement.type)) {
				_weaponDictionary.Add(guiElement.type, guiElement.ammoText);	
			}
		}
		weaponGui.Clear();
	}

	public void UpdateGui() {
		foreach (var keyValue in ammunition.ammoDictionary) {
			if (_weaponDictionary.TryGetValue(keyValue.Key, out var value)) {
				value.text = keyValue.Value.ToString();
			}
		}
	}
}