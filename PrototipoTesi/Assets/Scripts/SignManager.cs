using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Represents a sign during gameplay.
/// Stores a reference to its static data and manages its runtime state.
/// </summary>
[System.Serializable]
public class Sign
{
    [SerializeField] private SignData signData; 
    [HideInInspector][SerializeField] private bool unlocked;
    [HideInInspector][SerializeField] private bool completed;
    [HideInInspector][SerializeField] private string playerHypothesis;
 
    public string SignID => signData.SignID; 
    public VideoClip VideoClip => signData.VideoClip; 
    public bool Unlocked => unlocked; 
    public bool Completed => completed; 
    public string PlayerHypothesis
    {
        get => playerHypothesis;
        set => playerHypothesis = value;
    }
    public string Translation => signData.Translation; 

    public Sign(SignData data)
    {
        signData = data;
        unlocked = false;
        completed = false;
        playerHypothesis = "";
    }

    /// <summary>
    /// Marks the sign as completed. 
    /// A sign can be completed only once.  
    /// </summary>
    public void CompleteSign()
    {
        completed = true;
    }

    /// <summary>
    /// Unlocks the sign.
    /// A sign can be unlocked only once. 
    /// </summary>
    public void UnlockSign()
    {
        unlocked = true;
    }
}

/// <summary>
/// Manages the collection of signs available in the game.
/// </summary>
public class SignManager : MonoBehaviour
{
    private List<Sign> signs;

    //Loads all SignData assets and creates a runtime Sign instance for each unique sign ID.
    void Awake()
    {
        SignData[] signDataAssets = Resources.LoadAll<SignData>("Signs");
        
        signs = new List<Sign>();

        foreach (SignData data in signDataAssets)
        {
            if (signs.Exists(sign => sign.SignID == data.SignID))
            {
                Debug.LogWarning("Duplicate sign ID: " + data.SignID);
                continue;
            }

            signs.Add(new Sign(data));
        }
    }

    /// <summary>
    /// Unlocks the specified sign.
    /// </summary>
    /// <param name="sign">The sign to unlock.</param>
    public void UnlockSign(Sign sign)
    {
        if (sign == null)
        {
            Debug.LogWarning("Cannot unlock a null sign.");
            return;
        }

        sign.UnlockSign();
    }

    /// <summary>
    /// Returns the first sign that is unlocked but not completed.
    /// </summary>
    /// <returns>The next available sign, or null if none is available.</returns>
    public Sign GetNextAvailableSign()
    {
        foreach (Sign sign in signs)
        {
            if (sign.Unlocked && !sign.Completed)
            {
                return sign;
            }
        }

        return null;
    }

    /// <summary>
    /// Searches for the next available sign in the specified direction relative to the current sign.
    /// </summary>
    /// <param name="currentSign">The sign from which to start searching.</param>
    /// <param name="direction">The search direction: 1 for forward, -1 for backward.</param>
    /// <returns>The next available sign, or null if none is found.</returns>
    public Sign GetAdjacentAvailableSign(Sign currentSign, int direction)
    {
        if (direction != 1 && direction != -1) return null;

        int currentIndex = signs.IndexOf(currentSign);

        if (currentIndex == -1)
        {
            Debug.LogWarning("Current sign not found.");
            return null;
        }

        int nextIndex = currentIndex + direction;

        while (nextIndex >= 0 && nextIndex < signs.Count)
        {
            if (signs[nextIndex].Unlocked && !signs[nextIndex].Completed)
            {
                return signs[nextIndex];
            }

            nextIndex += direction;
        }

        return null;
    }

    /// <summary>
    /// Searches for a sign using its unique ID.
    /// </summary>
    /// <param name="signName">The ID of the sign to find.</param>
    /// <returns>The matching sign, or null if it is not found.</returns>
    public Sign GetSignFromName(string signName)
    {
        foreach (Sign sign in signs)
        {
            if (sign.SignID == signName)
                return sign;
        }

        Debug.LogWarning("Sign not found: " + signName);
        return null;
    }
}