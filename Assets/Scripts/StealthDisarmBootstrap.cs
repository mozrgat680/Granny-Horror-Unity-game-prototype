using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StealthDisarmBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneLoader()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Game") return;
        if (FindObjectOfType<StealthDisarmBootstrap>() != null) return;

        GameObject installer = new GameObject("StealthDisarmBootstrap");
        installer.AddComponent<StealthDisarmBootstrap>();
    }

    private IEnumerator Start()
    {
        yield return null;
        Install();
    }

    private void Install()
    {
        GameObject playerObject = GameObject.Find("Player");
        GameObject grandmaObject = GameObject.Find("Grandma");
        InventoryManager inventory = InventoryManager.Instance;
        Canvas canvas = FindObjectOfType<Canvas>();

        if (playerObject == null || grandmaObject == null || inventory == null || canvas == null)
        {
            Debug.LogError("[Stealth] Setup failed: Player, Grandma, InventoryManager or Canvas missing.");
            return;
        }

        GrandmaAI grandma = grandmaObject.GetComponent<GrandmaAI>();
        if (grandma == null)
        {
            Debug.LogError("[Stealth] GrandmaAI component missing.");
            return;
        }

        Transform player = playerObject.transform;
        Camera playerCamera = playerObject.GetComponentInChildren<Camera>();
        Transform viewParent = playerCamera != null ? playerCamera.transform : player;

        StealthHeldToolView heldView = viewParent.GetComponent<StealthHeldToolView>();
        if (heldView == null) heldView = viewParent.gameObject.AddComponent<StealthHeldToolView>();
        heldView.Initialize(inventory);

        StealthDisarmAction action = playerObject.GetComponent<StealthDisarmAction>();
        if (action == null) action = playerObject.AddComponent<StealthDisarmAction>();

        Text actionLabel;
        Button actionButton = CreateButton(canvas.transform, "StealthActionButton",
            "ДЕЙСТВИЕ", new Vector2(1f, 0.5f), new Vector2(-110f, 115f),
            new Vector2(184f, 70f), out actionLabel);
        action.Configure(player, grandma, actionButton, actionLabel, heldView);
        action.SetDifficulty(StealthDifficultySettings.Current);

        Text switchLabel;
        Button switchButton = CreateButton(canvas.transform, "StealthToolSwitchButton",
            "СМЕНИТЬ ПРЕДМЕТ", new Vector2(1f, 0.5f), new Vector2(-110f, 196f),
            new Vector2(184f, 54f), out switchLabel);
        switchButton.onClick.AddListener(() =>
        {
            string equipped = inventory.CycleStealthTool();
            switchLabel.text = FormatToolName(equipped);
        });
        switchButton.gameObject.SetActive(inventory.GetStealthToolCount() > 1);
        switchLabel.text = FormatToolName(inventory.EquippedItemName);
        inventory.EquippedItemChanged += delegate(string itemName)
        {
            switchButton.gameObject.SetActive(inventory.GetStealthToolCount() > 1);
            switchLabel.text = FormatToolName(itemName);
        };

        EnsurePickup(inventory, player, StealthToolPickup.ToolType.Hammer,
            new Vector3(3.2f, 0f, 2.4f));
        EnsurePickup(inventory, player, StealthToolPickup.ToolType.Cutters,
            new Vector3(-4.5f, 0f, 8.5f));

        Debug.Log("[Stealth] Runtime setup completed.");
    }

    private static void EnsurePickup(InventoryManager inventory, Transform player,
        StealthToolPickup.ToolType type, Vector3 localOffset)
    {
        string itemName = type == StealthToolPickup.ToolType.Hammer ? "Hammer" : "Cutters";
        if (inventory.HasItem(itemName) || GameObject.Find("Pickup_" + itemName) != null)
            return;

        Vector3 desiredPosition = player.TransformPoint(localOffset);
        Vector3 spawnPosition;
        NavMeshHit navHit;

        if (NavMesh.SamplePosition(desiredPosition, out navHit, 12f, NavMesh.AllAreas))
            spawnPosition = navHit.position;
        else if (NavMesh.SamplePosition(player.position, out navHit, 8f, NavMesh.AllAreas))
            spawnPosition = navHit.position + player.forward * 3f +
                player.right * (type == StealthToolPickup.ToolType.Hammer ? 2f : -2f);
        else
            spawnPosition = desiredPosition;

        GameObject pickup = new GameObject("Pickup_" + itemName);
        pickup.transform.position = spawnPosition + Vector3.up * 0.08f;
        BoxCollider collider = pickup.AddComponent<BoxCollider>();
        collider.size = new Vector3(0.65f, 0.75f, 0.65f);

        StealthToolPickup pickupScript = pickup.AddComponent<StealthToolPickup>();
        pickupScript.Initialize(type);

        Material metal = MakeMaterial(new Color(0.55f, 0.58f, 0.62f));
        Material grip = MakeMaterial(new Color(0.22f, 0.11f, 0.055f));

        if (type == StealthToolPickup.ToolType.Hammer)
        {
            CreatePart("Handle", PrimitiveType.Cube, pickup.transform,
                new Vector3(0f, 0.27f, 0f), new Vector3(0.09f, 0.48f, 0.09f), grip);
            CreatePart("Head", PrimitiveType.Cube, pickup.transform,
                new Vector3(0f, 0.55f, 0f), new Vector3(0.39f, 0.17f, 0.16f), metal);
        }
        else
        {
            CreatePart("LeftGrip", PrimitiveType.Cylinder, pickup.transform,
                new Vector3(-0.10f, 0.13f, 0f), new Vector3(0.06f, 0.16f, 0.06f), grip,
                Quaternion.Euler(0f, 0f, -18f));
            CreatePart("RightGrip", PrimitiveType.Cylinder, pickup.transform,
                new Vector3(0.10f, 0.13f, 0f), new Vector3(0.06f, 0.16f, 0.06f), grip,
                Quaternion.Euler(0f, 0f, 18f));
            CreatePart("LeftBlade", PrimitiveType.Cube, pickup.transform,
                new Vector3(-0.04f, 0.40f, 0f), new Vector3(0.045f, 0.45f, 0.035f), metal,
                Quaternion.Euler(0f, 0f, -12f));
            CreatePart("RightBlade", PrimitiveType.Cube, pickup.transform,
                new Vector3(0.04f, 0.40f, 0f), new Vector3(0.045f, 0.45f, 0.035f), metal,
                Quaternion.Euler(0f, 0f, 12f));
            CreatePart("Pivot", PrimitiveType.Sphere, pickup.transform,
                Vector3.up * 0.30f, Vector3.one * 0.11f, metal);
        }
    }

    private static Button CreateButton(Transform parent, string name, string label,
        Vector2 anchor, Vector2 anchoredPosition, Vector2 size, out Text text)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        buttonObject.transform.SetAsLastSibling();

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.16f, 0.12f, 0.10f, 0.92f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.30f, 0.22f, 0.17f, 0.96f);
        colors.highlightedColor = new Color(0.46f, 0.31f, 0.22f, 1f);
        colors.pressedColor = new Color(0.12f, 0.08f, 0.07f, 1f);
        button.colors = colors;

        GameObject textObject = new GameObject(name + "_Text",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(5f, 3f);
        textRect.offsetMax = new Vector2(-5f, -3f);

        text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = name == "StealthToolSwitchButton" ? 16 : 18;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = label;
        text.raycastTarget = false;
        return button;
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

    private static string FormatToolName(string item)
    {
        if (item == "Hammer" || item == "Молоток") return "В руках: молоток";
        if (item == "Cutters" || item == "Кусачки") return "В руках: кусачки";
        return "Выбрать предмет";
    }
}