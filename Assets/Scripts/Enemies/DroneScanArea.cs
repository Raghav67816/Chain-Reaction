using System;
using UnityEngine;

public class DroneScanArea : MonoBehaviour
{
    public static event Action<GameObject, bool> OnPlayerInScanArea;

    private LayerMask playerLayer;

    void Start()
    {
        playerLayer = LayerMask.NameToLayer("Player");
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == playerLayer)
        {
            OnPlayerInScanArea.Invoke(collision.gameObject, true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == playerLayer)
        {
            OnPlayerInScanArea.Invoke(gameObject, false);
        }
    }
}
