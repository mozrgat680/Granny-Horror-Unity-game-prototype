using UnityEngine;

/// <summary>Procedural first-person display and swing animation for the two stealth tools.</summary>
public class StealthHeldToolView : MonoBehaviour
{
    private Transform toolRoot;
    private Vector3 restPosition = new Vector3(0.28f, -0.25f, 0.62f);
    private Quaternion restRotation = Quaternion.Euler(8f, -12f, -8f);
    private float actionTimer;
    private Material metal;
    private Material handle;

    private void Awake()
    {
        metal = MakeMaterial(new Color(0.58f, 0.61f, 0.64f));
        handle = MakeMaterial(new Color(0.24f, 0.12f, 0.06f));
    }

    public void Initialize(InventoryManager inventory)
    {
        if (inventory == null) return;
        inventory.EquippedItemChanged -= OnEquippedItemChanged;
        inventory.EquippedItemChanged += OnEquippedItemChanged;
        OnEquippedItemChanged(inventory.EquippedItemName);
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.EquippedItemChanged -= OnEquippedItemChanged;
        if (metal != null) Destroy(metal);
        if (handle != null) Destroy(handle);
    }

    private void Update()
    {
        if (toolRoot == null) return;

        if (actionTimer > 0f)
        {
            actionTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(actionTimer / 0.30f);
            float swing = Mathf.Sin(t * Mathf.PI);
            toolRoot.localPosition = restPosition + new Vector3(0f, -0.10f * swing, 0.18f * swing);
            toolRoot.localRotation = restRotation * Quaternion.Euler(-78f * swing, 0f, 0f);
        }
        else
        {
            toolRoot.localPosition = restPosition;
            toolRoot.localRotation = restRotation;
        }
    }

    public void PlayActionAnimation()
    {
        if (toolRoot != null) actionTimer = 0.30f;
    }

    private void OnEquippedItemChanged(string itemName)
    {
        if (toolRoot != null) Destroy(toolRoot.gameObject);
        toolRoot = null;

        if (itemName != "Hammer" && itemName != "Cutters" &&
            itemName != "Молоток" && itemName != "Кусачки")
            return;

        GameObject root = new GameObject("Held_" + itemName);
        toolRoot = root.transform;
        toolRoot.SetParent(transform, false);
        toolRoot.localPosition = restPosition;
        toolRoot.localRotation = restRotation;

        if (itemName == "Hammer" || itemName == "Молоток")
            BuildHammer(toolRoot);
        else
            BuildCutters(toolRoot);
    }

    private void BuildHammer(Transform parent)
    {
        CreatePart("HammerHandle", PrimitiveType.Cube, parent,
            new Vector3(0f, -0.12f, 0f), new Vector3(0.065f, 0.38f, 0.065f), handle);
        CreatePart("HammerHead", PrimitiveType.Cube, parent,
            new Vector3(0f, 0.10f, 0f), new Vector3(0.28f, 0.10f, 0.10f), metal);
    }

    private void BuildCutters(Transform parent)
    {
        CreatePart("CutterLeftGrip", PrimitiveType.Cylinder, parent,
            new Vector3(-0.055f, -0.15f, 0f), new Vector3(0.045f, 0.16f, 0.045f), handle,
            Quaternion.Euler(0f, 0f, -18f));
        CreatePart("CutterRightGrip", PrimitiveType.Cylinder, parent,
            new Vector3(0.055f, -0.15f, 0f), new Vector3(0.045f, 0.16f, 0.045f), handle,
            Quaternion.Euler(0f, 0f, 18f));
        CreatePart("CutterLeftBlade", PrimitiveType.Cube, parent,
            new Vector3(-0.035f, 0.10f, 0f), new Vector3(0.035f, 0.28f, 0.025f), metal,
            Quaternion.Euler(0f, 0f, -10f));
        CreatePart("CutterRightBlade", PrimitiveType.Cube, parent,
            new Vector3(0.035f, 0.10f, 0f), new Vector3(0.035f, 0.28f, 0.025f), metal,
            Quaternion.Euler(0f, 0f, 10f));
        CreatePart("CutterPivot", PrimitiveType.Sphere, parent,
            new Vector3(0f, -0.005f, 0f), new Vector3(0.07f, 0.07f, 0.045f), metal);
    }

    private static void CreatePart(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material,
        Quaternion? localRotation = null)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.transform.localRotation = localRotation ?? Quaternion.identity;
        part.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        return material;
    }
}