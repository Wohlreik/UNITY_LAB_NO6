using UnityEngine;

public class PlayerMovement : MonoBehaviour {
	private static readonly int Speed = Animator.StringToHash("Speed");
	
	[SerializeField] [Range(10F, 100F)] private float movementSpeed;
	[SerializeField] private PlayerHandler handler;

	private Animator _animator;
	private CharacterController _controller;

	private void Start() {
		_animator = GetComponent<Animator>();
		_controller = GetComponent<CharacterController>();
	}

	private void Update() {
		if (handler.isDead) {
			return;
		}
		float x = Input.GetAxisRaw("Horizontal");
		float z = Input.GetAxisRaw("Vertical");
		if (x != 0.0F || z != 0.0F) {
			_animator.SetFloat(Speed, 1.0F);
		}
		else  {
			_animator.SetFloat(Speed, 0.0F);
		}
		Vector3 velocity = new Vector3(Input.GetAxisRaw("Horizontal"), 0F, Input.GetAxisRaw("Vertical"));
		velocity = velocity.normalized * (movementSpeed * Time.deltaTime);
		_controller.Move(velocity);
	}
}