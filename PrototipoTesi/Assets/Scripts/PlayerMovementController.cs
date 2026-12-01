using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the player's movement using the gamepad's left stick and applies gravity through the CharacterController.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private bool movementAllowed = true;
    private CharacterController characterController;
    private Vector3 velocity;

    public bool MovementAllowed
    {
        get => movementAllowed;
        set => movementAllowed = value;
    }

    // Gets the CharacterController component attached to this GameObject.
    void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Reads movement input, moves the player, and applies gravity each frame.
    void Update()
    {
        //movement 
        Vector2 movementStickInput = Vector2.zero;

        if (movementAllowed && Gamepad.current != null)
            movementStickInput = Gamepad.current.leftStick.ReadValue();

        Vector3 movement = transform.right * movementStickInput.x + transform.forward * movementStickInput.y;

        characterController.Move(movement * movementSpeed * Time.deltaTime);

        //falling system
        if (characterController.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        characterController.Move(velocity * Time.deltaTime);
    }
}
