using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

/// <summary>
/// Controls the hologram display, sign navigation, and playback of sign animations.
/// </summary>
public class HologramController : MonoBehaviour
{
    [SerializeField] private SignManager signManager;
    [SerializeField] private HypothesisController hypothesisController;
    private GameObject hologramVideoScreen;
    private VideoPlayer hologramVideoPlayer;
    private Sign currentSign;

    public Sign CurrentSign => currentSign;

    // Finds and initializes the hologram screen and its video player.
    void Awake()
    {
        hologramVideoScreen = GetComponentsInChildren<Transform>(true).FirstOrDefault(child => child.name == "HologramVideoScreen")?.gameObject;
        hologramVideoScreen.SetActive(false);
        hologramVideoPlayer = GetComponentInChildren<VideoPlayer>(true);
    }

    // Checks gamepad input, saves the current hypothesis, and handles navigation between available signs.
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

    //Resumes playback of the current sign when enabled. If no sign is currently selected, loads the next available sign.
    void OnEnable()
    {
        if (currentSign != null)
        {
            hologramVideoPlayer.clip = currentSign.VideoClip;
            hologramVideoPlayer.Play();
        }
        else
        {
            PlayNextSignAvailable();
        }
    }

    /// <summary>
    /// Finds the next unlocked and incomplete sign, displays its video, and loads its saved hypothesis.
    /// </summary>
    void PlayNextSignAvailable()
    {
        hologramVideoPlayer.Stop();

        currentSign = signManager.GetNextAvailableSign();

        if (currentSign == null)
        {
            //Hides the hologram video screen if no sign is available.
            hologramVideoPlayer.clip = null;
            hologramVideoScreen.SetActive(false);
            return;
        }

        hologramVideoScreen.SetActive(true);

        hologramVideoPlayer.clip = currentSign.VideoClip;
        hologramVideoPlayer.Play();

        hypothesisController.LoadHypothesis(currentSign.PlayerHypothesis);
    }

    /// <summary>
    /// Marks the current sign as completed and loads the next available sign.
    /// </summary>
    public void CompleteCurrentSign()
    {
        if (currentSign == null) return;

        currentSign.CompleteSign();
        PlayNextSignAvailable();
    }

    /// <summary>
    /// Navigates to an adjacent available sign in the specified direction.
    /// </summary>
    /// <param name="direction">The navigation direction: 1 for next, -1 for previous.</param>
    void NavigateSign(int direction)
    {
        if (direction != -1 && direction != 1) return; 

        Sign nextSign = signManager.GetAdjacentAvailableSign(currentSign, direction);

        if (nextSign == null) return;

        currentSign = nextSign;

        hologramVideoPlayer.clip = currentSign.VideoClip;
        hologramVideoPlayer.Play();

        hypothesisController.LoadHypothesis(currentSign.PlayerHypothesis);
    }

    /// <summary>
    /// Saves the current hypothesis to the currently selected sign if its value has changed.
    /// </summary>
    void SaveCurrentHypothesis()
    {
        string text = hypothesisController.GetHypothesis();

        if (currentSign != null && currentSign.PlayerHypothesis != text)
        {
            currentSign.PlayerHypothesis = text;
        }
    }
}
