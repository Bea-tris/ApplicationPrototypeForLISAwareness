using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    public float movementSpeed = 5f;
    public float gravity = -9.81f;
    public bool movementAllowed = true;

    private CharacterController controller;
    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        //movement 
        Vector2 movementStickInput = Vector2.zero;

        if (movementAllowed && Gamepad.current != null)
            movementStickInput = Gamepad.current.leftStick.ReadValue();

        Vector3 movement = transform.right * movementStickInput.x + transform.forward * movementStickInput.y;

        controller.Move(movement * movementSpeed * Time.deltaTime);

        //falling system 
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
