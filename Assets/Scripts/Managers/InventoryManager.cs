using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    private readonly List<InventoryItem> items = new List<InventoryItem>();
    public string EquippedItemName { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddItem(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return;
        items.Add(new InventoryItem(itemName));
        // Newly collected stealth tools are automatically put in the player's hands.
        if (IsStealthTool(itemName)) EquippedItemName = itemName;
        Debug.Log($"[Inventory] Collected: {itemName}");
    }

    public bool HasItem(string itemName) =>
        items.Exists(item => string.Equals(item.itemName, itemName, System.StringComparison.OrdinalIgnoreCase));

    public bool EquipItem(string itemName)
    {
        if (!HasItem(itemName) || !IsStealthTool(itemName)) return false;
        EquippedItemName = itemName;
        return true;
    }

    public void UnequipItem() => EquippedItemName = null;

    public bool IsEquipped(string itemName) =>
        !string.IsNullOrEmpty(EquippedItemName) &&
        string.Equals(EquippedItemName, itemName, System.StringComparison.OrdinalIgnoreCase);

    public static bool IsStealthTool(string itemName) =>
        string.Equals(itemName, "Hammer", System.StringComparison.OrdinalIgnoreCase) ||
        string.Equals(itemName, "Cutters", System.StringComparison.OrdinalIgnoreCase) ||
        string.Equals(itemName, "Кусачки", System.StringComparison.OrdinalIgnoreCase) ||
        string.Equals(itemName, "Молоток", System.StringComparison.OrdinalIgnoreCase);

    public void RemoveItem(string itemName)
    {
        var item = items.Find(i => string.Equals(i.itemName, itemName, System.StringComparison.OrdinalIgnoreCase));
        if (item != null)
        {
            items.Remove(item);
            if (IsEquipped(itemName)) UnequipItem();
            Debug.Log($"[Inventory] Removed: {itemName}");
        }
    }

    public System.Collections.Generic.List<InventoryItem> GetAllItems() => items;
}