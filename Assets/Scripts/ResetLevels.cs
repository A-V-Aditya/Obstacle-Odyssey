using UnityEngine;

public class ResetLevels : MonoBehaviour
{
    private LevelSelector levelSelectorScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelSelectorScript = GetComponent<LevelSelector>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt("reachedIndex", 1);
        PlayerPrefs.SetInt("unlockedLevel", 1);
        PlayerPrefs.Save();
        levelSelectorScript.Awake();
    }
}
