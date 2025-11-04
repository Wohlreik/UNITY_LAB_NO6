using TMPro;

using UnityEngine;

public class HealthGui : MonoBehaviour {
	[SerializeField] private TMP_Text healthValuesText;
	[SerializeField] private GameObject maxHealthBarPanel;
	[SerializeField] private GameObject currentHealthBarPanel;

	public void UpdateHealth(int currentHealth, int maxHealth) {
		healthValuesText.text = $"{currentHealth} / {maxHealth}";
		float ratio = (float)currentHealth / maxHealth;
		currentHealthBarPanel.gameObject.transform.localScale = new Vector3(ratio, 1F, 0F);
	}
}