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
    private PlayerHiding playerHiding;

    [Header("Position rules")]
    [SerializeField, Min(0.1f)] private float actionRange = 2.3f;
    [SerializeField, Min(0f)] private float minimumSafeDistance = 1.65f;
    [SerializeField, Range(-1f, 0f)] private float behindDotThreshold = -0.5f;

    [Header("Original Granny stun reference")]
    [Tooltip("Crossbow: Easy 120, Normal 60, Hard 30, Extreme 15 sec. Shotgun: 150, 90, 60, 30 sec.")]
    [SerializeField] private DurationReference durationReference = DurationReference.Crossbow;

    [Header("Crossbow-style duration (seconds)")]
    [SerializeField, Min(0f)] private float crossbowEasy = 120f;
    [SerializeField, Min(0f)] private float crossbowNormal = 60f;
    [SerializeField, Min(0f)] private float crossbowHard = 30f;
    [SerializeField, Min(0f)] private float crossbowExtreme = 15f;

    [Header("Shotgun-style duration (seconds)")]
    [SerializeField, Min(0f)] private float shotgunEasy = 150f;
    [SerializeField, Min(0f)] private float shotgunNormal = 90f;
    [SerializeField, Min(0f)] private float shotgunHard = 60f;
    [SerializeField, Min(0f)] private float shotgunExtreme = 30f;

    public enum DurationReference { Crossbow, Shotgun }
    [SerializeField] private StealthGameDifficulty difficulty = StealthGameDifficulty.Normal;

    private bool canAct;
    private string selectedTool;

    private void Awake()
    {
        if (player == null) player = transform;
        playerHiding = player != null ? player.GetComponent<PlayerHiding>() : null;
        if (actionButton != null) actionButton.onClick.AddListener(PerformAction);
    }

    public void Configure(Transform playerRef, GrandmaAI grandmaRef, Button buttonRef,
                          Text labelRef, StealthHeldToolView heldViewRef)
    {
        if (actionButton != null) actionButton.onClick.RemoveListener(PerformAction);
        player = playerRef;
        grandma = grandmaRef;
        playerHiding = player != null ? player.GetComponent<PlayerHiding>() : null;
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
        if (actionButton != null) actionButton.onClick.RemoveListener(PerformAction);
    }

    private void Update() => RefreshButton();

    private void RefreshButton()
    {
        canAct = false;
        selectedTool = null;

        bool isHidden = playerHiding != null && playerHiding.IsHiding();

        if (!isHidden && player != null && grandma != null && !grandma.IsIncapacitated &&
            InventoryManager.Instance != null && !grandma.HasDetectedPlayer(player))
        {
            float distance = Vector3.Distance(player.position, grandma.transform.position);
            Vector3 fromGrandmaToPlayer = (player.position - grandma.transform.position).normalized;
            bool behind = Vector3.Dot(grandma.transform.forward, fromGrandmaToPlayer)
                          <= behindDotThreshold;
            bool validDistance = distance >= Mathf.Max(minimumSafeDistance, grandma.killDistance + 0.12f) &&
                                 distance <= actionRange;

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
            actionLabel.text = selectedTool == "Cutters" ? "КУСАЧКИ — ДЕЙСТВИЕ" : "МОЛОТОК — ДЕЙСТВИЕ";
    }

    private static bool IsHammer(string item) =>
        item == "Hammer" || item == "Молоток";

    private static bool IsCutters(string item) =>
        item == "Cutters" || item == "Кусачки";

    public void PerformAction()
    {
        RefreshButton();
        if (!canAct || grandma == null || string.IsNullOrEmpty(selectedTool)) return;

        if (heldToolView != null)
            heldToolView.PlayActionAnimation(selectedTool);

        grandma.Incapacitate(GetDuration(), selectedTool == "Hammer");
        canAct = false;
        if (actionButton != null) actionButton.gameObject.SetActive(false);
    }

    private float GetDuration()
    {
        bool crossbow = durationReference == DurationReference.Crossbow;
        switch (difficulty)
        {
            case StealthGameDifficulty.Easy:
                return crossbow ? crossbowEasy : shotgunEasy;
            case StealthGameDifficulty.Hard:
                return crossbow ? crossbowHard : shotgunHard;
            case StealthGameDifficulty.Extreme:
                return crossbow ? crossbowExtreme : shotgunExtreme;
            default:
                return crossbow ? crossbowNormal : shotgunNormal;
        }
    }

    public void SetDifficulty(StealthGameDifficulty value) => difficulty = value;
}