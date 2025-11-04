using UnityEngine;

public class EvasionState : IState {
    private readonly Enemy _enemy;
    
    private bool isEscaped;

    public EvasionState(Enemy enemyInstance)
        => _enemy = enemyInstance;

    public void Enter() {
        isEscaped = false;
        _enemy.Stop(false);
        _enemy.transform.Rotate(0F, 180F, 0F);
    }

    public void Update() {
        if (!isEscaped) {
            _enemy.transform.Translate(Vector3.forward * 4F);
            isEscaped = true;
        }
    }

    public void Exit() {
        _enemy.Stop(true);
    }
}