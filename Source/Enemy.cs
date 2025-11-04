using System.Collections;

using UnityEngine;
using UnityEngine.AI;

public abstract class Enemy : MonoBehaviour, IEnemy {
	private static readonly int Speed = Animator.StringToHash("Speed");
	private static readonly int IsAttack = Animator.StringToHash("IsAttack");
	private static readonly int GetHit = Animator.StringToHash("GetHit");
	private static readonly int Death1 = Animator.StringToHash("Death");
	private static readonly int Victory1 = Animator.StringToHash("Victory");

	[Range(1F, 360F)] public float rotationSpeed = 120F;
	[Range(1F, 60F)] public float updatesPerSecond = 10F;
	[Range(1, 100)] public int damage;
	
	private NavMeshAgent _agent;
	private Animator _animator;

	protected Transform playerPosition;
	protected StateMachine machine;

	protected bool isStunned;
	protected bool isDead;

	public HealthSystem enemyHealth;

	public Transform Player {
		get => playerPosition;
		set => playerPosition = value;
	}

	public HealthSystem EnemyHealth => enemyHealth;

	public int Damage {
		get => damage;
		set => damage = value;	
	}
	
	protected void Start() {
		_agent = GetComponent<NavMeshAgent>();
		_animator = GetComponent<Animator>();
		machine = new StateMachine();
		StartCoroutine(UpdateCall());
	}

	private IEnumerator UpdateCall() {
		while (true) {
			yield return new WaitForSeconds(1F / updatesPerSecond);
			UpdateState();
			if (isDead) {
				break;
			}
		}
	}

	private IEnumerator Despawn() {
		yield return new WaitForSeconds(2F);
		Destroy(gameObject);
	}

	public abstract void UpdateState();

	public virtual void MoveTo(Vector3 point) {
		_agent.SetDestination(point);
		_animator.SetFloat(Speed, _agent.velocity.magnitude);
	}

	public virtual void RotateTo(Vector3 point) {
		Vector3 direction = point - transform.position;
		transform.rotation = Quaternion.RotateTowards(
			transform.rotation,
			Quaternion.LookRotation(direction),
			rotationSpeed / updatesPerSecond
		);
	}

	public virtual void Attack(bool state) {
		_animator.SetFloat(Speed, _agent.velocity.magnitude);
		_animator.SetBool(IsAttack, state);
	}

	public virtual void Death() {
		isDead = true;
		_animator.SetTrigger(Death1);
		Stop(true);
		StartCoroutine(Despawn());
	}

	public virtual void BeginStunning() {
		isStunned = true;
		_animator.SetTrigger(GetHit);
	}

	public virtual void EndStunning() {
		isStunned = false;
		_agent.isStopped = false;
	}

	public virtual void Stop(bool state)
		=> _agent.isStopped = state;

	public virtual void Victory(bool state) {
		Stop(state);
		_animator.SetTrigger(Victory1);
	}
	
	public void PositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation) {
		transform.position = spawnPosition;
		transform.rotation = spawnRotation;
	}
}