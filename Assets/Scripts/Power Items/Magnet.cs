using UnityEngine;

[CreateAssetMenu(fileName = "Magnet", menuName = "Power Items")]
public class Magnet : PowerItem
{
    public override void OnItemUsed(GameObject item)
    {
        Debug.LogError("Hello, WOrld");
    }
}
