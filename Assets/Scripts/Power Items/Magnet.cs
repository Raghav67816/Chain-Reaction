using UnityEngine;

public class Magnet : PowerItem
{
    public override void OnItemUsed(GameObject item)
    {
        Debug.LogError("using a magnet");
    }
}
