using UnityEngine;

public class RangedEnemyFactory : EnemyFactory {
	[SerializeField] private GameObject rangedEnemyPrefab;
	
	public override IEnemy GetEnemy() {
		GameObject enemy = Instantiate(rangedEnemyPrefab);
		return enemy.GetComponent<RangedAttackEnemy>();
	}
}