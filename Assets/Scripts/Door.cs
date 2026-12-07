using System;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Settings")]
    [Range(1f, 5f)] public float detectionRadius = 2f;

    public LayerMask playerLayer;
    public AudioClip levelCompleteSound;
    public static event Action<bool> OnLevelComplete;

    private bool isPlayerNear = false;
    private bool isDoorOpen = false;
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
            animator.SetBool("isPlayerNear", isPlayerNear);
            OnLevelComplete?.Invoke(true);

            AudioSource.PlayClipAtPoint(levelCompleteSound, Camera.main.transform.position);
            isDoorOpen = true;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
