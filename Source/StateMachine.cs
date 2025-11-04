public class StateMachine {
	private IState _currentState;
	
	public void SetInitialState(IState state) {
		_currentState = state;
		_currentState?.Enter();
	}

	public void SetNewState(IState state) {
		if (_currentState == state) {
			return;
		}
		_currentState?.Exit();
		_currentState = state;
		_currentState?.Enter();
	}

	public void Update()
		=> _currentState?.Update();
}