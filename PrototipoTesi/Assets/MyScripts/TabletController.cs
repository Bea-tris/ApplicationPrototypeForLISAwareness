using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Linq;

public class TabletController : MonoBehaviour
{
    public GameObject tablet;
    public CameraController cameraController;
    public PlayerMovementController movementController;
    public GameObject errorMessage;
    public bool openAllowed = true;
    private bool isTabletOpen = false;

    private GameObject[] pages;
    private int currentPageIndex = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    // Update is called once per frame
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

    public void ShowAssociationErrorMessage()
    {
        if (errorMessage == null) return;

        errorMessage.SetActive(true);

        StartCoroutine(HideAssociationErrorAfterDelay());
    }

    IEnumerator HideAssociationErrorAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        errorMessage.SetActive(false);
    }

    void ToggleTablet()
    {
        isTabletOpen = !isTabletOpen;
        tablet.SetActive(isTabletOpen);

        //movements allowed/not allowed
        if (cameraController != null)
        {
            cameraController.cameraMovementAllowed = !isTabletOpen;
        }

        if (movementController != null)
        {
            movementController.movementAllowed = !isTabletOpen;
        }

        ShowPage(currentPageIndex);
    }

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
