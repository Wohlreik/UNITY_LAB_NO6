using UnityEngine;

public class FlamerGasolineFactory : ItemFactory {
	[SerializeField] private GameObject gasolineBoxPrefab;

	public override IItem GetItem() {
		GameObject gasolineBox = Instantiate(gasolineBoxPrefab);
		return gasolineBox.GetComponent<FlamerGasolineBox>();
	}
}