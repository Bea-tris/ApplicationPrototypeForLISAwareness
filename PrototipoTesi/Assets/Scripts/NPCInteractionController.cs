using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// Manages player interaction with an NPC.
/// Handles conversation start and end, player control restrictions, camera focusing and NPC rotation towards the player.
/// </summary>
public class NPCInteractionController : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionPromptText;
    [SerializeField] private Transform player;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private NPCConversationController npcConversationController;

    private bool isPlayerNear = false;
    private bool conversationIsActive = false;
    private CameraController cameraController;
    private Coroutine facePlayerCoroutine;

    // Retrieves the player's camera controller and subscribes to the event raised when the NPC's sign sequence is completed.
    private void Start()
    {
        cameraController = player.GetComponentInChildren<CameraController>();

        //subscribtion event: connect the end of OnSequenceCompleted with EndConversation
        if (npcConversationController != null)
        {
            npcConversationController.OnSequenceCompleted += EndConversation;
        }
    }

    // Checks gamepad input to start or end the NPC conversation.
    private void Update()
    {
        if (Gamepad.current == null) return;

        if (isPlayerNear && Gamepad.current.buttonSouth.wasPressedThisFrame && !conversationIsActive)
        {
            conversationIsActive = true;
            //prevent any other actions
            SetActionsStatus(false);

            facePlayerCoroutine = StartCoroutine(FacePlayer());

            npcConversationController.SetVideoScreen(true);
            npcConversationController.StartSignSequence();
            interactionPromptText.text = "<sprite name=xb> Esci conversazione";

            cameraController.StartFocusing(npcConversationController.GetVideoScreen().transform);
        }

        if (conversationIsActive && Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            npcConversationController.StopSignSequence();
            EndConversation();
        }
    }

    // Unsubscribes from the sign sequence completion event when this component is destroyed.
    private void OnDestroy()
    {   
        if (npcConversationController != null)
        {
            npcConversationController.OnSequenceCompleted -= EndConversation;
        }
    }

    // Detects when the player enters the NPC's interaction range and displays the conversation prompt.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            interactionPromptText.text = "<sprite name=xa> Inizia conversazione";
        }
    }

    // Detects when the player leaves the NPC's interaction range and hides the conversation prompt.
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            interactionPromptText.text = "";

        }
    }

    /// <summary>
    /// Enables or disables the player's movement, camera movement and ability to open the tablet.
    /// </summary>
    /// <param name="status">True to allow actions, false to prevent them.</param>
    private void SetActionsStatus(bool status)
    {
        player.GetComponent<PlayerMovementController>().MovementAllowed = status;
        player.GetComponentInChildren<CameraController>().CameraMovementAllowed = status;
        player.GetComponentInChildren<TabletController>(true).OpenAllowed = status;
    }

    /// <summary>
    /// Gradually rotates the NPC towards the player's position, ignoring differences in vertical position.
    /// </summary>
    /// <returns>An enumerator used to execute the rotation over multiple frames.</returns>
    private IEnumerator FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );

                yield return null; //wait until next frame
            }

            transform.rotation = targetRotation;
            facePlayerCoroutine = null;
        }
    }

    /// <summary>
    /// Ends the conversation, stops the NPC rotation coroutine, restores player controls and hides the NPC video screen.
    /// </summary>
    private void EndConversation()
    {
        if (facePlayerCoroutine != null)
        {
            StopCoroutine(facePlayerCoroutine);
            facePlayerCoroutine = null;
        }
        conversationIsActive = false;
        cameraController.StopFocusing();
        SetActionsStatus(true);
        npcConversationController.SetVideoScreen(false);
        interactionPromptText.text = "<sprite name=xa> Inizia conversazione";
    }
}
