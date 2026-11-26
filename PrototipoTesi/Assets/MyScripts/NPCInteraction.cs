using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class NPCInteraction : MonoBehaviour
{
    private bool isPlayerNear = false;
    public TMP_Text interactionPromptText;
    public Transform player;
    public float rotationSpeed = 5f;

    public NPCConversationController npcConversationController;

    private bool conversationIsActive = false;
    private bool isTurning = false;
    private CameraController cameraController;

    private void Start()
    {
        cameraController = player.GetComponentInChildren<CameraController>();

    }

    private void Update()
    {
        if (Gamepad.current == null) return;
        
        if (isTurning)
        {
            FacePlayer();
        }

        if (isPlayerNear && Gamepad.current.buttonSouth.wasPressedThisFrame && !conversationIsActive)
        {
            conversationIsActive = true;
            //prevent any other actions
            SetActionsStatus(false);
            isTurning = true;
            npcConversationController.SetVideoScreen(true);
            npcConversationController.StartSignSequence();
            interactionPromptText.text = "<sprite name=xb> Esci conversazione";

            cameraController.StartFocusing(transform);
        }

        if (conversationIsActive && Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            npcConversationController.StopSignSequence();
            EndConversation();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            interactionPromptText.text = "<sprite name=xa> Inizia conversazione";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            interactionPromptText.text = "";

        }
    }

    private void SetActionsStatus(bool status)
    {
        player.GetComponent<PlayerMovementController>().movementAllowed = status;
        player.GetComponentInChildren<CameraController>().cameraMovementAllowed = status;
        player.GetComponentInChildren<TabletController>(true).openAllowed = status;
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                isTurning = false;
            }
        }
    }

    private void OnEnable()
    {
        if (npcConversationController != null)
        {
            npcConversationController.OnSequenceCompleted += EndConversation;
        }
    }

    private void OnDisable()
    {
        if (npcConversationController != null)
        {
            npcConversationController.OnSequenceCompleted -= EndConversation;
        }
    }

    private void EndConversation()
    {
        isTurning = false;
        conversationIsActive = false;
        cameraController.StopFocusing();
        SetActionsStatus(true);
        npcConversationController.SetVideoScreen(false);
        interactionPromptText.text = "<sprite name=xa> Inizia conversazione";
    }
}
