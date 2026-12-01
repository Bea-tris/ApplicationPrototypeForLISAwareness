using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Linq;

/// <summary>
/// Manages the tablet interface, including opening and closing it, navigating between pages, and displaying association error messages.
/// </summary>
public class TabletController : MonoBehaviour
{
    [SerializeField] private GameObject tablet;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private PlayerMovementController movementController;
    [SerializeField] private GameObject errorMessage;
    private bool openAllowed = true;
    private bool isTabletOpen = false;
    private GameObject[] pages;
    private int currentPageIndex = 0;

    public bool OpenAllowed
    {
        get => openAllowed; 
        set => openAllowed = value;
    }

    // Finds all tablet pages, sorts them by name and initializes the tablet in its closed state.
    void Start()
    {
        if (tablet == null)
        {
            Debug.LogError("Tablet GameObject is not assigned.", this);
            return;
        }

        //retrive all the pages
        List<GameObject> foundPages = new List<GameObject>();

        RectTransform[] allPanels = tablet.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform panel in allPanels)
        {
            if (panel.CompareTag("TabletPage"))
            {
                foundPages.Add(panel.gameObject);
            }
        }

        pages = foundPages.OrderBy(page => page.name).ToArray();

        if (tablet == null)
        {
            Debug.LogError("Tablet GameObject is not assigned.", this);
            return;
        }

        tablet.SetActive(false);
    }

    // Checks gamepad input to open or close the tablet and navigate between its pages.
    void Update()
    {
        if (Gamepad.current == null) return;

        if (Gamepad.current.buttonNorth.wasPressedThisFrame && openAllowed)
        {
            ToggleTablet();
        }

        if (Gamepad.current.rightShoulder.wasPressedThisFrame)
        {
            ShowPage(currentPageIndex + 1);
        }

        if (Gamepad.current.leftShoulder.wasPressedThisFrame)
        {
            ShowPage(currentPageIndex - 1);
        }
    }

    /// <summary>
    /// Displays the association error message.
    /// </summary>
    public void ShowAssociationErrorMessage()
    {
        if (errorMessage == null) return;

        errorMessage.SetActive(true);

        StartCoroutine(HideAssociationErrorAfterDelay());
    }

    /// <summary>
    /// Hides the association error message after a two-second delay.
    /// </summary>
    /// <returns>An enumerator used to execute the delay over time.</returns>
    IEnumerator HideAssociationErrorAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        errorMessage.SetActive(false);
    }

    /// <summary>
    /// Opens or closes the tablet and enables or disables player movement and camera controls accordingly.
    /// Displays the current tablet page.
    /// </summary>
    void ToggleTablet()
    {
        isTabletOpen = !isTabletOpen;
        tablet.SetActive(isTabletOpen);

        //movements allowed/not allowed
        if (cameraController != null)
        {
            cameraController.CameraMovementAllowed = !isTabletOpen;
        }

        if (movementController != null)
        {
            movementController.MovementAllowed = !isTabletOpen;
        }

        ShowPage(currentPageIndex);
    }

    /// <summary>
    /// Displays the specified tablet page, ensuring its index stays within the available page boundaries.
    /// Selects the first button on the page when available.
    /// </summary>
    /// <param name="pageIndex">Index of the page to display.</param>
    void ShowPage(int pageIndex)
    {
        if (pages.Length == 0) return;

        //boudaries
        pageIndex = Mathf.Max(pageIndex, 0);
        pageIndex = Mathf.Min(pageIndex, pages.Length - 1);

        //resets all the pages
        foreach (GameObject page in pages)
        {
            page.SetActive(false);
        }

        pages[pageIndex].SetActive(true);
        currentPageIndex = pageIndex;

        Button firstButton = pages[pageIndex].GetComponentInChildren<Button>();

        if (firstButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }
    }
}
