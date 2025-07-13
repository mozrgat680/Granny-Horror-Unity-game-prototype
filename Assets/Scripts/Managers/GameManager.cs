using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private float timer = 0f;
    private bool isRunning = false;

    [Header("Win UI")]
    public GameObject winPanel;
    public Text escapeTimeText;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerEscaped += ShowWinPanel;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerEscaped -= ShowWinPanel;
    }

    private void Start()
    {
        isRunning = true;
    }

    private void Update()
    {
        if (isRunning)
        {
            timer += Time.deltaTime;
        }
    }

    void ShowWinPanel()
    {
        isRunning = false;

        int totalSeconds = Mathf.FloorToInt(timer);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            escapeTimeText.text = $"Congrats! You Escaped in {minutes}m {seconds}s .  Lets TRY Again!";
        }

        Time.timeScale = 0;
    }
}

