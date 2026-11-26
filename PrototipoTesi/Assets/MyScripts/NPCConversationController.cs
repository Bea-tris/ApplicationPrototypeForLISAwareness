using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Video;

public class NPCConversationController : MonoBehaviour
{
    public string[] signNamesToUnlock;
    public NotificationController notificationController;
    public SignManager signManager;
    public event System.Action OnSequenceCompleted;

    private int currentSignIndex = 0;
    private Coroutine gestureCoroutine;
    private VideoPlayer npcVideoPlayer;
    private GameObject npcVideoScreen;
    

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

    public void StartSignSequence()
    {
        currentSignIndex = 0;
        gestureCoroutine = StartCoroutine(PlaySignSequence());
    }

    private IEnumerator PlaySignSequence()
    {
        while (currentSignIndex < signNamesToUnlock.Length)
        {
            string signName = signNamesToUnlock[currentSignIndex];
            Sign sign = signManager.GetSignByName(signName);

            if (sign == null || sign.videoClip == null)
            {
                Debug.LogWarning("Sign or video clip is missing: " + signName, this);
                currentSignIndex++;
                continue;
            }

            npcVideoPlayer.Stop();
            npcVideoPlayer.clip = sign.videoClip;
            npcVideoPlayer.Play();

            yield return new WaitUntil(() => npcVideoPlayer.isPlaying);
            yield return new WaitWhile(() => npcVideoPlayer.isPlaying);


            if (!sign.unlocked)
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
        OnSequenceCompleted?.Invoke();
    }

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

    public void SetVideoScreen(bool status)
    {
        if (npcVideoScreen != null)
        {
            npcVideoScreen.SetActive(status);
        }
    }
}
