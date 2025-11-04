using UnityEngine;
using UnityEngine.Pool;

public class BloodSpritesPool : MonoBehaviour {
    public GameObject bloodSpritePrefab;

    public int poolSize;
    public int maxPoolSize;

    private IObjectPool<GameObject> _bloodSpritesPool;

    private void Start()
        => _bloodSpritesPool = new ObjectPool<GameObject>(
            CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, true, poolSize, maxPoolSize
        );

    private GameObject CreatePooledItem() {
        GameObject bloodSprite = Instantiate(bloodSpritePrefab);
        return bloodSprite;
    }

    private void OnReturnedToPool(GameObject bloodSprite)
        => bloodSprite.gameObject.SetActive(false);

    private void OnTakeFromPool(GameObject bloodSprite)
        => bloodSprite.gameObject.SetActive(true);

    private void OnDestroyPoolObject(GameObject bloodSprite)
        => Destroy(bloodSprite);

    public void CreateBloodSprite(Vector3 position) {
        GameObject bloodSprite = _bloodSpritesPool.Get();
        bloodSprite.transform.position = position;
        bloodSprite.transform.rotation = Quaternion.Euler(new Vector3(90F, Random.Range(-180F, 180F), 0F));
    }
}