using UnityEngine;

public class Player : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public Sprite[] sprites;
    private int SpriteIndex;
    private Rigidbody2D r2d;
    public float jumpForce = 5f;
    public float gravity = -4f;
    private gamemanager gm;
    private Vector3 startPosition;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        r2d = GetComponent<Rigidbody2D>();
        gm = FindFirstObjectByType<gamemanager>();
        startPosition = transform.position;
    }

    private void Start()
    {
        // بدء تحريك الصور
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void AnimateSprite()
    {
        if (sprites.Length == 0 || spriteRenderer == null) return;
        
        SpriteIndex++;
        if (SpriteIndex >= sprites.Length)
            SpriteIndex = 0;
        spriteRenderer.sprite = sprites[SpriteIndex];
    }

    private void Update()
    {
        // إذا كانت اللعبة متوقفة تماماً لا تستجيب للقفز
        if (Time.timeScale == 0f) return; 

        if (Input.GetKeyDown(KeyCode.Space))
        {
            r2d.linearVelocity = Vector2.up * jumpForce;
        }
    }

    private void FixedUpdate()
    {
        // إذا كانت اللعبة متوقفة لا تطبق الجاذبية اليدوية
        if (Time.timeScale == 0f) return;

        r2d.linearVelocity += new Vector2(0f, gravity * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            gm.GameOver();
        }
        else if (other.gameObject.CompareTag("Score"))
        {
            gm.IncreaseScore();
        }
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        if (r2d != null)
        {
            r2d.linearVelocity = Vector2.zero;
        }
    }
}