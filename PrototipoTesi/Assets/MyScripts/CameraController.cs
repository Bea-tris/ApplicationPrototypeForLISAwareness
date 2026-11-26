using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{

    public Transform playerBody; //i want to move also the body when looking right and left
    public float sensitivity = 100f; 
    public bool cameraMovementAllowed = true;
    private Transform targetToFocus;
    public float focusRotationSpeed = 5f;


    private float rotationX = 0f; //x axis of rotation controls up and down, while y axis controls right and left 
    private bool isCameraFocusing = false;


    void Update()
    {
        if (!cameraMovementAllowed) return;

        if (isCameraFocusing)
        {
            FocusOnTarget();
            return;
        }

        Vector2 stickMovement = Vector2.zero; //movement of the stick of the controller, x and y are the axis of movement (not rotation)

        if(Gamepad.current != null)
        {
            stickMovement = Gamepad.current.rightStick.ReadValue();
        }

        float movementX = stickMovement.x * sensitivity * Time.deltaTime;
        float movementY = stickMovement.y * sensitivity * Time.deltaTime;

        rotationX -= movementY;

        //restrict movement up and down
        rotationX = Mathf.Max(rotationX, -60f);
        rotationX = Mathf.Min(rotationX, 35f);

        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * movementX);
        }
    }

    public void FocusOnTarget()
    {
        if (targetToFocus == null) return;

        Vector3 direction = targetToFocus.position - transform.position;

        if (direction == Vector3.zero) return; //already focused

        Quaternion rotationToApply = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotationToApply,
            focusRotationSpeed * Time.deltaTime
        );
    }

    public void StartFocusing(Transform target)
    {
        if (target == null || playerBody == null) return;

        targetToFocus = target;

        //istant look
        playerBody.LookAt(new Vector3(
        target.position.x,
        playerBody.position.y,
        target.position.z));

        isCameraFocusing = true;
    }

    public void StopFocusing()
    {
        isCameraFocusing = false;
        targetToFocus = null;
    }
}
