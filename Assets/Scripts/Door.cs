using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    [Header("Settings")]
    [Range(1f, 5f)] public float detectionRadius = 2f;

    public LayerMask playerLayer;
    public AudioClip levelCompleteSound;

    public GameObject finishMenu;

    // events
    public static event Action<bool> OnLevelCompleted;
    public static event Action<bool> RequestLevelStatus; // only to be subsribed by level manager

    private bool isPlayerNear = false;
    private bool isDoorOpen = false;
    private bool canOpenDoor = false;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        isPlayerNear = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);
        if (isPlayerNear && !isDoorOpen)
        {
            RequestLevelStatus.Invoke(true);

            if (canOpenDoor)
            {
                animator.SetBool("isPlayerNear", isPlayerNear);

                AudioSource.PlayClipAtPoint(levelCompleteSound, Camera.main.transform.position);
                isDoorOpen = true;
            }
        }
    }

    public void OnDoorOpenCompletely()
    {
        OnLevelCompleted.Invoke(false);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        finishMenu.SetActive(true);
    }

    void OnRequestReply(bool canOpen)
    {
        canOpenDoor = canOpen;
    }

    void OnEnable()
    {
        Tutorial.OnStatusReply += OnRequestReply;
    }

    void OnDisable()
    {
        Tutorial.OnStatusReply -= OnRequestReply;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
