using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    private Color inactiveColor;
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
            // Image background = canvasGroup.GetComponent<Image>();
            // background.color = activeColor;
        }

        else
        {
            canvasGroup.alpha = unselectedAlpha;
            // Image background = canvasGroup.GetComponent<Image>();
            // background.color = inactiveColor;
        }
    }
}
