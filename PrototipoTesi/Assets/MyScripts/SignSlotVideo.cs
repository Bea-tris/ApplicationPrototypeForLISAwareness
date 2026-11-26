using UnityEngine;
using UnityEngine.Video;

public class SignSlotVideo : MonoBehaviour
{
    public string signName;
    public SignManager signManager;

    private VideoPlayer signVideoPlayer;
    private Sign cachedSign;
    private bool signLookupAttempted;


    public Sign sign
    {
        get
        {
            if (!signLookupAttempted && signManager != null)
            {
                cachedSign = signManager.GetSignByName(signName);
                signLookupAttempted = true;
            }

            return cachedSign;
        }
    }

    private void Awake()
    { 
        signVideoPlayer = GetComponent<VideoPlayer>();
    }

    public void PlaySign()
    {
        if (signVideoPlayer != null && sign != null && sign.videoClip != null)
        {
            signVideoPlayer.clip = sign.videoClip;
            signVideoPlayer.Play();
        }
    }

    public void StopSign()
    {
        if (signVideoPlayer != null)
        {
            signVideoPlayer.Stop();
        }
    }
}