using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Manages the video playback associated with a sign slot and retrieves the corresponding Sign from the SignManager.
/// </summary>
public class SlotVideoController : MonoBehaviour
{
    [SerializeField] private string signName;
    [SerializeField] private SignManager signManager;
    private VideoPlayer signVideoPlayer;
    private Sign cachedSign;
    private bool signLookupAttempted;

    /// <summary>
    /// Gets the Sign associated with this slot.
    /// Retrieves it from the SignManager on the first access and caches the result.
    /// </summary>
    public Sign Sign
    {
        get
        {
            if (!signLookupAttempted && signManager != null)
            {
                cachedSign = signManager.GetSignFromName(signName);
                signLookupAttempted = true;
            }

            return cachedSign;
        }
    }

    // Retrieves the VideoPlayer component attached to this GameObject.
    private void Awake()
    { 
        signVideoPlayer = GetComponent<VideoPlayer>();
    }

    /// <summary>
    /// Assigns the associated sign's video clip to the VideoPlayer and starts playback if the required references are available.
    /// </summary>
    public void PlaySign()
    {
        if (signVideoPlayer != null && Sign != null && Sign.VideoClip != null)
        {
            signVideoPlayer.clip = Sign.VideoClip;
            signVideoPlayer.Play();
        }
    }

    /// <summary>
    /// Stops playback of the sign's video.
    /// </summary>
    public void StopSign()
    {
        if (signVideoPlayer != null)
        {
            signVideoPlayer.Stop();
        }
    }
}