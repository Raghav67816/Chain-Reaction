using System;
using UnityEngine;

public class NuclearWaste : MonoBehaviour
{
    public static event Action<bool> OnPlayerEnterNuclearWaste;
    private int playerLayer;

    void Start()
    {
        playerLayer = LayerMask.NameToLayer("Player");
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == playerLayer)
        {
            OnPlayerEnterNuclearWaste.Invoke(true);
        }
    }
}
