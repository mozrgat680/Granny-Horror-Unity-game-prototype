using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public string requiredKey = ""; // Leave empty for no key
    public bool isOpen = false;
    public bool isEscapeGate = false;
    public string GetInteractPrompt()
    {
        if (isOpen)
            return "Door is already open";

        if (string.IsNullOrEmpty(requiredKey))
            return "Open Door with Key";

        return InventoryManager.Instance.HasItem(requiredKey)
            ? "Open Door with Key"
            : $"Locked: Requires {requiredKey}";
    }

    public void Interact()
    {
        if (isOpen) return;

        if (string.IsNullOrEmpty(requiredKey))
        {
            OpenDoor();
            return;
        }

        if (InventoryManager.Instance.HasItem(requiredKey))
        {
            InventoryManager.Instance.RemoveItem(requiredKey); // optional
            FindObjectOfType<ObjectiveManager>().CompleteCurrentObjective();

            OpenDoor();
        }
        else
        {
            Debug.Log("You need a key.");
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        Debug.Log("Door opened.");
        this.gameObject.SetActive(false);
        if (isEscapeGate)
        {
            GameEvents.OnPlayerEscaped?.Invoke();
        }

    }
}
