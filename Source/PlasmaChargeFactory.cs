using UnityEngine;

public class PlasmaChargeFactory : ItemFactory {
	[SerializeField] private GameObject plasmaBoxPrefab;

	public override IItem GetItem() {
		GameObject gasolineBox = Instantiate(plasmaBoxPrefab);
		return gasolineBox.GetComponent<PlasmaChargesBox>();
	}
}