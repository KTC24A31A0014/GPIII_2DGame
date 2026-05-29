using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Animator))]

public class PlayerController : MonoBehaviour
{
    [Header("ÉWÉÉÉìÉvê›íË")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private LayerMask groundLayer;

    [Header("ÇµÇ·Ç™Ç›ê›íË")]
    [SerializeField] private Vector3 normalColliderSize     = new Vector3(1f, 2f, 1f);
    [SerializeField] private Vector3 normalColliderCenter   = new Vector3(0f, 0.2f, 0f);

    //-------------------ì‡ïîïœêî-------------------//

    private Rigidbody rb;
    private Animator anime;
    private BoxCollider bCollider;

    private bool isGrounded;
    private bool isDead;

    private static readonly int AnimeRun    = Animator.StringToHash("Run");
    private static readonly int AnimeJump   = Animator.StringToHash("Jump");
    private static readonly int AnimeDead = Animator.StringToHash("Dead");

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anime = GetComponent<Animator>();
        bCollider = GetComponent<BoxCollider>();

        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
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
        HandleJump();
        UpdateAnime();
    }

    private void CheckGround()
    {
        Vector3 origin = transform.position + bCollider.center + Vector3.down * (bCollider.size.y / 2 - 0.1f);
        isGrounded = Physics.CheckSphere(origin, 0.1f, groundLayer);
    }   

    private void HandleJump()
    {
        bool jumpInput = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetMouseButtonDown(0);

        if (jumpInput && isGrounded)
        {
            rb.linearVelocity = new Vector3(0f, 0f, 0f);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void UpdateAnime()
    {
        anime.SetBool(AnimeRun, isGrounded);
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
