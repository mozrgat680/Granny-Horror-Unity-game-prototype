using UnityEngine;

/// <summary>World pickup for the two stealth tools. Set toolName to Hammer or Cutters in the Inspector.</summary>
public class StealthToolPickup : MonoBehaviour, IInteractable
{
    public enum ToolType { Hammer, Cutters }
    [SerializeField] private ToolType toolType;

    public string GetInteractPrompt()
    {
        return toolType == ToolType.Hammer ? "Взять молоток" : "Взять кусачки";
    }

    public void Interact()
    {
        if (InventoryManager.Instance == null) return;

        string itemName = toolType == ToolType.Hammer ? "Hammer" : "Cutters";
        InventoryManager.Instance.AddItem(itemName);
        InventoryManager.Instance.EquipItem(itemName);
        Destroy(gameObject);
    }
}