using UnityEngine;
using UnityEngine.UI;

public class StealthDisarmAction : MonoBehaviour
{
    [Header("Runtime references")]
    [SerializeField] private Transform player;
    [SerializeField] private GrandmaAI grandma;
    [SerializeField] private Button actionButton;
    [SerializeField] private Text actionLabel;
    [SerializeField] private StealthHeldToolView heldToolView;

    [Header("Position rules")]
    [SerializeField, Min(0.1f)] private float actionRange = 1.6f;
    [SerializeField, Min(0f)] private float minimumSafeDistance = 0.9f;
    [SerializeField, Range(-1f, 0f)] private float behindDotThreshold = -0.5f;

    [Header("Stun time by difficulty (seconds)")]
    [Tooltip("Set these values to the original game's crossbow/shotgun stun durations for each difficulty.")]
    [SerializeField, Min(0f)] private float easyDuration = 180f;
    [SerializeField, Min(0f)] private float normalDuration = 120f;
    [SerializeField, Min(0f)] private float hardDuration = 90f;
    [SerializeField, Min(0f)] private float extremeDuration = 60f;

    public enum Difficulty { Easy, Normal, Hard, Extreme }
    [SerializeField] private Difficulty difficulty = Difficulty.Normal;

    private bool canAct;
    private string selectedTool;

    private void Awake()
    {
        if (player == null) player = transform;
        if (actionButton != null)
            actionButton.onClick.AddListener(PerformAction);
    }

    public void Configure(Transform playerRef, GrandmaAI grandmaRef, Button buttonRef,
                          Text labelRef, StealthHeldToolView heldViewRef)
    {
        if (actionButton != null)
            actionButton.onClick.RemoveListener(PerformAction);

        player = playerRef;
        grandma = grandmaRef;
        actionButton = buttonRef;
        actionLabel = labelRef;
        heldToolView = heldViewRef;

        if (actionButton != null)
        {
            actionButton.onClick.AddListener(PerformAction);
            actionButton.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (actionButton != null)
            actionButton.onClick.RemoveListener(PerformAction);
    }

    private void Update() => RefreshButton();

    private void RefreshButton()
    {
        canAct = false;
        selectedTool = null;

        if (player != null && grandma != null && !grandma.IsIncapacitated &&
            InventoryManager.Instance != null && !grandma.HasDetectedPlayer(player))
        {
            float distance = Vector3.Distance(player.position, grandma.transform.position);
            Vector3 fromGrandmaToPlayer = (player.position - grandma.transform.position).normalized;
            bool behind = Vector3.Dot(grandma.transform.forward, fromGrandmaToPlayer)
                          <= behindDotThreshold;
            bool validDistance = distance >= minimumSafeDistance && distance <= actionRange;

            string equipped = InventoryManager.Instance.EquippedItemName;
            if (behind && validDistance && IsHammer(equipped)) selectedTool = "Hammer";
            else if (behind && validDistance && IsCutters(equipped)) selectedTool = "Cutters";

            canAct = !string.IsNullOrEmpty(selectedTool);
        }

        if (actionButton != null)
        {
            actionButton.gameObject.SetActive(canAct);
            actionButton.interactable = canAct;
        }

        if (actionLabel != null)
        {
            actionLabel.text = selectedTool == "Cutters"
                ? "КУСАЧКИ — ДЕЙСТВИЕ"
                : "МОЛОТОК — ДЕЙСТВИЕ";
        }
    }

    private static bool IsHammer(string item)
    {
        return item == "Hammer" || item == "Молоток";
    }

    private static bool IsCutters(string item)
    {
        return item == "Cutters" || item == "Кусачки";
    }

    public void PerformAction()
    {
        // Re-check all conditions at the instant of touch, not just when UI was drawn.
        RefreshButton();
        if (!canAct || grandma == null || string.IsNullOrEmpty(selectedTool)) return;

        bool hammer = selectedTool == "Hammer";
        if (heldToolView != null)
            heldToolView.PlayActionAnimation();

        grandma.Incapacitate(GetDuration());
        canAct = false;

        if (actionButton != null)
            actionButton.gameObject.SetActive(false);
    }

    private float GetDuration()
    {
        switch (difficulty)
        {
            case Difficulty.Easy: return easyDuration;
            case Difficulty.Hard: return hardDuration;
            case Difficulty.Extreme: return extremeDuration;
            default: return normalDuration;
        }
    }

    public void SetDifficulty(Difficulty value) => difficulty = value;
}