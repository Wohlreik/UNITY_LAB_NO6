public class RunningState : IState {
	private readonly Enemy _enemy;

	public RunningState(Enemy enemyInstance)
		=> _enemy = enemyInstance;
	
	public void Enter() {
		_enemy.Stop(false);
		_enemy.MoveTo(_enemy.Player.position);
	}

	public void Update()
		=> _enemy.MoveTo(_enemy.Player.position);

	public void Exit()
		=> _enemy.Stop(true);
}