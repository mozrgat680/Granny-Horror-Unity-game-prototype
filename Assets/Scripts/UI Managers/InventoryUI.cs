using UnityEngine;
using UnityEngine.UI;
using System.Text;

public class InventoryUI : MonoBehaviour
{
    public Text itemListText;

    void Update()
    {
        if (itemListText == null) return;

        var items = InventoryManager.Instance.GetAllItems();
        StringBuilder sb = new StringBuilder();
        foreach (var item in items)
        {
            sb.AppendLine("Current Key: " + item.itemName);
        }

        itemListText.text = sb.ToString();
    }
}
