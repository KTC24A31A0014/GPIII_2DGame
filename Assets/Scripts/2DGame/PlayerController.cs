using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]

public class PlayerController : MonoBehaviour
{
    [Header("ジャンプ設定")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private LayerMask groundLayer;

    [Header("コライダー設定")]
    [SerializeField] private Vector3 normalColliderSize     = new Vector3(1.5f, 4f, 1f);

    //-------------------内部変数-------------------//

    private Rigidbody2D rb;
    public Animator anime;
    private BoxCollider2D bCollider;

    private bool isGrounded;
    private bool isDead;

    private static readonly int AnimeRun    = Animator.StringToHash("isRun");
    private static readonly int AnimeJump   = Animator.StringToHash("jump");
    private static readonly int AnimeDead = Animator.StringToHash("isDead");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bCollider = GetComponent<BoxCollider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;

        CheckGround();
        UpdateAnime();
        HandleJump();
    }

    private void CheckGround()
    {
        Vector2 origin = (Vector2)transform.position + bCollider.offset + Vector2.down * (bCollider.size.y * 0.5f + 0.05f);
        isGrounded = Physics2D.OverlapCircle(origin, 0.1f, groundLayer);
    }   

    private void HandleJump()
    {
        bool jumpInput = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetMouseButtonDown(0);

        if (jumpInput && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anime.SetTrigger(AnimeJump);
        }
    }

    private void UpdateAnime()
    {
        anime.SetBool(AnimeRun, true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = Vector3.zero;
        anime.SetBool(AnimeDead, true);
        GameManager.Instance.OnPlayerDied();
    }

    public void Reset()
    {
        isDead = false;
        bCollider.size = normalColliderSize;
        rb.linearVelocity = Vector3.zero;
        anime.SetBool(AnimeDead, false);
        anime.SetBool(AnimeRun, true);
    }
}
