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

    public Color activeColor;
    public float unselectedAlpha = .9f;

    private bool isSelected = false;
    private CanvasGroup canvasGroup;

    void Start()
    {
        levelTitle.text = title;
        levelDesc.text = floorDesc;

        floorId.text = floorID;
        floorName.text = levelName;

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
}
