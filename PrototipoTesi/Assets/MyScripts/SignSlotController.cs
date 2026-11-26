using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class SignSlotController : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public HologramController hologramController;
    public TabletController tabletController;

    private Button slotButton;
    private SignSlotVideo signSlotVideo;
    private GameObject videoContainer;
    private TMPro.TMP_Text translationText;

    void Awake()
    {
        slotButton = GetComponent<Button>();
        signSlotVideo = GetComponentInChildren<SignSlotVideo>(true); //sees also inactive objects

        translationText = GetComponentsInChildren<TMPro.TMP_Text>(true).FirstOrDefault(text => text.name == "TranslationText");

        if (signSlotVideo != null)
        {
            videoContainer = signSlotVideo.gameObject;
            videoContainer.SetActive(false);
        }
    }

    public void MatchSign()
    {
        if (signSlotVideo == null || signSlotVideo.sign == null || hologramController == null || signSlotVideo.sign.completed)
        {
            return;
        }

        if (hologramController.CurrentSign == signSlotVideo.sign)
        {
            videoContainer.SetActive(true);

            if (translationText != null)
            {
                translationText.text = signSlotVideo.sign.translation;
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

    public void OnSelect(BaseEventData eventData)
    {
        if (signSlotVideo != null && videoContainer != null && videoContainer.activeSelf)
        {
            signSlotVideo.PlaySign();
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (signSlotVideo != null && videoContainer != null)
        {
            signSlotVideo.StopSign();
        }
    }
}
