using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MainMenuUI : MonoBehaviour
{
    public Button continueButton;
    private void Start()
    {
        if (PlayerPrefs.HasKey("PlayerData"))
        {
            continueButton.interactable = true;
        } else
        {
            continueButton.interactable = false;
        }
    }
    public void PlayButton()
    {
        SceneManager.LoadScene("Game");
    }
}
