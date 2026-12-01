using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Manages the sequence of sign videos shown during an NPC conversation.
/// Unlocks the corresponding signs after their videos have finished playing and notifies other components when the sequence is completed.
/// </summary>
public class NPCConversationController : MonoBehaviour
{
    [SerializeField] private string[] signNamesToUnlock;
    [SerializeField] private NotificationController notificationController;
    [SerializeField] private SignManager signManager;
    private int currentSignIndex = 0;
    private Coroutine gestureCoroutine;
    private VideoPlayer npcVideoPlayer;
    private GameObject npcVideoScreen;

    public event System.Action OnSequenceCompleted;

    // Finds the NPC's video player and video screen. Hides the video screen when the component is initialized.
    private void Awake()
    {
        npcVideoPlayer = GetComponentInChildren<VideoPlayer>(true);

        npcVideoScreen = GetComponentsInChildren<Transform>(true).FirstOrDefault(child => child.name == "NPCVideoScreen")?.gameObject;

        if (npcVideoScreen != null)
        {
            npcVideoScreen.SetActive(false);
        }
        else
        {
            Debug.LogWarning("NPCVideoScreen not found.", this);
        }
    }

    /// <summary>
    /// Starts the sign video sequence from the beginning.
    /// </summary>
    public void StartSignSequence()
    {
        currentSignIndex = 0;
        gestureCoroutine = StartCoroutine(PlaySignSequence());
    }

    /// <summary>
    /// Plays each sign video in the configured sequence.
    /// Unlocks each sign after its video finishes playing and displays a notification when a new sign is unlocked.
    /// Invokes the completion event when the sequence ends.
    /// </summary>
    /// <returns>An enumerator used to execute the sequence over multiple frames.</returns>
    private IEnumerator PlaySignSequence()
    {
        while (currentSignIndex < signNamesToUnlock.Length)
        {
            string signName = signNamesToUnlock[currentSignIndex];
            Sign sign = signManager.GetSignFromName(signName);

            if (sign == null || sign.VideoClip == null)
            {
                Debug.LogWarning("Sign or video clip is missing: " + signName, this);
                currentSignIndex++;
                continue;
            }

            npcVideoPlayer.Stop();
            npcVideoPlayer.clip = sign.VideoClip;
            npcVideoPlayer.Play();

            yield return new WaitUntil(() => npcVideoPlayer.isPlaying);
            yield return new WaitWhile(() => npcVideoPlayer.isPlaying);


            if (!sign.Unlocked)
            {
                signManager.UnlockSign(sign);
                
                if (notificationController != null)
                {
                    notificationController.ShowNewSignNotification();
                }
            }

            currentSignIndex++;
        }

        npcVideoPlayer.Stop();
        gestureCoroutine = null;
        OnSequenceCompleted?.Invoke(); //executes the metods subscribed to the event OnSequenceCompleted
    }

    /// <summary>
    /// Stops the sign sequence, resets its index and stops the currently playing video.
    /// </summary>
    public void StopSignSequence()
    {
        if (gestureCoroutine != null)
        {
            StopCoroutine(gestureCoroutine);
            gestureCoroutine = null;
        }

        currentSignIndex = 0;
        npcVideoPlayer.Stop();
    }

    /// <summary>
    /// Shows or hides the NPC's video screen.
    /// </summary>
    /// <param name="status">True to show the screen, false to hide it.</param>
    public void SetVideoScreen(bool status)
    {
        if (npcVideoScreen != null)
        {
            npcVideoScreen.SetActive(status);
        }
    }

    /// <summary>
    /// Gets the GameObject displaying the NPC's video.
    /// </summary>
    /// <returns>The NPC video screen, or null if it was not found.</returns>
    public GameObject GetVideoScreen()
    {
        return npcVideoScreen;
    }
}
