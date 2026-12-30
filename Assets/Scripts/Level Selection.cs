using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    public List<LevelCard> levelCards;
    public RectTransform cardTrack;
    public int activeSelection = 0;
    [Range(.1f, 1f)] public float slideSpeed = 1f;
    public GameObject floorCardUi;
    public Button goButton;
    public GameObject mainCanvas;

    private LevelSelectionSave levelDataManager;

    void Start()
    {
        levelDataManager = GetComponent<LevelSelectionSave>();
        AddLevelCards();

        Canvas.ForceUpdateCanvases();

        if(levelCards.Count > 0)
        {
            cardTrack.anchoredPosition = new Vector2(-levelCards[0].transform.localPosition.x, 0f);
        }

    }

    void AddLevelCards()
    {
        LevelEntry levels = levelDataManager.LoadLevel();
        if (levels.levels.Count == 0)
        {
            Debug.LogError("No levels found.");
            return;
        }

        for (int i = 0; i < levels.levels.Count; i++)
        {
            GameObject card = Instantiate(floorCardUi, cardTrack, false);
            LevelCard lCard = card.GetComponent<LevelCard>();

            LevelData levelData = levels.levels[i];

            lCard.levelTitle.text = levelData.levelTitle;
            lCard.floorName.text = levelData.floorName;
            lCard.floorId.text = levelData.floorId;
            lCard.levelDesc.text = levelData.levelDesc;
            lCard.sceneName = levelData.sceneName;
            lCard.hazardLevel.text = levelData.hazardLevel;
            lCard.isLocked = levelData.isLocked;

            lCard.SetAsLocked(levelData.isLocked);
            lCard.SetHazardValueColor(levelData.hazardLevel);
            
            levelCards.Add(lCard);
        }
    }

    void Update()
    {
        if (levelCards.Count > 0)
        {
            float targetX = -levelCards[activeSelection].transform.localPosition.x;
            cardTrack.anchoredPosition = Vector2.Lerp(
                cardTrack.anchoredPosition,
                new Vector2(targetX, 0f),
                slideSpeed
            );
        }

        UpdateCardState();
    }

    public void NextLevel()
    {
        if (activeSelection < levelCards.Count - 1) activeSelection++;
        OnLevelCardChanged();
    }

    public void PrevLevel()
    {
        if (activeSelection > 0) activeSelection--;
        OnLevelCardChanged();
    }

    public void OnGoClicked()
    {
        if (levelCards[activeSelection].sceneName != "")
        {
            SceneManager.LoadScene(levelCards[activeSelection].sceneName);
        }
    }

    public void OnBackClicked()
    {
        gameObject.SetActive(false);
        mainCanvas.SetActive(true);
    }

    public void UpdateCardState()
    {
        for (int i = 0; i < levelCards.Count; i++)
        {
            if (i == activeSelection)
            {
                levelCards[i].transform.localScale = Vector3.Lerp(
                    levelCards[i].transform.localScale,
                    Vector3.one,
                    0.2f
                );
            }

            else
            {
                levelCards[i].transform.localScale = Vector3.Lerp(
                    levelCards[i].transform.localScale,
                    Vector3.one * 0.9f,
                    0.2f
                );
            }
        }
    }

    void OnLevelCardChanged()
    {
        goButton.interactable = !levelCards[activeSelection].isLocked;
    }
}
