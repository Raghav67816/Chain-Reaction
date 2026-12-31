using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class Drone : MonoBehaviour
{
    [Header("General References")]
    public Transform droneTransform;
    public Animator droneAnimator;
    public Rigidbody2D droneBody;
    public PartsDrop dropBag;
    public CircleCollider2D collider;
    public PolygonCollider2D scanArea;
    public LayerMask groundLayer;

    [Header("Attack")]
    public GameObject shootPoint;
    public GameObject bulletPrefab;
    public LayerMask playerLayer;
    [Range(0f, 5f)] public float attackInterval = .5f;

    [Header("Patrol")]
    public Vector3 areaDimension;
    public Vector3 centerOffset;

    [Header("Lighting")]
    public Light2D scanLight;
    [Range(0f, 360f)] public float angle;
    private float intensity;


    [Header("Movement")]
    public float normalSpeed = 5f;
    public float alertSpeed = 10f;
    public float scanRadius = 5f;

    [Header("Health")]
    public float health = 5f;
    public float maxHealth = 100f;
    public Image healthBar;

    public GameObject blastEffect;

    [Header("Sounds")]
    public AudioClip droneSpark;
    public AudioClip droneShoot;
    public AudioClip[] waterSplashSounds;

    [Header("UI")]
    public GameObject droneCanvas;
    public GameObject alertIcon;

    // angles
    private float currentAngle;
    private float targetAngle;
    private GameObject effect;

    // state
    private bool canMove = false;
    private bool isPatrolling = true; // default state
    private bool isPlayerFound = false;
    private bool isShooting = false;

    // internal references
    private GameObject player;
    private float shootInterval;
    private float bulletSpeed;
    private bool isAlerActive = false;

    private Vector2 patrolOrigin;


    void Start()
    {
        currentAngle = scanLight.transform.eulerAngles.z;
        targetAngle = currentAngle;

        StartCoroutine(GenerateRandomLookUpAngles());

        intensity = scanLight.intensity;

        // dropBag = FindObjectsByType<PartsDrop>()[0];
        if(FindObjectsByType<PartsDrop>().Length > 0)
        {
            dropBag = FindObjectsByType<PartsDrop>()[0];
        }

        shootInterval = Random.Range(0.5f, 2f);

        patrolOrigin = transform.position;
    }

    void Update()
    {

        if(Physics2D.OverlapCircle(transform.position, scanRadius, playerLayer))
        {
            droneCanvas.SetActive(true);
        }

        else
        {
            droneCanvas.SetActive(false);
        }


        if (!isPlayerFound)
        {
            currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, 10f * 50f * Time.deltaTime);
            scanLight.transform.eulerAngles = new Vector3(0f, 0f, currentAngle);

            angle = currentAngle;
            scanLight.intensity = 20f;

            scanArea.transform.eulerAngles = new Vector3(0f, 0f, currentAngle);
        }

        else
        {

            if (!isAlerActive)
            {
                alertIcon.SetActive(true);
                isAlerActive = true;

                StartCoroutine(HideAlertIcon());
            }

            Vector2 dir = (Vector2)droneBody.transform.position - (Vector2)player.transform.position;
            float newAngle = Mathf.Atan2(dir.y, dir.x);

            currentAngle = Mathf.MoveTowardsAngle(currentAngle, newAngle, 10f * 50f * Time.deltaTime);
            scanLight.transform.eulerAngles = new Vector3(0f, 0f, currentAngle);

            scanLight.intensity = 30f;

            if (!isShooting)
            {
                StartCoroutine(ShootPlayer());
            }
        }
    }

    IEnumerator HideAlertIcon()
    {
        yield return new WaitForSeconds(2f);
        alertIcon.SetActive(false);
        isAlerActive = false;
    }

    IEnumerator ShootPlayer()
    {
        while(player != null && isPlayerFound)
        {
            isShooting = true;
            yield return new WaitForSeconds(shootInterval);
            GameObject bullet = Instantiate(bulletPrefab, shootPoint.transform.position, Quaternion.identity);

            bullet.AddComponent<DroneBullet>();

            Vector2 playerDir = (Vector2)droneBody.transform.position - (Vector2)player.transform.position;

            Rigidbody2D bulletBody = bullet.GetComponent<Rigidbody2D>();
            bulletSpeed = Random.Range(0f, 5f);

            AudioSource.PlayClipAtPoint(droneShoot, droneBody.transform.position);

            bulletBody.linearVelocity = playerDir * -bulletSpeed;
        }

        isShooting = false;
        StopCoroutine(ShootPlayer());
    }

    void FixedUpdate()
    {
        healthBar.fillAmount = Mathf.Lerp(
            healthBar.fillAmount,
            health / maxHealth,
            2f * Time.deltaTime
        );

        scanLight.intensity = Mathf.Lerp(
            scanLight.intensity,
            intensity,
            2f * Time.deltaTime
        );

        if (isPlayerFound && player != null)
        {
            canMove = false;

            Vector2 targetPos = new Vector2(
                player.transform.position.x,
                Mathf.Clamp(droneBody.transform.position.y, -0.5f, 3f)
            );

            Vector2 direction = (targetPos - droneBody.position).normalized;
            droneBody.linearVelocity = Vector2.MoveTowards(
                droneBody.linearVelocity,
                direction * 8f,
                12f * Time.fixedDeltaTime
            );
        }

        if (isPatrolling)
        {
            Vector2 direction = (GetNewPatrolPos() - droneBody.position).normalized;
            droneBody.linearVelocity = Vector2.MoveTowards(
                droneBody.linearVelocity,
                direction * 12f,
                12f * Time.fixedDeltaTime
            );
        }
    }

    Vector2 GetNewPatrolPos()
    {
        Vector2 vector = (areaDimension - centerOffset) * .5f;
        Vector2 center = patrolOrigin + (Vector2)centerOffset;

        float x = Random.Range(center.x - vector.x, center.x + vector.x);
        float y = Random.Range(center.y - vector.y, center.y + vector.y);

        return new Vector2(x, y);
    }

    IEnumerator GenerateRandomLookUpAngles()
    {
        while (true)
        {
            targetAngle = Random.Range(-360f, 360f);
            yield return new WaitForSeconds(2f);
        }
    }

    void TakeDamage(GameObject obj, GameObject hitObject, float damage)
    {

        if(obj == gameObject)
        {
            health -= damage;
        }

        if (health <= 0f)
        {
            StartCoroutine(DrainScanLight());
            droneAnimator.SetBool("isDead", true);

            collider.enabled = false;

            if(dropBag != null)
            {
                dropBag.DropItem(gameObject);
            }
        }

        if (obj.layer == LayerMask.NameToLayer("Balloon"))
        {
            int r = Random.Range(0, waterSplashSounds.Length);
            AudioSource.PlayClipAtPoint(waterSplashSounds[r], Camera.main.transform.position);
            AudioSource.PlayClipAtPoint(waterSplashSounds[0], Camera.main.transform.position);
        }

        Destroy(hitObject, 1f);
    }


    IEnumerator DrainScanLight()
    {
        bool isAudioPlaying = false;
        float randomSub = Random.Range(0f, 10f);
        while (scanLight.intensity > 0f)
        {
            intensity -= randomSub;

            if (!isAudioPlaying)
            {
                AudioSource.PlayClipAtPoint(droneSpark, Camera.main.transform.position);
                isAudioPlaying = true;
            }

            yield return new WaitForSeconds(randomSub / 100f);

            if (scanLight.intensity <= 0f)
            {
                scanLight.intensity = 0;
            }
        }
    }

    void SpawnBlastEffect()
    {
        effect = Instantiate(blastEffect, transform.position, Quaternion.identity);
        SpriteRenderer blastRenderer = blastEffect.GetComponent<SpriteRenderer>();
        if (blastRenderer != null)
        {
            blastRenderer.sortingOrder = 1;
        }
    }

    void OnPlayerInScanArea(GameObject playerObj, bool isPlayerInScanArea)
    {
        player = playerObj;
        isPlayerFound = isPlayerInScanArea;
    }

    void DestroyBlastEffect()
    {
        Destroy(effect);
        Destroy(gameObject);
    }

        void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(transform.position + centerOffset, areaDimension);
        Gizmos.DrawWireSphere(scanLight.transform.position, scanRadius);
        Gizmos.DrawWireSphere(transform.position, 1f);
    }


    public void MoveDrone()
    {
        canMove = true;
    }

    public void StopDrone()
    {
        canMove = false;
    }

    void OnEnable()
    {
        DroneScanArea.OnPlayerInScanArea += OnPlayerInScanArea;
        Projectile.OnProjectileHit += TakeDamage;
    }

    void OnDisable()
    {
        DroneScanArea.OnPlayerInScanArea -= OnPlayerInScanArea;
        Projectile.OnProjectileHit -= TakeDamage;
    }
}
