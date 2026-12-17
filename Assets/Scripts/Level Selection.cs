using UnityEngine;

public class LevelSelection : MonoBehaviour
{
    public LevelCard[] levelCards;
    public int activeSelection = 0;

    
    public void OnLeftPressed()
    {
        Debug.Log($"On left pressed: {activeSelection}");
        if(activeSelection > 0)
        {
            levelCards[activeSelection].SetAsActive(false);

            activeSelection--;
            levelCards[activeSelection].SetAsActive(true);
        }

        Debug.Log(levelCards[activeSelection].name);
    }

    public void OnRightPressed()
    {
        Debug.Log("Right was pressed");
        if(activeSelection < levelCards.Length || activeSelection == 0)
        {
            levelCards[activeSelection].SetAsActive(false);

            activeSelection++;
            levelCards[activeSelection].SetAsActive(true);
        }

        Debug.Log(levelCards[activeSelection].name);
    }
}
