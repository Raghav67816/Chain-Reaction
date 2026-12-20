using UnityEngine;

public class LevelSelection : MonoBehaviour
{
    public LevelCard[] levelCards;
    public RectTransform cardTrack;
    public int activeSelection = 0;
    [Range(.1f, 1f)] public float slideSpeed = 1f;

    private LevelSelectionSave levelDataManager;

    void Start()
    {
        levelDataManager = GetComponent<LevelSelectionSave>();

        Debug.Log($"Data: {levelDataManager.LoadLevel()}");

        Canvas.ForceUpdateCanvases();
        cardTrack.anchoredPosition = new Vector2(-levelCards[0].transform.localPosition.x, 0f);
    }

    void Update()
    {
        float targetX = -levelCards[activeSelection].transform.localPosition.x;
        cardTrack.anchoredPosition = Vector2.Lerp(
            cardTrack.anchoredPosition,
            new Vector2(targetX, 0f),
            slideSpeed
        );

        UpdateCardState();
    }

    public void NextLevel()
    {
        if(activeSelection < levelCards.Length - 1) activeSelection++;
    }

    public void PrevLevel()
    {
        if(activeSelection > 0) activeSelection--;
    }

    public void UpdateCardState()
    {
        for(int i=0; i < levelCards.Length; i++)
        {
            if(i == activeSelection)
            {
                levelCards[activeSelection].transform.localScale = Vector3.Lerp(
                    levelCards[activeSelection].transform.localScale,
                    Vector3.one,
                    0.2f
                );
            }

            else
            {
                levelCards[activeSelection].transform.localScale = Vector3.Lerp(
                    levelCards[activeSelection].transform.localScale,
                    Vector3.one * 0.9f,
                    0.2f
                );
            }
        }
    }
}
