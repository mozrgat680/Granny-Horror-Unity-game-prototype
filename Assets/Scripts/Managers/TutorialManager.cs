using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TutorialManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject tutorialPanel;
    public Text titleText;
    public Text descriptionText;
    public Image tutorialImage;
    public Button actionButton;
    public Text buttonText;

    [Header("Steps")]
    public List<TutorialStep> tutorialSteps;

    private int currentIndex = 0;
    private const string TutorialKey = "HasSeenTutorial";

void Start()
{
    if (PlayerPrefs.GetInt(TutorialKey, 0) == 1)
    {
        tutorialPanel.SetActive(false);
        return;
    }

    if (tutorialSteps.Count > 0)
    {
        ShowStep(0);
        Time.timeScale = 0;
    }
    else
    {
        tutorialPanel.SetActive(false);
    }
}


    void ShowStep(int index)
    {
        TutorialStep step = tutorialSteps[index];
        titleText.text = step.title;
        descriptionText.text = step.description;
        tutorialImage.sprite = step.image;

        tutorialPanel.SetActive(true);

        bool isLast = index == tutorialSteps.Count - 1;
        buttonText.text = isLast ? "Close" : "Next";
    }

    public void OnActionButtonClicked()
    {
        if (currentIndex < tutorialSteps.Count - 1)
        {
            currentIndex++;
            ShowStep(currentIndex);
        }
        else
        {
            tutorialPanel.SetActive(false);
            PlayerPrefs.SetInt(TutorialKey, 1);
            PlayerPrefs.Save();

            Time.timeScale = 1;
        }
    }

}
