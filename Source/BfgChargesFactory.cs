using UnityEngine;

public class BfgChargesFactory : ItemFactory {
	[SerializeField] private GameObject bfgChargesBoxPrefab;

	public override IItem GetItem() {
		GameObject gasolineBox = Instantiate(bfgChargesBoxPrefab);
		return gasolineBox.GetComponent<BfgChargesBox>();
	}
}