using UnityEngine;
using System.Collections;

public class NotificationController : MonoBehaviour
{
    public float fadeDuration = 0.5f;
    public float visibleDuration = 2f;

    private Coroutine notificationCoroutine;
    private CanvasGroup notificationGroup;
    private void Awake()
    {
        notificationGroup = GetComponentInChildren<CanvasGroup>(true);
    }

    public void ShowNewSignNotification()
    {
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(ShowNotification());
    }

    private IEnumerator ShowNotification()
    {
        yield return Fade(0f, 1f);
        yield return new WaitForSeconds(visibleDuration);
        yield return Fade(1f, 0f);

        notificationCoroutine = null;
    }

    private IEnumerator Fade(float start, float end)
    {
        float fadingTime = 0f;

        while (fadingTime < fadeDuration)
        {
            fadingTime += Time.deltaTime;
            notificationGroup.alpha = Mathf.Lerp(start, end, fadingTime / fadeDuration);
            yield return null;
        }

        notificationGroup.alpha = end;
    }
}