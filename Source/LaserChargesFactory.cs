using UnityEngine;

public class LaserChargesFactory : ItemFactory {
	[SerializeField] private GameObject laserBoxPrefab;

	public override IItem GetItem() {
		GameObject gasolineBox = Instantiate(laserBoxPrefab);
		return gasolineBox.GetComponent<LaserChargesBox>();
	}
}