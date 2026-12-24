using UnityEngine;

public abstract class PowerItem : ScriptableObject
{
    public Sprite itemSprite;
    public string itemName;
    public abstract void OnItemUsed(GameObject item);
}
