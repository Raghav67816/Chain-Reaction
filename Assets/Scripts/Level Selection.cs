using UnityEngine;

public class LevelSelection : MonoBehaviour
{
    public LevelCard[] levelCards;
    private int activeSelection = 0;

    
    public void OnLeftPressed()
    {
        if(activeSelection > 0)
        {
            activeSelection--;
            // levelCards[activeSelection]
        }
    }
    public void OnRightPressed(){}
}
