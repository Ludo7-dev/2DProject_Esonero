using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float normalSpeed = 9f;
    [SerializeField] private float sprintSpeed = 15f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float doubleJumpForce = 10f;
    private float xInput;

    [Header("Sprint & Stamina")]
    public float sprintEnergy = 1f;
    public float consumptionSpeed = 0.5f;
    public float recoverySpeed = 0.2f;
    private bool isSprinting = false;
    private bool isExhausted = false;

    [Header("UI References")]
    public GameObject sprintSlider;
    public UnityEngine.UI.Slider slider;

    [Header("Collision & Physics")]
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private Vector2 groundBoxSize = new Vector2(1.2f, 0.1f);
    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private LayerMask whatIsGround;
    private bool isGrounded;
    private bool isAirborn;
    private bool isWallDetected;
    private int facingDirection = 1;
    public bool facingRight = true;

    [Header("Wall Jump Settings")]
    [SerializeField] private float wallJumpDuration = 0.2f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(5f, 15f);
    private bool isWallJumping;

    [Header("Abilities & Combat")]
    public bool attackUnlocked = false;
    public bool sprintUnlocked = false;
    public bool canJump = true;
    public bool CanDoubleJump = true;
    private bool isAttacking = false;
    [SerializeField] private float attackDuration = 0.3f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private LayerMask enemyLayer;

    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        speed = normalSpeed;

        if (slider == null)
            slider = GetComponentInChildren<UnityEngine.UI.Slider>(true);

        if (slider != null)
        {
            sprintSlider = slider.gameObject;
            slider.maxValue = 1f;
            slider.value = 1f;
            sprintSlider.SetActive(false);
        }
    }

    private void Update()
    {
        if (isDead) return;

        Move();
        Raycast();
        AirbornStatus();
        HandleAnimation();
        HandleSprint();

        if (attackUnlocked && !isAttacking && Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        WallSlide();
    }

    private void HandleSprint()
    {
        if (!GameManager.instance.sprintUnlocked) return;

        bool isHoldingShift = Input.GetKey(KeyCode.LeftShift);
        bool isMoving = Mathf.Abs(xInput) > 0.1f;

        if (isHoldingShift && isMoving && sprintEnergy > 0 && !isExhausted)
        {
            isSprinting = true;
            speed = sprintSpeed;
            sprintEnergy -= consumptionSpeed * Time.deltaTime;

            if (sprintEnergy <= 0)
            {
                sprintEnergy = 0;
                isExhausted = true;
            }
        }
        else
        {
            isSprinting = false;
            speed = normalSpeed;

            if (sprintEnergy < 1f)
                sprintEnergy += recoverySpeed * Time.deltaTime;

            if (isExhausted && sprintEnergy > 0.2f)
                isExhausted = false;
        }

        if (sprintSlider != null)
        {
            sprintSlider.SetActive(sprintEnergy < 0.99f);
            slider.value = sprintEnergy;
        }
    }

    private void Move()
    {
        xInput = Input.GetAxis("Horizontal");

        if (!isWallDetected && !isWallJumping)
            rb.linearVelocity = new Vector2(xInput * speed, rb.linearVelocity.y);

        if ((xInput < 0 && facingRight) || (xInput > 0 && !facingRight))
            Flip();

        if (canJump && Input.GetKeyDown(KeyCode.Space))
            JumpButton();
    }

    private void JumpButton()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isAirborn = true;
            CanDoubleJump = true;
        }
        else if (isWallDetected)
        {
            WallJump();
        }
        else if (CanDoubleJump)
        {
            CanDoubleJump = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce);
        }
    }

    private void WallJump()
    {
        rb.linearVelocity = new Vector2(wallJumpForce.x * -facingDirection, wallJumpForce.y);
        Flip();
        StartCoroutine(WallJumpRoutine());
    }

    private IEnumerator WallJumpRoutine()
    {
        isWallJumping = true;
        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }

    private void Raycast()
    {
        isGrounded = Physics2D.BoxCast(transform.position, groundBoxSize, 0f, Vector2.down, groundCheckDistance, whatIsGround);
        isWallDetected = Physics2D.Raycast(transform.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround);
    }

    private void AirbornStatus()
    {
        // Tolleranza per gli angoli: resetta il salto solo se tocchi terra e non stai salendo velocemente
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            if (isAirborn)
            {
                isAirborn = false;
                CanDoubleJump = true;
            }
        }
        else if (!isGrounded)
        {
            isAirborn = true;
        }
    }

    private void WallSlide()
    {
        if (isWallDetected && rb.linearVelocity.y < 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.Rotate(0f, 180f, 0f);
        facingRight = !facingRight;

        // Ruota lo slider di altri 180 gradi per annullare la rotazione del padre
        if (sprintSlider != null)
        {
            sprintSlider.transform.Rotate(0f, 180f, 0f);
        }
    }

    public bool IsAttacking() => isAttacking;

    void Attack()
    {
        anim.SetTrigger("Attack");
        isAttacking = true;
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
            enemy.GetComponent<EnemyAi>()?.TakeDamage();
        }
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(attackDuration);
        isAttacking = false;
    }

    void HandleAnimation()
    {
        anim.SetFloat("XVelocity", Mathf.Abs(rb.linearVelocity.x));
        anim.SetFloat("YVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("IsWallSlide", isWallDetected);
        anim.SetBool("IsSprinting", isSprinting);
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        anim.SetTrigger("Die");

        // Ferma fisicamente il lupo per non farlo scivolare mentre muore
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static; // Lo blocca sul posto

        GetComponent<Collider2D>().enabled = false;

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
     
        yield return new WaitForSeconds(1.0f);

        
        if (GameManager.instance != null)
        {
            GameManager.instance.RespawnPlayer();
        }

        
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Vector3 boxPos = transform.position + Vector3.down * groundCheckDistance;
        Gizmos.DrawWireCube(boxPos, new Vector3(groundBoxSize.x, groundBoxSize.y, 1f));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3.right * facingDirection * wallCheckDistance));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bear")) Die();
    }
}