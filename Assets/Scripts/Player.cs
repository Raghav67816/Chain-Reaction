using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    // player objects
    private Animator animator;
    private Rigidbody2D playerBody;
    private AudioSource playerAudio;
    private PlayerControls playerControls;
    private CinemachineImpulseSource impulseSource;
    private Vector2 startPosition;

    // Events
    public static event Action<Sprite> OnItemUsed;
    public static event Action<bool> OnPlayerDead;
    public static event Action<bool> OnPausePressed;

    // for development only
    public static event Action<Objective> OnObjectiveComplete;
    public static event Action<InventoryItem, GameObject> OnItemInteraction;

    [Header("Effects")]
    public ParticleSystem eatBurst;
    public ParticleSystem landEffect;
    public ParticleSystem dashEffect;
    public GameObject floatingText;
    public GameObject bloodSplashEffect;

    [Header("Sounds")]
    public List<AudioClip> jumpSounds;
    public List<AudioClip> walkSounds;
    public List<AudioClip> heliSounds;
    public AudioClip throwSound;
    public AudioClip foodSound;
    public AudioClip itemCollectSound;

    [Header("Body")]
    public float playerHealth = 100f;
    public float playerMass = 80f;
    public float maxDamageDistance = 5f;
    public float minDamage = 5f;
    public Transform foot;
    public Transform back;
    public Transform holdPoint;

    [Header("Knockback")]
    public float knockX = 7f;
    public float knockY = 5f;
    public float knockTimer = 0f;
    public bool isKnocking = false;

    private bool isFacingRight = true;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;


    [Header("Movement")]
    public string activeItemTag;
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float dashDuration = 0.3f;
    public float moveInput;
    private bool isOnGround = true;
    private float defaultMoveSpeed = 5f;
    private bool isDashing = false;

    [Header("UI Elements")]
    public Slider healthSlider;
    public Slider gasSlider;
    public Image crosshair;
    public TMP_Text massValue;

    private SpriteRenderer activeItemSprite;
    private Vector3 floatingTextOffset = new Vector3(0, 0.5f, 0f);

    void Awake()
    {
        playerControls = new PlayerControls();

        activeItemSprite = holdPoint.GetComponent<SpriteRenderer>();
        activeItemTag = holdPoint.tag;

        InventoryManager.OnItemEquipped += OnItemEquipped;
        InventoryManager.OnItemExhausted += OnItemExhausted;

        GameOverFunctions.OnRestartPressed += OnReplay;

        NuclearWaste.OnPlayerEnterNuclearWaste += OnPlayerEnterNuclearWaste;
    }

    void Start()
    {
        playerBody = GetComponent<Rigidbody2D>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        playerBody.mass = playerMass;
        startPosition = transform.position;

        animator = GetComponent<Animator>();
        animator.SetBool("isRunning", false);

        playerAudio = GetComponent<AudioSource>();

        InputSystem.EnableDevice(Mouse.current);

        Cursor.lockState = CursorLockMode.Locked;

        massValue.text = $"{playerBody.mass} KG";

        StartCoroutine(IncreaseSlider(healthSlider, playerHealth));
    }

    void FixedUpdate()
    {
        if (!isDashing)
        {
            playerBody.linearVelocity = new Vector2(
                moveInput * moveSpeed,
                playerBody.linearVelocity.y
            );
        }
    }

    void Update()
    {
        isOnGround = Physics2D.OverlapCircle(
            groundCheck.position, 0.2f, groundLayer
        );

        animator.SetBool("isOnGround", isOnGround);

        if (Mathf.Abs(moveInput) > 0f)
        {
            animator.SetBool("isRunning", true);
        }

        else
        {
            animator.SetBool("isRunning", false);
        }

        if (moveInput > 0f && !isFacingRight)
        {
            Flip();
        }

        if (moveInput < 0f && isFacingRight)
        {
            Flip();
        }

        if (knockTimer > 0f)
        {
            knockTimer -= Time.deltaTime;
        }

        if (knockTimer > 0f && !isDashing)
        {
            playerBody.linearVelocity = new Vector2(
                moveInput * moveSpeed,
                playerBody.linearVelocityY
            );
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    System.Collections.IEnumerator IncreaseSlider(
        Slider slider,
        float targetValue
    )
    {
        while (slider.value < targetValue)
        {
            slider.value = Mathf.Lerp(
                slider.value,
                targetValue,
                Time.deltaTime * 2f
            );

            yield return null;
        }

        slider.value = targetValue;
    }

    System.Collections.IEnumerator DecreaseSlider(
        Slider slider,
        float targetValue
    )
    {
        while (slider.value > targetValue)
        {
            slider.value = Mathf.Lerp(
                slider.value,
                targetValue,
                Time.deltaTime * 2f
            );

            yield return null;
        }
    }

    void Jump(InputAction.CallbackContext ctx)
    {
        if (isOnGround)
        {
            playerBody.linearVelocity = new Vector2(
                playerBody.linearVelocity.x, jumpHeight
            );
        }
    }

    System.Collections.IEnumerator GasDash(Vector2 direction, float thrust)
    {
        isDashing = true;
        playerBody.AddForce(
            direction * thrust,
            ForceMode2D.Impulse
        );

        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
        gasSlider.value = 0f;

        moveSpeed = defaultMoveSpeed;
    }

    void PlayWalkSound()
    {
        int randomIndex = UnityEngine.Random.Range(0, walkSounds.Count);
        playerAudio.PlayOneShot(walkSounds[randomIndex]);
    }

    void PlayJumpSound()
    {
        int randomIndex = UnityEngine.Random.Range(0, jumpSounds.Count);
        playerAudio.PlayOneShot(jumpSounds[randomIndex]);
    }

    void ReleaseGas(InputAction.CallbackContext ctx)
    {
        if (gasSlider.value > 0f)
        {
            float thrust = gasSlider.value * 100;
            Vector2 direction = isFacingRight ? transform.right : -transform.right;

            playerBody.AddForce(
                direction * thrust,
                ForceMode2D.Impulse
            );

            playerBody.mass = playerMass;
            massValue.text = $"{playerMass} KG";

            int r = UnityEngine.Random.Range(0, heliSounds.Count);
            playerAudio.PlayOneShot(heliSounds[r]);

            Instantiate(dashEffect, back.transform.position, Quaternion.identity);

            impulseSource.GenerateImpulseWithForce(1f);

            StartCoroutine(DecreaseSlider(gasSlider, 0f));
            StopAllCoroutines();
            StartCoroutine(GasDash(direction, thrust));
        }
    }

    void PlayLandingEffect()
    {
        Instantiate(landEffect, foot.position, Quaternion.identity);
    }

    private void SetMoveInput(float value)
    {
        moveInput = value;
    }

    private void OnMoveInput(InputAction.CallbackContext ctx)
    {
        SetMoveInput(ctx.ReadValue<float>());
    }

    private void MoveInputCancel(InputAction.CallbackContext ctx)
    {
        SetMoveInput(0f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Player Mass: {playerBody.mass}");
        FoodItem foodItem = collision.GetComponent<FoodItem>();
        InventoryItemMono item = collision.GetComponent<InventoryItemMono>();

        if (item != null)
        {
            AudioSource.PlayClipAtPoint(itemCollectSound, item.gameObject.transform.position);

            for (int i = 0; i < item.value; i++)
            {
                OnItemInteraction.Invoke(item.item, item.gameObject);
            }
        }

        if (foodItem != null)
        {
            playerBody.mass += foodItem.foodData.massValue / 1000;
            float retardValue = Mathf.Abs(foodItem.foodData.massValue / 1000);

            if (moveSpeed - retardValue >= 0f)
            {
                moveSpeed -= retardValue;
            }

            massValue.text = $"{Mathf.Round(playerBody.mass)} KG";

            Instantiate(eatBurst, collision.transform.position, Quaternion.identity);
            playerAudio.PlayOneShot(foodSound);
            Destroy(collision.gameObject);

            float someValue = playerBody.mass * 2 / 100;
            Debug.LogError($"Gas Slider Value: ${someValue}");
            StartCoroutine(IncreaseSlider(gasSlider, playerBody.mass * 2 / 10));
        }
    }

    void OnItemEquipped(Sprite itemImage, string tag)
    {
        activeItemSprite.sprite = itemImage;
        activeItemTag = tag;
    }

    void TakeDamage(float maxDamage, Vector2? source = null)
    {
        float damage = minDamage;
        float distanceToSource = Vector2.Distance(transform.position, source.HasValue ? source.Value : Vector2.zero);
        if (Mathf.Abs(distanceToSource) <= maxDamageDistance)
        {
            float x = 1f - Mathf.InverseLerp(.8f, maxDamageDistance, distanceToSource);
            float calcDamage = Mathf.Round(Mathf.Lerp(minDamage, maxDamage, x));

            damage = calcDamage;
        }
        playerHealth -= damage;
        StartCoroutine(DecreaseSlider(healthSlider, playerHealth));

        GameObject damageText = Instantiate(floatingText, transform.position + floatingTextOffset, Quaternion.identity);
        TMP_Text textObj = damageText.GetComponentInChildren<TMP_Text>();

        textObj.text = $"- {Mathf.RoundToInt(damage)}";

        Destroy(damageText, 1f);

        knockTimer = .2f;

        float dirX = source.HasValue
        ? (transform.position.x >= source.Value.x ? 1f : -1f)
        : (isFacingRight ? -1f : 1f);

        playerBody.linearVelocity = new Vector2(dirX * knockX, knockY);

        GameObject effect = Instantiate(bloodSplashEffect, transform.position, Quaternion.identity);
        Destroy(effect, .5f);

        if (playerHealth <= 0f)
        {
            animator.SetBool("isDead", true);
            OnPlayerDead.Invoke(true);
        }
    }

    void OnShoot(InputAction.CallbackContext ctx)
    {
        if (crosshair != null && activeItemSprite.sprite != null)
        {
            Vector3 screenPos = crosshair.transform.position;
            screenPos.z = Mathf.Abs(Camera.main.transform.position.z);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

            Vector2 finalPos = new Vector2(worldPos.x, worldPos.y);


            if (activeItemSprite != null)
            {
                GameObject projectile = new GameObject("temp")
                {
                    tag = activeItemTag
                };
                projectile.transform.position = holdPoint.transform.position;

                Projectile proj = projectile.AddComponent<Projectile>();

                proj.Intialize(activeItemSprite);

                projectile.transform.localScale = new Vector3(2.5f, 2.5f, 0);

                Vector2 vector = new Vector2(
                    holdPoint.transform.position.x,
                    holdPoint.transform.position.y
                );

                proj.Launch(finalPos - vector);

                playerAudio.PlayOneShot(throwSound);

                OnItemUsed.Invoke(activeItemSprite.sprite);
            }
        }
    }

    void OnItemExhausted(Sprite itemSprite)
    {
        if (activeItemSprite.sprite == itemSprite)
        {
            activeItemSprite.sprite = null;
            Color color = activeItemSprite.color;
            color.a = 0f;
            activeItemSprite.color = color;
        }
    }

    void OnBombDropped(Vector2 pos)
    {
        Vector2 diff = (Vector2)transform.position - pos;
        if (diff.magnitude < 4f)
        {
            StartCoroutine(DecreaseSlider(healthSlider, playerHealth - 8f));
        }
    }

    void OnPlayerHitByBomb(GameObject targetObj, float baseDamage)
    {
        float damage = Mathf.Abs(targetObj.transform.position.magnitude - gameObject.transform.position.magnitude);
        float clamped = Mathf.Clamp(damage, 5f, 20f);

        playerHealth -= clamped + baseDamage;
        DecreaseSlider(healthSlider, playerHealth);
    }

    void OnLevelComplete(bool dummy)
    {
        playerControls.Keyboard.Disable();
    }

    void OnReplay(int dummyData)
    {
        Time.timeScale = 1f;
        transform.position = startPosition;

        playerHealth = 100f;
        StartCoroutine(IncreaseSlider(healthSlider, playerHealth));
    }

    void OnGameOver(bool dummy)
    {
        gameObject.SetActive(false);
    }

    void OnPlayerEnterNuclearWaste(bool data)
    {
        TakeDamage(100);
    }

    void OnDisable()
    {
        playerControls.Keyboard.Move.performed -= MoveInputCancel;
        playerControls.Keyboard.Move.canceled -= MoveInputCancel;

        playerControls.Keyboard.Jump.performed -= Jump;

        playerControls.Keyboard.Release.performed -= ReleaseGas;

        playerControls.Keyboard.Shoot.performed -= OnShoot;

        InventoryManager.OnItemEquipped -= OnItemEquipped;
        InventoryManager.OnItemExhausted -= OnItemExhausted;
        GameOverFunctions.OnRestartPressed -= OnReplay;
        Bomb.OnPlayerWithinRadius -= OnPlayerHitByBomb;

        Bomb.OnBombDropped -= OnBombDropped;

        DroneBullet.OnDroneBulletHitPlayer -= TakeDamage;

        GameOver.OnGameOver -= OnGameOver;

        Door.OnLevelCompleted -= OnLevelComplete;

        playerControls.Disable();
    }

    void OnEnable()
    {
        playerControls.Keyboard.Move.performed += OnMoveInput;
        playerControls.Keyboard.Move.canceled += MoveInputCancel;

        playerControls.Keyboard.Jump.performed += Jump;

        playerControls.Keyboard.Release.performed += ReleaseGas;

        playerControls.Keyboard.Shoot.performed += OnShoot;

        GameOverFunctions.OnRestartPressed += OnReplay;

        Bomb.OnBombDropped += OnBombDropped;
        Bomb.OnPlayerWithinRadius += OnPlayerHitByBomb;

        GameOver.OnGameOver += OnGameOver;

        DroneBullet.OnDroneBulletHitPlayer += TakeDamage;

        Door.OnLevelCompleted += OnLevelComplete;

        playerControls.Enable();
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
        }
    }
}
