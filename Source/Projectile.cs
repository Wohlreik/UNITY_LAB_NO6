using System.Collections;

using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour {
	public float length = 55;
	public float speed = 100F;
	public float lifetime = 0.4F;

	private Vector3 _position;
	private Vector3 _direction;
	private LineRenderer _renderer;

	public IObjectPool<GameObject> ProjectilesPool;

	private void Awake()
		=> _renderer = GetComponent<LineRenderer>();

	private void Update() {
		_renderer.SetPosition(0, _position);
		_renderer.SetPosition(1, _position + _direction * length);
		_position += _direction * (speed * Time.deltaTime);
	}
	
	private void OnEnable()
		=> StartCoroutine(FadeProjectile());

	private IEnumerator FadeProjectile() {
		yield return new WaitForSeconds(lifetime);
		ProjectilesPool.Release(gameObject);
	}
	
	public void SetProjectilePoints(Vector3 position, Vector3 direction)
		=> (_position, _direction) = (position, direction);
}