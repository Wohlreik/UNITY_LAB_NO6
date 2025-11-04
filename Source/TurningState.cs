public class TurningState : IState {
	private readonly Enemy _enemy;

	private float _updatesPerSecond;

	public TurningState(Enemy enemyInstance)
		=> _enemy = enemyInstance;
	
	public void Enter() {
		_enemy.Stop(true);
		_updatesPerSecond = _enemy.updatesPerSecond;
		_enemy.updatesPerSecond = 60F;
	}

	public void Update()
		=> _enemy.RotateTo(_enemy.Player.position);

	public void Exit() {
		_enemy.Stop(false);
		_enemy.updatesPerSecond = _updatesPerSecond;
	}
}