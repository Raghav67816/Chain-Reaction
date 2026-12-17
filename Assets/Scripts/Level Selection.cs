using UnityEngine;

public class LevelSelection : MonoBehaviour
{
    public LevelCard[] levelCards;
    public int activeSelection = 0;

    
    public void OnLeftPressed()
    {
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
        
        if(activeSelection < levelCards.Length || activeSelection == 0)
        {
            levelCards[activeSelection].SetAsActive(false);

            activeSelection++;
            levelCards[activeSelection].SetAsActive(true);
        }

        Debug.Log(levelCards[activeSelection].name);
    }
}
