using UnityEngine;

public class TriggerBomber : MonoBehaviour
{
    public GameObject targetObject;

    void OnTriggerEnter2D()
    {
        targetObject.SetActive(true);
    }
}
