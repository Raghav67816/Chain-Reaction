using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public LevelSelectionSave levelDataManager;
    private int activeLevelIndex = 0;
    public LevelEntry levelsData;

    void Start()
    {
        levelsData = levelDataManager.LoadLevel();
        if (levelsData == null)
        {
            Debug.LogError("Failed to find level data manager");
            return;
        }

        Debug.Log($"Level Data: {levelsData.levels.Count}");

        string currentScene = SceneManager.GetActiveScene().name;

        for (int i = 0; i < levelsData.levels.Count; i++)
        {
            string activeScene = levelsData.levels[i].sceneName;
            if (activeScene == currentScene)
            {
                activeLevelIndex = i;
                Debug.Log($"Level Manager:{activeLevelIndex}");
            }
        }
    }

    public void OnLoadNextLevel()
    {
        if(levelsData == null || activeLevelIndex == -1)
        {
            Debug.Log("Invalid index");
            return;
        }

        UnlockNextLevel();


        if (activeLevelIndex + 1 < levelsData.levels.Count)
        {
            int nextIndex = activeLevelIndex + 1;
            string nextScene = levelsData.levels[nextIndex].sceneName;

            if (SceneUtility.GetBuildIndexByScenePath(nextScene) != -1 && !levelsData.levels[nextIndex].isLocked)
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

    public int GetLevelIndexByName(LevelEntry entries, string name)
    {
        int idx = -1;
        for (int i = 0; i < entries.levels.Count; i++)
        {
            if (string.Equals(entries.levels[i].sceneName, name))
            {
                idx = i;
            }
        }

        return idx;
    }

    public void UnlockNextLevel()
    {
        if(levelsData == null || activeLevelIndex < 0)
        {
            Debug.Log("Cannot unlock next level, invalid index");
            return;
        }

        int nextIdx = activeLevelIndex + 1;
        Debug.Log($"UnlockNextLevel, nextIdx: {nextIdx}");
        if(nextIdx < levelsData.levels.Count)
        {

            Debug.Log("Trying to unlock level");
            levelsData.levels[nextIdx].isLocked = false;

            Debug.Log($"Setting unlocked: {levelsData.levels[nextIdx].isLocked}");
            levelDataManager.SaveLevel(levelsData);
        }
    }
}
