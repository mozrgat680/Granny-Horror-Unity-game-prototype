using UnityEngine;
using UnityEngine.SceneManagement; 
public class RetryUIManager : MonoBehaviour
{
    public GameObject retryPanel;

    private void OnEnable()
    {
        GameEvents.OnPlayerCaught += ShowRetryPanel;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerCaught -= ShowRetryPanel;
    }

    void ShowRetryPanel()
    {
        if (retryPanel != null)
            retryPanel.SetActive(true);

        // Optional: Pause the game
        Time.timeScale = 0;
    }

    public void OnRetryButton()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}
