public class VictoryState : IState {
	private readonly Enemy _enemy;

	public VictoryState(Enemy enemyInstance)
		=> _enemy = enemyInstance;

	public void Enter() {
		_enemy.Attack(false);
		_enemy.Victory(true);
	}

	public void Update()
		=> _enemy.Victory(true);

	public void Exit() {}
}