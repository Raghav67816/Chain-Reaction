using System;
using Unity.Cinemachine;
using UnityEngine;

public class Bomb : MonoBehaviour
{

    private float damageR;
    private float maxDamage;
    private LayerMask playerLayer;
    private LayerMask groundLayer;

    private GameObject hitEffect;
    private AudioClip hitSound;
    private CinemachineImpulseSource impulseSource;

    public static event Action<Vector2> OnBombDropped;
    public static event Action<GameObject, float> OnPlayerWithinRadius;

    void Start()
    {
        impulseSource = gameObject.GetComponent<CinemachineImpulseSource>();

        playerLayer = LayerMask.NameToLayer("Player");
        groundLayer = LayerMask.NameToLayer("Ground");
    }

    public void InitBomb(
        float damageRadius,
        float maxDamage_,
        GameObject effect,
        AudioClip soundEffect
        )
    {
        damageR = damageRadius;
        maxDamage = maxDamage_;
        hitEffect = effect;
        hitSound = soundEffect;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == groundLayer || collision.gameObject.layer == playerLayer)
        {
            GameObject hit = Instantiate(hitEffect, transform.position, Quaternion.identity);

            AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position);
            impulseSource.GenerateImpulseWithForce(4f);
            OnBombDropped?.Invoke(gameObject.transform.position);

            if(Physics2D.OverlapCircle(transform.position, damageR, playerLayer))
            {
                Debug.LogError($"Bomb hit the player: {transform.position}");
                OnPlayerWithinRadius?.Invoke(gameObject, maxDamage);
            }

            Destroy(transform.gameObject);
            Destroy(hit, .5f);
        }
    }
}
