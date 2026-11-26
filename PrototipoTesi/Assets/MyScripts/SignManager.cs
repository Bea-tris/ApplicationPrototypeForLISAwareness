using UnityEngine;
using UnityEngine.Video;

[System.Serializable]
public class Sign
{
    public string name;
    public VideoClip videoClip;
    public bool unlocked;
    [HideInInspector] public bool completed;
    [HideInInspector] public string playerHypothesis;
    public string translation;

    public void CompleteSign()
    {
        completed = true;
    }

    public void SaveHypothesis(string hypothesis)
    {
        playerHypothesis = hypothesis;
    }
}

public class SignManager : MonoBehaviour
{
    public Sign[] signs;

    public void UnlockSign(Sign sign)
    {
        if (sign == null)
        {
            Debug.LogWarning("Cannot unlock a null sign.");
            return;
        }

        sign.unlocked = true;
    }

    public bool AreSignsMatching(Sign sign1, Sign sign2)
    {
        return ReferenceEquals(sign1, sign2);
    }

    public Sign GetNextAvailableSign()
    {
        foreach (Sign sign in signs)
        {
            if (sign.unlocked && !sign.completed)
            {
                return sign;
            }
        }

        return null;
    }

    public Sign GetAdjacentAvailableSign(Sign currentSign, int direction)
    {
        int currentIndex = System.Array.IndexOf(signs, currentSign);

        if (currentIndex == -1)
        {
            Debug.LogWarning("Current sign not found.");
            return null;
        }

        int nextIndex = currentIndex + direction;

        while (nextIndex >= 0 && nextIndex < signs.Length)
        {
            if (signs[nextIndex].unlocked && !signs[nextIndex].completed)
            {
                return signs[nextIndex];
            }

            nextIndex += direction;
        }

        return null;
    }

    public Sign GetSignByName(string signName)
    {
        foreach (Sign sign in signs)
        {
            if (sign.name == signName)
            {
                return sign;
            }
        }

        Debug.LogWarning("Sign not found: " + signName);
        return null;
    }
}