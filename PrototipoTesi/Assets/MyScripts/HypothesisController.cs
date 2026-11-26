using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HypothesisController : MonoBehaviour
{
    public TMP_InputField hypothesisInputField;
    public Button writeHypothesisButton;
    public HologramController hologramController;

    public void StartEditingHypothesis()
    {
        hypothesisInputField.interactable = true;
        hypothesisInputField.ActivateInputField();
    }

    public void FinishEditingHypothesis()
    {
        hypothesisInputField.interactable = false;
        EventSystem.current.SetSelectedGameObject(writeHypothesisButton.gameObject);
    }

    public string GetHypothesis()
    {
        if (hypothesisInputField == null) return "";

        return hypothesisInputField.text;
    }

    public void LoadHypothesis(string signHypothesis)
    {
        if (hypothesisInputField == null) return;

        hypothesisInputField.text = signHypothesis;
    }
}
