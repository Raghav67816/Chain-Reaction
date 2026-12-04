using UnityEngine;

public class DroneBullet : MonoBehaviour
{
    private LayerMask groundLayer;

    void Start()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == groundLayer)
        {
            Destroy(gameObject);
        }
    }
}
