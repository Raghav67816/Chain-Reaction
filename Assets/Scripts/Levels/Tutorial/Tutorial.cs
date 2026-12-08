using System;
using System.Linq;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public LayerMask playerLayer;
    public GameObject inventoryHotbar;
    public AudioSource bgAudioSource;

    public GameObject projectilesParent;
    public GameObject dronesParent;

    public static event Action<bool> OnStatusReply;

    void Start()
    {
        inventoryHotbar.SetActive(false);
    }

    void OnPlayerInHRC(int a)
    {
        inventoryHotbar.SetActive(true);
    }

    void OnRequestLevelScene(bool dummy)
    {
        GameObject[] projectiles = {};
        GameObject[] drones = {};

        foreach(Transform child in projectilesParent.transform)
        {
            GameObject childObject = child.gameObject;
            projectiles.Append(childObject);
        }

        foreach(Transform child in dronesParent.transform)
        {
            GameObject childObject = child.gameObject;
            drones.Append(childObject);
        }

        Debug.Log($"Length of drones: {drones.Length}");
        Debug.Log($"Length of projectiles: {projectiles.Length}");

        if(projectiles.Length == 0 && drones.Length == 0)
        {
            OnStatusReply.Invoke(true);
        }

        else
        {
            OnStatusReply.Invoke(false);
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
        Door.RequestLevelStatus += OnRequestLevelScene;
    }

    void OnDisable()
    {
        HRCCollider.OnPlayerInHRC -= OnPlayerInHRC;
        GameOver.OnGameOver -= OnGameOver;
        Door.RequestLevelStatus -= OnRequestLevelScene;
    }
}
