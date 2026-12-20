using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LevelData
{
    public string levelName;
    public string floorName;
    public string floorId;
    public string levelTitle;
    public string levelDesc;   
    public string fileName = "Level Data.json";
}

public class LevelSelectionSave : MonoBehaviour
{
    private string savePath => Path.Combine(Application.persistentDataPath, "progress.json");

    public void SaveLevel(LevelData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public LevelData LoadLevel()
    {
        if (!File.Exists(savePath))
        {
            return new LevelData();
        }

        string json = File.ReadAllText(savePath);
        LevelData data = JsonUtility.FromJson<LevelData>(json);
        return data;
    }
}

[Serializable]
public class SaveFile
{
    public List<LevelData> levels = new List<LevelData>();
}
