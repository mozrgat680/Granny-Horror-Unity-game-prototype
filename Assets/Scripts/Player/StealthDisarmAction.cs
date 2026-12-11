using UnityEngine;
using UnityEngine.UI;

/// <summary>Stealth takedown using only the collected Hammer or Cutters items.</summary>
public class StealthDisarmAction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GrandmaAI grandma;
    [SerializeField] private Button actionButton;
    [SerializeField] private Text actionLabel;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Animator grandmaAnimator;

    [Header("Position rules")]
    [SerializeField, Min(0.1f)] private float actionRange = 1.6f;
    [SerializeField, Min(0f)] private float minimumSafeDistance = 0.85f;
    [SerializeField, Range(-1f, 0f)] private float behindDotThreshold = -0.5f;

    [Header("Animation triggers (optional; configure matching Animator parameters)")]
    [SerializeField] private string playerHammerTrigger = "StealthHammer";
    [SerializeField] private string playerCuttersTrigger = "StealthCutters";
    [SerializeField] private string grandmaHammerTrigger = "StunnedByHammer";
    [SerializeField] private string grandmaCuttersTrigger = "StunnedByCutters";

    [Header("Stun time by difficulty (seconds; tune to the matching game's weapon stun values)")]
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

        if (player != null && grandma != null && !grandma.IsIncapacitated &&
            !grandma.IsChasingPlayer && InventoryManager.Instance != null)
        {
            float distance = Vector3.Distance(player.position, grandma.transform.position);
            Vector3 fromGrandmaToPlayer = (player.position - grandma.transform.position).normalized;
            bool behind = Vector3.Dot(grandma.transform.forward, fromGrandmaToPlayer) <= behindDotThreshold;
            bool validDistance = distance >= minimumSafeDistance && distance <= actionRange;

            bool hasHammer = InventoryManager.Instance.IsEquipped("Hammer") ||
                             InventoryManager.Instance.IsEquipped("Молоток");
            bool hasCutters = InventoryManager.Instance.IsEquipped("Cutters") ||
                              InventoryManager.Instance.IsEquipped("Кусачки");

            if (behind && validDistance && hasHammer) selectedTool = "Hammer";
            else if (behind && validDistance && hasCutters) selectedTool = "Cutters";

            canAct = behind && validDistance && (hasHammer || hasCutters);
        }

        if (actionButton != null)
        {
            actionButton.gameObject.SetActive(canAct);
            actionButton.interactable = canAct;
        }
        if (actionLabel != null)
            actionLabel.text = selectedTool == "Cutters" ? "Кусачки" : "Молоток";
    }

    public void PerformAction()
    {
        RefreshButton();
        if (!canAct || grandma == null || string.IsNullOrEmpty(selectedTool)) return;

        bool usingHammer = selectedTool == "Hammer";
        if (playerAnimator != null)
            playerAnimator.SetTrigger(usingHammer ? playerHammerTrigger : playerCuttersTrigger);
        if (grandmaAnimator != null)
            grandmaAnimator.SetTrigger(usingHammer ? grandmaHammerTrigger : grandmaCuttersTrigger);

        grandma.Incapacitate(GetDuration());
        canAct = false;
        if (actionButton != null) actionButton.gameObject.SetActive(false);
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