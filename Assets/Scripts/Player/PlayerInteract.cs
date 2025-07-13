using UnityEngine;
using UnityEngine.UI;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction")]
    public float interactRange = 10f;
    public Camera playerCam;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public GameObject interactUI;
    public Text interactText;

    [Header("Crosshair")]
    public Image crosshair; // assign in inspector
    public Color defaultColor = Color.white;
    public Color highlightColor = Color.green;

    [Header("Buttons")]

    public Button hand;
    private IInteractable currentInteractable;

    void Start()
    {
        HideUI();
        if (crosshair != null)
        {
            crosshair.color = defaultColor;
        }
        hand.interactable = false;
    }

    void Update()
    {
        CheckForInteractable();

#if UNITY_EDITOR
        if (Input.GetKeyDown(interactKey))
        {
            InteractButton();
        }
#endif
    }

    public void InteractButton()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
            HideUI();
        }
    }

    void CheckForInteractable()
    {
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                if (currentInteractable != interactable)
                {
                    currentInteractable = interactable;
                    ShowUI(interactable.GetInteractPrompt());
                    SetCrosshairColor(highlightColor);
                    hand.interactable = true;
                }
                return;
            }
        }

        if (currentInteractable != null)
        {
            currentInteractable = null;
            HideUI();
            SetCrosshairColor(defaultColor);
            hand.interactable = false;
        }
    }


    void ShowUI(string prompt)
    {
        if (interactUI != null)
        {
            interactUI.SetActive(true);
            interactText.text = prompt;
        }
    }

    void HideUI()
    {
        if (interactUI != null)
        {
            interactUI.SetActive(false);
        }
    }

    void SetCrosshairColor(Color color)
    {
        if (crosshair != null)
        {
            crosshair.color = color;
        }
    }
}
