using UnityEngine;
using System.Collections;

/// <summary>
/// Controls the notification displayed when the player unlocks a new sign.
/// </summary>
public class NotificationController : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float visibleDuration = 2f;

    private Coroutine notificationCoroutine;
    private CanvasGroup notificationGroup;

    // Retrieves the CanvasGroup used by the notification.
    private void Awake()
    {
        notificationGroup = GetComponentInChildren<CanvasGroup>(true);
    }

    /// <summary>
    /// Starts displaying the new sign notification.
    /// Stops any currently running notification before starting a new one.
    /// </summary>
    public void ShowNewSignNotification()
    {
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(ShowNotification());
    }

    /// <summary>
    /// Sequences the notification's fade-in, visible period, and fade-out.
    /// </summary>
    /// <returns>An enumerator used to execute the notification over multiple frames.</returns>
    private IEnumerator ShowNotification()
    {
        yield return Fade(1f);
        yield return new WaitForSeconds(visibleDuration);
        yield return Fade(0f);

        notificationCoroutine = null;
    }

    /// <summary>
    /// Gradually changes the alpha of the notification to the specified target value.
    /// </summary>
    /// <param name="targetAlpha">The target opacity, from 0 (invisible) to 1 (fully visible).</param>
    /// <returns>An enumerator used to execute the fade over multiple frames.</returns>
    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = notificationGroup.alpha;
        float fadingTime = 0f;

        while (fadingTime < fadeDuration)
        {
            fadingTime += Time.deltaTime;
            notificationGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, fadingTime / fadeDuration);
            yield return null;
        }

        notificationGroup.alpha = targetAlpha;
    }
}