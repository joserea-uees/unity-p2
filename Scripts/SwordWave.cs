using UnityEngine;

public class SwordWave : MonoBehaviour
{
    [Header("Movement Settings")]
    public float waveSpeed = 15f;          // Velocidad de la onda
    public float waveLifetime = 30f;        // Tiempo antes de destruirse
    
    [Header("Damage Settings")]
    public int damage = 1;                 // Daño que causa
    public string enemyTag = "Enemy";      // Tag de los enemigos
    
    [Header("Visual Settings")]
    public Sprite[] waveSprites;           // Sprites para animar la onda
    public float animationSpeed = 0.1f;    // Velocidad de animación
    
    private Rigidbody2D myRigidbody2D;
    private SpriteRenderer mySpriteRenderer;
    private int spriteIndex = 0;
    
    void Start()
    {
        // Configurar componentes
        myRigidbody2D = GetComponent<Rigidbody2D>();
        if (myRigidbody2D == null)
        {
            myRigidbody2D = gameObject.AddComponent<Rigidbody2D>();
        }
        
        // Configurar Rigidbody2D para movimiento horizontal
        myRigidbody2D.gravityScale = 0f;
        myRigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        myRigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        if (mySpriteRenderer == null)
        {
            mySpriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        
        // Destruir después del tiempo de vida
        Destroy(gameObject, waveLifetime);
        
        // Iniciar animación si hay sprites
        if (waveSprites != null && waveSprites.Length > 0)
        {
            InvokeRepeating("AnimateWave", 0f, animationSpeed);
        }
    }
    
    void Update()
    {
        // Mover la onda constantemente hacia la derecha
        transform.Translate(Vector2.right * waveSpeed * Time.deltaTime);
    }
    
    void AnimateWave()
    {
        if (waveSprites != null && waveSprites.Length > 0 && mySpriteRenderer != null)
        {
            mySpriteRenderer.sprite = waveSprites[spriteIndex];
            spriteIndex = (spriteIndex + 1) % waveSprites.Length;
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobar si golpea a un enemigo (ItemBad)
        if (collision.CompareTag("ItemBad"))
        {
            Destroy(collision.gameObject); // Destruir el enemigo
            Destroy(gameObject);            // Destruir la onda
        }
        
    }
}
