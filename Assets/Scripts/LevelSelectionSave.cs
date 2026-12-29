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
        // Debug.Log($"SAVE LEVEL: {data.sceneName} and {data.isLocked}");
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public LevelEntry LoadLevel()
    {
        TextAsset jsonText = Resources.Load<TextAsset>(fileName);
        if(!jsonText) Debug.LogError("No such file");
        LevelEntry data = JsonUtility.FromJson<LevelEntry>(jsonText.text);
        return data;
    }
}

[Serializable]
public class LevelEntry
{
    public List<LevelData> levels = new List<LevelData>();
}
