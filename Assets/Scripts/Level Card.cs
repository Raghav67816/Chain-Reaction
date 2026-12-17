using TMPro;
using UnityEngine;

public class LevelCard : MonoBehaviour
{
    public string levelName = "Tutorial";
    public string floorID = "Floor 001";
    public string title = "Unpaid Training";
    public string floorDesc = "";

    [Header("UI Components")]
    public TextMeshProUGUI levelTitle;
    public TextMeshProUGUI levelDesc;
    public TextMeshProUGUI floorId;
    public TextMeshProUGUI floorName;

    private bool isSelected = false;

    void Start()
    {
        levelTitle.text = title;
        levelDesc.text = floorDesc;

        floorId.text = floorID;
        floorName.text = levelName;
    }

    void SetAsActive(bool active)
    {
        if (active)
        {
            
        }
    }
}
