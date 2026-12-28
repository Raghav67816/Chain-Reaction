using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCard : MonoBehaviour
{
    public string levelName = "Tutorial";
    public string floorID = "Floor 001";
    public string title = "Unpaid Training";
    public string floorDesc = "";

    public string sceneName = "";

    [Header("UI Components")]
    public Image bgContainer;
    public TextMeshProUGUI levelTitle;
    public TextMeshProUGUI levelDesc;
    public TextMeshProUGUI floorId;
    public TextMeshProUGUI floorName;

    public Color activeColor;
    private Color lockedColor;
    public float unselectedAlpha = .9f;

    private bool isSelected = false;
    private CanvasGroup canvasGroup;


    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        lockedColor = new Color(255f, 0f, 0f, 1f);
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
        Debug.Log($"LEVEL CARD: {isLocked}");
        bgContainer.color = isLocked ? lockedColor : bgContainer.color;

        if(bgContainer.color == lockedColor)
        {
            Debug.Log("$LEVEL CARD: WOrks");
        }
    }
}
