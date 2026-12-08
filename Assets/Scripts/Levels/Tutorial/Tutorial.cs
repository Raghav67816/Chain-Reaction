using System;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public LayerMask playerLayer;
    public GameObject inventoryHotbar;
    public AudioSource bgAudioSource;

    public Drone[] drones;
    public Projectile[] projectiles;

    public static event Action<bool> OnStatusReply;

    void Start()
    {
        inventoryHotbar.SetActive(false);
    }

    void OnPlayerInHRC(int a)
    {
        inventoryHotbar.SetActive(true);
    }

    void OnLevelStatusRequested(bool dummy)
    {
        drones = FindObjectsByType<Drone>();
        projectiles = FindObjectsByType<Projectile>();

        Debug.Log($"Lengths: {drones.Length} and {projectiles.Length}");

        if(drones.Length > 0 || projectiles.Length > 0)
        {
            OnStatusReply.Invoke(false);
        }
        else
        {
            OnStatusReply.Invoke(true);
        }
    }

    void OnGameOver(bool dummy)
    {
        bgAudioSource.Stop();
    }

    void OnEnable()
    {
        HRCCollider.OnPlayerInHRC += OnPlayerInHRC;
        GameOver.OnGameOver += OnGameOver;
        Door.RequestLevelStatus += OnLevelStatusRequested;
    }

    void OnDisable()
    {
        HRCCollider.OnPlayerInHRC -= OnPlayerInHRC;
        GameOver.OnGameOver -= OnGameOver;
        Door.RequestLevelStatus -= OnLevelStatusRequested;
    }
}
