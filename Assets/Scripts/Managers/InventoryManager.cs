using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    private readonly List<InventoryItem> items = new List<InventoryItem>();
    public string EquippedItemName { get; private set; }
    public event Action<string> EquippedItemChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddItem(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return;
        if (!HasItem(itemName))
            items.Add(new InventoryItem(itemName));

        // A newly collected tool is placed in the player's hands.
        if (IsStealthTool(itemName))
            EquipItem(itemName);

        Debug.Log($"[Inventory] Collected: {itemName}");
    }

    public bool HasItem(string itemName)
    {
        return items.Exists(item => string.Equals(
            item.itemName, itemName, StringComparison.OrdinalIgnoreCase));
    }

    public bool EquipItem(string itemName)
    {
        if (!HasItem(itemName)) return false;
        if (string.Equals(EquippedItemName, itemName, StringComparison.OrdinalIgnoreCase))
            return true;

        EquippedItemName = itemName;
        EquippedItemChanged?.Invoke(EquippedItemName);
        return true;
    }

    public void UnequipItem()
    {
        if (EquippedItemName == null) return;
        EquippedItemName = null;
        EquippedItemChanged?.Invoke(null);
    }

    public bool IsEquipped(string itemName)
    {
        return !string.IsNullOrEmpty(EquippedItemName) &&
               string.Equals(EquippedItemName, itemName, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsStealthTool(string itemName)
    {
        return string.Equals(itemName, "Hammer", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(itemName, "Молоток", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(itemName, "Cutters", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(itemName, "Кусачки", StringComparison.OrdinalIgnoreCase);
    }

    public int GetStealthToolCount()
    {
        int count = 0;
        foreach (InventoryItem item in items)
            if (IsStealthTool(item.itemName)) count++;
        return count;
    }

    public string CycleStealthTool()
    {
        List<InventoryItem> tools = items.FindAll(item => IsStealthTool(item.itemName));
        if (tools.Count == 0) return null;

        int current = tools.FindIndex(item => string.Equals(
            item.itemName, EquippedItemName, StringComparison.OrdinalIgnoreCase));
        int next = (current + 1) % tools.Count;
        EquipItem(tools[next].itemName);
        return EquippedItemName;
    }

    public void RemoveItem(string itemName)
    {
        InventoryItem item = items.Find(i => string.Equals(
            i.itemName, itemName, StringComparison.OrdinalIgnoreCase));
        if (item == null) return;

        items.Remove(item);
        if (IsEquipped(itemName)) UnequipItem();
        Debug.Log($"[Inventory] Removed: {itemName}");
    }

    public List<InventoryItem> GetAllItems()
    {
        return items;
    }
}