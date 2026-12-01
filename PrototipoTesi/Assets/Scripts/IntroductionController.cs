using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// Manages the introduction screen and the transition to the game's starting location.
/// Controls player input restrictions until the introduction is completed.
/// </summary>
public class IntroductionController : MonoBehaviour
{
    [SerializeField] private PlayerMovementController movementController;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private TabletController tabletController;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float visibleDuration = 2f;
    private CanvasGroup locationTitleGroup;
    private GameObject introductionPanel;

    // Initializes the introduction screen and disables player controls.
    private void Start()
    {
        //prevent other actions
        movementController.MovementAllowed = false;
        cameraController.CameraMovementAllowed = false;
        tabletController.OpenAllowed = false;

        introductionPanel = transform.Find("IntroductionPanel").gameObject;

        locationTitleGroup = transform.Find("Location").GetComponent<CanvasGroup>();

        locationTitleGroup.alpha = 0f;
    }

    // Checks for the gamepad confirmation button to end the introduction and start the location title transition.
    void Update()
    {
        if (Gamepad.current != null &&
            Gamepad.current.buttonSouth.wasPressedThisFrame && introductionPanel.activeSelf)
        {
            //allow other actions
            movementController.MovementAllowed = true;
            cameraController.CameraMovementAllowed = true;
            tabletController.OpenAllowed = true;

            introductionPanel.SetActive(false);

            StartCoroutine(PlayLocationTransition());
        }
    }

    /// <summary>
    /// Gradually changes the alpha of a CanvasGroup to the specified target value.
    /// </summary>
    /// <param name="group">The CanvasGroup to fade.</param>
    /// <param name="targetAlpha">The target opacity, from 0 (invisible) to 1 (fully visible).</param>
    /// <returns>An enumerator used to execute the fade over multiple frames.</returns>
    private IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha)
    {
        float startAlpha = group.alpha;
        float fadeTime = 0f;

        while (fadeTime < fadeDuration)
        {
            fadeTime += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, fadeTime / fadeDuration);
            yield return null;
        }

        group.alpha = targetAlpha;
    }

    /// <summary>
    /// Sequences the location's fade-in, visible period, and fade-out.
    /// </summary>
    /// <returns>An enumerator used to sequence the transition.</returns>
    private IEnumerator PlayLocationTransition()
    {
        // Fade in 
        yield return FadeCanvasGroup(locationTitleGroup, 1f);

        yield return new WaitForSeconds(visibleDuration);

        // Fade out
        yield return FadeCanvasGroup(locationTitleGroup, 0f);
    }
}
