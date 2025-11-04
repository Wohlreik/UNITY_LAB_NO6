using UnityEngine;

public interface IEnemy {
	public Transform Player { set; }
	public HealthSystem EnemyHealth { get; }
	public int Damage { get; set; }
	
	public void UpdateState();
	public void MoveTo(Vector3 point);
	public void RotateTo(Vector3 point);
	public void Attack(bool state);
	public void Death();
	public void BeginStunning();
	public void EndStunning();
	public void Stop(bool state);
	public void Victory(bool state);
	public void PositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation);
}