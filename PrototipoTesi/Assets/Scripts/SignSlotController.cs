using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Handles sign matching and video playback for an individual sign slot in the tablet interface.
/// </summary>
public class SignSlotController : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private HologramController hologramController;
    [SerializeField] private TabletController tabletController;
    private Button slotButton;
    private SlotVideoController signSlotVideo;
    private GameObject videoContainer;
    private TMPro.TMP_Text translationText;

    // Retrieves the required components from this GameObject and its children. Also hides the video container until the sign is correctly matched.
    void Awake()
    {
        slotButton = GetComponent<Button>();
        signSlotVideo = GetComponentInChildren<SlotVideoController>(true); //sees also inactive objects

        translationText = GetComponentsInChildren<TMPro.TMP_Text>(true).FirstOrDefault(text => text.name == "TranslationText");

        if (signSlotVideo != null)
        {
            videoContainer = signSlotVideo.gameObject;
            videoContainer.SetActive(false);
        }
    }

    /// <summary>
    /// Checks whether this slot's sign matches the current hologram sign.
    /// If they match, reveals the video, displays the translation and marks the current sign as completed.
    /// Otherwise, displays an association error message.
    /// </summary>
    public void MatchSign()
    {
        if (signSlotVideo == null || signSlotVideo.Sign == null || hologramController == null || signSlotVideo.Sign.Completed)
        {
            return;
        }

        if (hologramController.CurrentSign == signSlotVideo.Sign)
        {
            videoContainer.SetActive(true);

            if (translationText != null)
            {
                translationText.text = signSlotVideo.Sign.Translation;
            }

            hologramController.CompleteCurrentSign();

            if (EventSystem.current != null && slotButton != null && EventSystem.current.currentSelectedGameObject == slotButton.gameObject)
            {
                signSlotVideo.PlaySign();
            }
        }
        else
        {
            if (tabletController != null)
            {
                tabletController.ShowAssociationErrorMessage();
            }
        }
    }

    // Called when this sign slot is selected in the EventSystem. Plays the sign's video if it has already been matched.
    public void OnSelect(BaseEventData eventData)
    {
        if (signSlotVideo != null && videoContainer != null && videoContainer.activeSelf)
        {
            signSlotVideo.PlaySign();
        }
    }

    // Called when this sign slot is deselected in the EventSystem. Stops the sign's video playback.
    public void OnDeselect(BaseEventData eventData)
    {
        if (signSlotVideo != null && videoContainer != null)
        {
            signSlotVideo.StopSign();
        }
    }
}
