using UnityEngine;

public class StealthToolPickup : MonoBehaviour, IInteractable
{
    public enum ToolType { Hammer, Cutters }

    [SerializeField] private ToolType toolType;
    private Vector3 startPosition;
    private float phase;

    public void Initialize(ToolType type)
    {
        toolType = type;
        startPosition = transform.position;
        phase = Random.Range(0f, 6.28f);
    }

    private void Start()
    {
        if (startPosition == Vector3.zero)
            startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, 35f * Time.deltaTime, Space.World);
        Vector3 p = startPosition;
        p.y += Mathf.Sin(Time.time * 2f + phase) * 0.08f;
        transform.position = p;
    }

    public string GetInteractPrompt()
    {
        return toolType == ToolType.Hammer ? "Поднять молоток" : "Поднять кусачки";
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