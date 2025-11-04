public class StunningState : IState {
	private readonly Enemy _enemy;

	public StunningState(Enemy enemyInstance)
		=> _enemy = enemyInstance;

	public void Enter()
		=> _enemy.Stop(true);

	public void Update() {}

	public void Exit()
		=> _enemy.Stop(false);
}