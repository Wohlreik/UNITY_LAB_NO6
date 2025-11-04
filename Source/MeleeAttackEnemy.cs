using UnityEngine;

public class MeleeAttackEnemy : Enemy {
	[SerializeField] private GameObject player;
	[SerializeField] private ItemGenerator generator;
	[Range(0.1F, 10F)] public float attackRange = 4F;
	
	private RunningState _running;
	private AttackState _attack;
	private StunningState _stunning;
	private TurningState _turning;
	private VictoryState _victory;

	private new void Start() {
		base.Start();
		_running = new RunningState(this);
		_attack = new AttackState(this);
		_stunning = new StunningState(this);
		_turning = new TurningState(this);
		_victory = new VictoryState(this);
		playerPosition = player.transform;
		machine.SetInitialState(_running);
	}

	public override void UpdateState() {
		if (isDead) {
			return;
		}
		if (isStunned) {
			machine?.SetNewState(_stunning);
		}
		else {
			if (Vector3.Angle(transform.forward, Player.position - transform.position) > 20F) {
				machine?.SetNewState(_turning);
			}
			else {
				if (Vector3.Distance(transform.position, Player.position) > attackRange) {
					machine?.SetNewState(_running);
				}
				else {
					if (Vector3.Angle(transform.forward, Player.position - transform.position) > 10F) {
						machine?.SetNewState(_turning);
					}
					else {
						machine?.SetNewState(_attack);
					}
				}
			}
		}
		machine?.Update();
	}
	
	public void DealDamage() {
		if (Vector3.Distance(transform.position, Player.position) <= attackRange) {
			HealthSystem playerHealth = Player.GetComponent<HealthSystem>();
			if (playerHealth != null) {
				playerHealth.DecreaseHealth(damage);
				if (playerHealth.CurrentHealth <= 0) {
					machine?.SetNewState(_victory);
				}
			}
		}
	}
}