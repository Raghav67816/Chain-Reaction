using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelCard : MonoBehaviour
{
    public string levelName = "Tutorial";
    public string floorID = "Floor 001";
    public string title = "Unpaid Training";
    public string floorDesc = "";
    public string hazard = "";

    public string sceneName = "";

    [Header("UI Components")]
    public Image bgContainer;
    public TextMeshProUGUI levelTitle;
    public TextMeshProUGUI levelDesc;
    public TextMeshProUGUI floorId;
    public TextMeshProUGUI floorName;
    public TextMeshProUGUI hazardLevel;

    public Color activeColor;
    public bool isLocked = true;
    private Color lockedColor = Color.red;
    public float unselectedAlpha = .9f;

    private bool isSelected = false;
    private CanvasGroup canvasGroup;


    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void SetAsActive(bool active)
    {
        if (active)
        {
            canvasGroup.alpha = 1;
        }

        else
        {
            canvasGroup.alpha = unselectedAlpha;
        }
    }

    public void SetAsLocked(bool isLocked)
    {
        bgContainer.color = isLocked ? lockedColor : bgContainer.color;

        if (isLocked)
        {
            bgContainer.color = lockedColor;
            floorId.color = Color.white;
            floorName.color = Color.white;
        }
    }

    public void SetHazardValueColor(string hLevel)
    {
        switch (hLevel.ToLower())
        {
            case "low":
                hazardLevel.color = Color.green;
                break;

            case "medium":
                hazardLevel.color = Color.yellow;
                break;

            case "high":
                hazardLevel.color = Color.red;
                break;

            default:
                break;
        }
    }
}
