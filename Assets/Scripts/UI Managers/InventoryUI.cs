using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Text itemListText;

    private void Update()
    {
        if (itemListText == null || InventoryManager.Instance == null) return;

        StringBuilder text = new StringBuilder();
        foreach (InventoryItem item in InventoryManager.Instance.GetAllItems())
        {
            string label = item.itemName;
            if (label == "Hammer") label = "Молоток";
            else if (label == "Cutters") label = "Кусачки";
            text.AppendLine("Предмет: " + label);
        }

        string equipped = InventoryManager.Instance.EquippedItemName;
        if (!string.IsNullOrEmpty(equipped))
        {
            if (equipped == "Hammer") equipped = "Молоток";
            else if (equipped == "Cutters") equipped = "Кусачки";
            text.AppendLine("В руках: " + equipped);
        }

        itemListText.text = text.ToString();
    }
}