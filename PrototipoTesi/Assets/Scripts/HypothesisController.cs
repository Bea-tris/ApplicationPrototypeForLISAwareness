using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Manages the player's hypothesis input field, allowing them to write, retrieve and load hypotheses for signs.
/// </summary>
public class HypothesisController : MonoBehaviour
{
    [SerializeField] private TMP_InputField hypothesisInputField;
    [SerializeField] private Button writeHypothesisButton;

    /// <summary>
    /// Enables the hypothesis input field and activates it for editing.
    /// </summary>
    public void StartEditingHypothesis()
    {
        hypothesisInputField.interactable = true;
        hypothesisInputField.ActivateInputField();
    }

    /// <summary>
    /// Disables the input field and returns UI selection to the write hypothesis button.
    /// </summary>
    public void FinishEditingHypothesis()
    {
        hypothesisInputField.interactable = false;
        EventSystem.current.SetSelectedGameObject(writeHypothesisButton.gameObject);
    }

    /// <summary>
    /// Retrieves the text currently entered in the hypothesis input field.
    /// </summary>
    /// <returns>The player's hypothesis, or an empty string if the input field is missing.</returns>
    public string GetHypothesis()
    {
        if (hypothesisInputField == null) return "";

        return hypothesisInputField.text;
    }

    /// <summary>
    /// Loads a previously saved hypothesis into the input field.
    /// </summary>
    /// <param name="signHypothesis">The hypothesis to display.</param>
    public void LoadHypothesis(string signHypothesis)
    {
        if (hypothesisInputField == null) return;

        hypothesisInputField.text = signHypothesis;
    }
}
