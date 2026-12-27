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

        Debug.Log($"Level Data: {levelsData.levels.Count}");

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
        if(activeLevelIndex + 1 < levelsData.levels.Count)
        {
            int nextIndex = activeLevelIndex + 1;
            string nextScene = levelsData.levels[nextIndex].sceneName;

            if(SceneUtility.GetBuildIndexByScenePath(nextScene) != -1)
            {
                activeLevelIndex = nextIndex;
                Debug.Log($"Loading new scene: {nextScene}");
                SceneManager.LoadScene(nextScene);
            }

            else
            {
                Debug.LogError("Unable to load scene.");
            }
        }

        else
        {
            SceneManager.LoadScene("Under Construction");
        }
    }
}
