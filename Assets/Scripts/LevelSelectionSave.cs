using System;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

[Serializable]
public class LevelData
{
    public string levelName;
    public string floorName;
    public string floorId;
    public string levelTitle;
    public string levelDesc;
    public string sceneName;
    public bool isLocked;
    public string hazardLevel;
}

public class LevelSelectionSave : MonoBehaviour
{
    public string fileName = "Levels Data";
    private string savePath => Path.Combine(Application.persistentDataPath, fileName + ".json");

    public void SaveLevel(LevelEntry data)
    {
        Debug.Log($"SAVE LEVEL: {data.levels[1].sceneName} and {data.levels[1].isLocked}");
        string json = JsonUtility.ToJson(data, true);
        Debug.Log(json);
        File.WriteAllText(savePath, json);
    }

    public LevelEntry LoadLevel()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("Save file does not exists yet. Loading default");
            TextAsset defaultData = Resources.Load<TextAsset>(fileName);

            if(defaultData == null)
            {
                Debug.LogError("Unable to load default");
                return null;
            }

            LevelEntry data = JsonUtility.FromJson<LevelEntry>(defaultData.text);
            return data;
        }

        string json = File.ReadAllText(savePath);
        LevelEntry savedData = JsonUtility.FromJson<LevelEntry>(json);
        return savedData;

    }
}

[Serializable]
public class LevelEntry
{
    public List<LevelData> levels = new List<LevelData>();
}
