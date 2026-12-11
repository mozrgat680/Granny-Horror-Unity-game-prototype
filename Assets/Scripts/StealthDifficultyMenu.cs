using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StealthDifficultyMenu : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu") return;
        if (FindObjectOfType<StealthDifficultyMenu>() != null) return;
        new GameObject("StealthDifficultyMenu").AddComponent<StealthDifficultyMenu>();
    }

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        GameObject panel = new GameObject("DifficultySelector",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(0f, 0.5f);
        panelRect.pivot = new Vector2(0f, 0.5f);
        panelRect.anchoredPosition = new Vector2(24f, -80f);
        panelRect.sizeDelta = new Vector2(390f, 126f);

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.04f, 0.04f, 0.04f, 0.72f);

        GameObject headingObject = new GameObject("DifficultyHeading",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        headingObject.transform.SetParent(panel.transform, false);
        RectTransform headingRect = headingObject.GetComponent<RectTransform>();
        headingRect.anchorMin = new Vector2(0f, 1f);
        headingRect.anchorMax = new Vector2(1f, 1f);
        headingRect.pivot = new Vector2(0.5f, 1f);
        headingRect.anchoredPosition = new Vector2(0f, -3f);
        headingRect.sizeDelta = new Vector2(-12f, 34f);

        Text heading = headingObject.GetComponent<Text>();
        heading.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        heading.fontSize = 17;
        heading.fontStyle = FontStyle.Bold;
        heading.alignment = TextAnchor.MiddleCenter;
        heading.color = Color.white;
        heading.text = "СЛОЖНОСТЬ";

        string[] labels = { "ЛЕГКО", "НОРМА", "СЛОЖНО", "ЭКСТРИМ" };
        for (int i = 0; i < labels.Length; i++)
        {
            StealthGameDifficulty difficulty = (StealthGameDifficulty)i;
            CreateDifficultyButton(panel.transform, labels[i], difficulty, i);
        }
    }

    private void CreateDifficultyButton(Transform parent, string label,
        StealthGameDifficulty difficulty, int index)
    {
        GameObject buttonObject = new GameObject("Difficulty_" + difficulty,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(0f, 0f);
        rect.pivot = new Vector2(0f, 0f);
        rect.anchoredPosition = new Vector2(8f + index * 95f, 12f);
        rect.sizeDelta = new Vector2(88f, 62f);

        Image image = buttonObject.GetComponent<Image>();
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() =>
        {
            StealthDifficultySettings.Set(difficulty);
            UpdateButtonColors(parent);
        });

        GameObject textObject = new GameObject("Label",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(2f, 2f);
        textRect.offsetMax = new Vector2(-2f, -2f);

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 13;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = label;
        text.raycastTarget = false;

        UpdateButtonColors(parent);
    }

    private static void UpdateButtonColors(Transform parent)
    {
        foreach (Button button in parent.GetComponentsInChildren<Button>())
        {
            bool selected = button.name == "Difficulty_" + StealthDifficultySettings.Current;
            Image image = button.GetComponent<Image>();
            image.color = selected
                ? new Color(0.38f, 0.25f, 0.16f, 1f)
                : new Color(0.14f, 0.12f, 0.11f, 0.95f);
        }
    }
}