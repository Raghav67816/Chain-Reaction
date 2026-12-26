using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public LevelSelectionSave levelDataManager;
    private int activeLevelIndex = 0;
    private LevelEntry levelsData;

    void Start()
    {
        levelsData = levelDataManager.LoadLevel();
        if(levelsData == null)
        {
            Debug.LogError("Failed to find level data manager");
            return;
        }

        for(int i=0; i<levelsData.levels.Count; i++)
        {
            string activeScene = levelsData.levels[i].sceneName;
            if(activeScene == SceneManager.GetActiveScene().name)
            {
                activeLevelIndex = i;
                Debug.Log($"Level Manager:{activeLevelIndex}");
            }
        }
    }

    public void OnLoadNextLevel()
    {
        if(activeLevelIndex + 1 <= levelsData.levels.Count)
        {
            activeLevelIndex += 1;
            string nextScene = levelsData.levels[activeLevelIndex].sceneName;

            Debug.Log($"Loading: {nextScene}");
            
            if(SceneManager.GetSceneByName(nextScene).IsValid())
            {
                SceneManager.LoadScene(nextScene);
            }
        }

        else
        {
            Debug.LogError("Level Manager: Cannot find next level");
        }
    }
}
