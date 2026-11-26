using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class IntroductionController : MonoBehaviour
{
    public PlayerMovementController movementController;
    public CameraController cameraController;
    public TabletController tabletController;

    private CanvasGroup locationTitleGroup;
    private GameObject introductionPanel;

    private void Start()
    {
        //prevent other actions
        movementController.movementAllowed = false;
        cameraController.cameraMovementAllowed = false;
        tabletController.openAllowed = false;

        introductionPanel = transform.Find("IntroductionPanel").gameObject;

        locationTitleGroup = transform.Find("Location").GetComponent<CanvasGroup>();

        locationTitleGroup.alpha = 0f;
    }

    void Update()
    {
        if (Gamepad.current != null &&
            Gamepad.current.buttonSouth.wasPressedThisFrame && introductionPanel.activeSelf)
        {
            //allow other actions
            movementController.movementAllowed = true;
            cameraController.cameraMovementAllowed = true;
            tabletController.openAllowed = true;

            introductionPanel.SetActive(false);

            StartCoroutine(PlayLocationTransition());
        }
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha, float duration)
    {
        float startAlpha = group.alpha;
        float fadeTime = 0f;

        while (fadeTime < duration)
        {
            fadeTime += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, fadeTime / duration);
            yield return null;
        }

        group.alpha = targetAlpha;
    }

    private IEnumerator PlayLocationTransition()
    {
        // Fade in 
        yield return FadeCanvasGroup(locationTitleGroup, 1f, 1f);

        yield return new WaitForSeconds(2f);

        // Fade out
        yield return FadeCanvasGroup(locationTitleGroup, 0f, 1f);
    }
}
