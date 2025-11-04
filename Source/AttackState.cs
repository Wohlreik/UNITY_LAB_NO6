public class AttackState : IState {
	private readonly Enemy _enemy;

	public AttackState(Enemy enemyInstance)
		=> _enemy = enemyInstance;
	
	public void Enter() {
		_enemy.Stop(true);
		_enemy.Attack(true);
	}

	public void Update()
		=> _enemy.Attack(true);

	public void Exit() {
		_enemy.Stop(false);
		_enemy.Attack(false);
	}
}