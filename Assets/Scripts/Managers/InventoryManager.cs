using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    private List<InventoryItem> items = new List<InventoryItem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddItem(string itemName)
    {
        items.Add(new InventoryItem(itemName));
        Debug.Log($"[Inventory] Collected: {itemName}");
    }

    public bool HasItem(string itemName)
    {
        return items.Exists(item => item.itemName == itemName);
    }

    public void RemoveItem(string itemName)
    {
        var item = items.Find(i => i.itemName == itemName);
        if (item != null)
        {
            items.Remove(item);
            Debug.Log($"[Inventory] Removed: {itemName}");
        }
    }

    public List<InventoryItem> GetAllItems()
    {
        return items;
    }
}
