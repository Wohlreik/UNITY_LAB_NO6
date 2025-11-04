using UnityEngine;
using UnityEngine.Pool;

public class ProjectilesPool : MonoBehaviour {
	public GameObject projectilePrefab;

	public int poolSize;
	public int maxPoolSize;

	private IObjectPool<GameObject> _projectilesPool;

	private void Start()
		=> _projectilesPool = new ObjectPool<GameObject>(
			CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, true, poolSize, maxPoolSize
		);

	private GameObject CreatePooledItem() {
		GameObject projectile = Instantiate(projectilePrefab);
		projectile.GetComponent<Projectile>().ProjectilesPool = _projectilesPool;
		return projectile;
	}

	private void OnReturnedToPool(GameObject projectile)
		=> projectile.gameObject.SetActive(false);

	private void OnTakeFromPool(GameObject projectile)
		=> projectile.gameObject.SetActive(true);

	private void OnDestroyPoolObject(GameObject projectile)
		=> Destroy(projectile);

	public void CreateProjectile(Vector3 position, Vector3 direction) {
		GameObject projectile = _projectilesPool.Get();
		projectile.GetComponent<Projectile>().SetProjectilePoints(position, direction);
	}
}