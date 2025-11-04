using UnityEngine;

public class PlayerHandler : MonoBehaviour {
	private static readonly int Hit = Animator.StringToHash("GetHit");
	private static readonly int Death = Animator.StringToHash("Death");

	[SerializeField] private WeaponSelector selector;
	[SerializeField] private Incubator incubator;
	[SerializeField] private ItemGenerator generator;
	
	[HideInInspector] public bool isDead;
	public int weaponsAmount = 4;

	private Animator _animator;
	private WeaponManipulator _manipulator;
	private ScriptLocker _locker;

	private bool _isHitted;
	
	private void Start() {
		_animator = GetComponent<Animator>();
		_manipulator = GetComponent<WeaponManipulator>();
		_manipulator.SetActiveWeapon(selector.SelectWeaponByIndex(0)); // FLAMETHROWER AT START
	}

	private void Update() {
		float mouseWheelDelta = Input.GetAxisRaw("Mouse ScrollWheel");
		if (mouseWheelDelta > 0F) {
			_manipulator.SetActiveWeapon(selector.SelectNextWeapon());
		}
		if (mouseWheelDelta < 0F) {
			_manipulator.SetActiveWeapon(selector.SelectPrevWeapon());
		}
	}

	private void FixedUpdate() {
		if (transform.position.y > 1.0F) {
			transform.position = new Vector3(transform.position.x, 0.57F,  transform.position.z);
		}
	}

	private void OnGUI() {
		Event currentRaisedEvent = Event.current;
		if (currentRaisedEvent.type == EventType.KeyDown) {
			int pressedKey = currentRaisedEvent.keyCode - KeyCode.Alpha0;
			if (!(pressedKey > 0 && pressedKey <= weaponsAmount)) {
				pressedKey = currentRaisedEvent.keyCode - KeyCode.Keypad0;
				if (!(pressedKey > 0 && pressedKey <= weaponsAmount)) {
					return;
				}
			}
			_manipulator.SetActiveWeapon(selector.SelectWeaponByIndex(pressedKey - 1));
		}
		if (currentRaisedEvent.type == EventType.MouseDown && currentRaisedEvent.button == 0 && !_isHitted) {
			_manipulator.StartFiring();
		}
		if (currentRaisedEvent.type == EventType.MouseUp && currentRaisedEvent.button == 0) {
			_manipulator.EndFiring();
		}
	}

	public void GetHit() {
		_isHitted = true;
		_animator.SetTrigger(Hit);
	}

	public void Die() {
		isDead = true;
		_animator.SetTrigger(Death);
	}

	public void OnDeath() {
		incubator.isSpawning = false;
		generator.isSpawning = false;
		_locker.LockScripts();
	}

	public void ResetHit()
		=> _isHitted = false;
}