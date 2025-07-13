using UnityEngine;

public class KeyItem : MonoBehaviour, IInteractable
{
    public string keyName = "Main Door Key";

    public string GetInteractPrompt()
    {
        return $"Pick up {keyName}";
    }

    public void Interact()
    {
        InventoryManager.Instance.AddItem(keyName);
        FindObjectOfType<ObjectiveManager>().CompleteCurrentObjective();

        Destroy(gameObject);
    }
}
