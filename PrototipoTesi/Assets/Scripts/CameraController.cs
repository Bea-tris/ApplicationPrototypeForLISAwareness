using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// Controls the camera's vertical rotation and the player's horizontal rotation.
/// Also handles focusing the camera on a specified target.
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform playerBody; //i want to move also the body when looking right and left
    [SerializeField] private float sensitivity = 100f; 
    [SerializeField] private bool cameraMovementAllowed = true;
    [SerializeField] private float focusRotationSpeed = 5f;
    private Transform targetToFocus;
    private float rotationX = 0f; //x axis of rotation controls up and down, while y axis controls right and left 
    private Coroutine focusCoroutine;

    public bool CameraMovementAllowed
    {
        get => cameraMovementAllowed;
        set => cameraMovementAllowed = value;
    }

    // Reads the controller's right stick input and applies camera rotation.
    // Vertical input rotates the camera, while horizontal input rotates the player's body, to which the camera is attached.
    void Update()
    {
        if (!cameraMovementAllowed) return;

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

    /// <summary>
    /// Gradually rotates the camera towards the current focus target.
    /// Continues until the target is no longer assigned.
    /// </summary>
    /// <returns>An enumerator used by the focus coroutine.</returns>
    private IEnumerator FocusOnTarget()
    {
        while (targetToFocus != null)
        {
            Vector3 direction = targetToFocus.position - transform.position;

            if (direction == Vector3.zero) yield break; //already focused

            Quaternion rotationToApply = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotationToApply,
                focusRotationSpeed * Time.deltaTime
            );

            yield return null; //pause until next frame
        }
    }

    /// <summary>
    /// Sets the focus target, immediately rotates the player's body horizontally
    /// towards it, and starts the camera focus coroutine.
    /// </summary>
    /// <param name="target">The Transform the camera should focus on.</param>
    public void StartFocusing(Transform target)
    {
        if (target == null || playerBody == null) return;

        if (focusCoroutine != null)
        {
            StopCoroutine(focusCoroutine);
            focusCoroutine = null;
        }

        targetToFocus = target;

        //istant horizontal look
        playerBody.LookAt(new Vector3(
        target.position.x,
        playerBody.position.y,
        target.position.z));

        focusCoroutine = StartCoroutine(FocusOnTarget());
    }

     /// <summary>
    /// Stops the camera focus coroutine and clears the current focus target.
    /// </summary>
    public void StopFocusing()
    {
        if (focusCoroutine != null)
        {
            StopCoroutine(focusCoroutine);
            focusCoroutine = null;
        }

        targetToFocus = null;
    }
}
