using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class HologramController : MonoBehaviour
{
    public SignManager signManager;
    public HypothesisController hypothesisController;

    private GameObject hologramVideoScreen;
    private VideoPlayer hologramVideoPlayer;
    private Sign currentSign;
    public Sign CurrentSign => currentSign;

    void Awake()
    {
        hologramVideoScreen = GetComponentsInChildren<Transform>(true).FirstOrDefault(child => child.name == "HologramVideoScreen").gameObject;
        hologramVideoScreen.SetActive(false);
        hologramVideoPlayer = GetComponentInChildren<VideoPlayer>(true);
    }

    void Update()
    {
        if (Gamepad.current == null) return;

        SaveCurrentHypothesis();

        if (Gamepad.current.rightTrigger.wasPressedThisFrame)
        {
            NavigateSign(1); //go to next
        }

        if (Gamepad.current.leftTrigger.wasPressedThisFrame)
        {
            NavigateSign(-1); //go to previous
        }
    }

    void OnEnable()
    {
        if (currentSign != null)
        {
            hologramVideoPlayer.clip = currentSign.videoClip;
            hologramVideoPlayer.Play();
        }
        else
        {
            PlayNextSignAvailable();
        }
    }

    void PlayNextSignAvailable()
    {
        hologramVideoPlayer.Stop();

        currentSign = signManager.GetNextAvailableSign();

        if (currentSign == null)
        {
            hologramVideoPlayer.clip = null;
            hologramVideoScreen.SetActive(false);
            return;
        }

        hologramVideoScreen.SetActive(true);

        hologramVideoPlayer.clip = currentSign.videoClip;
        hologramVideoPlayer.Play();

        hypothesisController.LoadHypothesis(currentSign.playerHypothesis);
    }

    public void CompleteCurrentSign()
    {
        if (currentSign == null) return;

        currentSign.CompleteSign();
        PlayNextSignAvailable();
    }

    //navigate to the next animation if available, direction is +1/-1 (next/previous)
    void NavigateSign(int direction)
    {
        if (direction != -1 || direction != 1) return; 

        SaveCurrentHypothesis();

        Sign nextSign = signManager.GetAdjacentAvailableSign(currentSign, direction);

        if (nextSign == null) return;

        currentSign = nextSign;

        hologramVideoPlayer.clip = currentSign.videoClip;
        hologramVideoPlayer.Play();

        hypothesisController.LoadHypothesis(currentSign.playerHypothesis);
    }

    void SaveCurrentHypothesis()
    {
        string text = hypothesisController.GetHypothesis();

        if (currentSign != null && currentSign.playerHypothesis != text)
        {
            currentSign.playerHypothesis = text;
        }
    }
}
