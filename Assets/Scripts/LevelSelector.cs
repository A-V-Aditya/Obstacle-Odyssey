using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class LevelSelector : MonoBehaviour
{
    private int unlockedLevel;
    private string levelName;
    public Button[] buttons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Awake()
    {
        unlockedLevel = PlayerPrefs.GetInt("unlockedLevel", 1);
        
        for (int i=0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }

        for (int i=0; i < unlockedLevel; i++)
        {
            buttons[i].interactable = true;
        }
    }

    public void OpenLevel(int levelId)
    {
        levelName = "Level" + levelId;
        SceneManager.LoadSceneAsync(levelName);
    }

    public void RestartLevel()
    {
        SceneManager.LoadSceneAsync(levelName);
    }
}
