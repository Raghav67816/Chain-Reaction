using System;
using UnityEngine;

public class DroneBullet : MonoBehaviour
{
    public static event Action<float, Vector2?> OnDroneBulletHitPlayer;

    private int groundLayer;
    private int playerLayer;
    private float maxDamage = 10f;

    void Start()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
        playerLayer = LayerMask.NameToLayer("Player");
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == groundLayer)
        {
            Destroy(gameObject, .1f);
        }
        

        if(collision.gameObject.layer == playerLayer)
        {
            OnDroneBulletHitPlayer.Invoke(10f, gameObject.transform.position);
            Destroy(gameObject, 0.1f);
        }
    }
}
