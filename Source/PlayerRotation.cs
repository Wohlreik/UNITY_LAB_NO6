using UnityEngine;

public class PlayerRotation : MonoBehaviour {
	[SerializeField] private Camera mainCamera;
	[SerializeField] private PlayerHandler handler;
	
	private void Update() {
		if (handler.isDead) {
			return;
		}
		Vector2 playerPositionOnScreen = mainCamera.WorldToViewportPoint(transform.position);
		Vector2 mousePositionOnScreen = mainCamera.ScreenToViewportPoint(Input.mousePosition);
		float angle = AngleBetweenTwoPoints(playerPositionOnScreen, mousePositionOnScreen);
		transform.rotation = Quaternion.Euler(new Vector3(0F, -angle - 45F, 0F));
	}
	
	private float AngleBetweenTwoPoints(Vector2 first, Vector2 second)
		=> Mathf.Atan2(first.y - second.y, first.x - second.x) * Mathf.Rad2Deg;
}