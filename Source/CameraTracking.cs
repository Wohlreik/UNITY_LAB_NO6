using UnityEngine;

public class CameraTracking : MonoBehaviour {
	[SerializeField] private Transform player;

	private Camera _mainCamera;

	private void Awake() {
		_mainCamera = GetComponent<Camera>();
		_mainCamera.nearClipPlane = -100F;
	}
	
	private void LateUpdate()
		=> transform.position = new Vector3(player.position.x - 5F, transform.position.y, player.position.z - 5F);
}