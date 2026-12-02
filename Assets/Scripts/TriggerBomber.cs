using UnityEngine;

public class TriggerBomber : MonoBehaviour
{
    public GameObject targetObject;
    private LayerMask playerLayer;

    void Start()
    {
        playerLayer = LayerMask.NameToLayer("Player");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == playerLayer)
        {
            targetObject.SetActive(true);
        }
    }
}
