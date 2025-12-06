using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float playerJumForce = 20f;
    public float playerSpeed = 5f;
    
    [Header("Walk Animation")]
    public Sprite[] mySprites;
    
    [Header("Attack Settings")]
    public GameObject swordWavePrefab;
    public Transform attackSpawnPoint;
    public float attackCooldown = 0.5f;
    
    [Header("Attack Animation")]
    public Sprite[] attackSprites;
    public float attackAnimationSpeed = 0.12f;
    
    private int index = 0;
    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;
    private bool canAttack = true;
    private bool isAttacking = false;
    private GameManager myGameManager;

    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        myGameManager = FindObjectOfType<GameManager>();
        StartCoroutine(WalkCoRutine());
        
        // Si no se asignó un punto de spawn, crear uno automáticamente
        if (attackSpawnPoint == null)
        {
            GameObject spawnPoint = new GameObject("AttackSpawnPoint");
            spawnPoint.transform.parent = transform;
            spawnPoint.transform.localPosition = new Vector3(1f, 0f, 0f);
            attackSpawnPoint = spawnPoint.transform;
        }
    }

    void Update()
    {
        // Salto
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumForce);
        }
        
        // Movimiento constante
        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
        
        // Ataque
        if (Input.GetKeyDown(KeyCode.E) && canAttack && !isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator WalkCoRutine()
    {
        // Solo animar si NO está atacando
        if (!isAttacking)
        {
            yield return new WaitForSeconds(0.05f);
            mySpriteRenderer.sprite = mySprites[index];
            
            index++;
            if (index == mySprites.Length)
            {
                index = 0;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.05f);
        }

        StartCoroutine(WalkCoRutine());
    }
    
    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        canAttack = false;
        
        // Reproducir animación de ataque si hay sprites asignados
        if (attackSprites != null && attackSprites.Length > 0)
        {
            yield return StartCoroutine(PlayAttackAnimation());
        }
        
        // Crear la onda de espada
        if (swordWavePrefab != null)
        {
            Instantiate(swordWavePrefab, attackSpawnPoint.position, Quaternion.identity);
        }
        
        // Esperar el cooldown
        yield return new WaitForSeconds(attackCooldown);
        
        canAttack = true;
        isAttacking = false;
    }
    
    IEnumerator PlayAttackAnimation()
    {
        // Guardar el sprite original
        Sprite originalSprite = mySpriteRenderer.sprite;
        
        // Reproducir cada sprite de la animación de ataque
        for (int i = 0; i < attackSprites.Length; i++)
        {
            mySpriteRenderer.sprite = attackSprites[i];
            yield return new WaitForSeconds(attackAnimationSpeed);
        }
        
        // Restaurar el sprite original
        mySpriteRenderer.sprite = originalSprite;
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ItemGood"))
        {
            Destroy(collision.gameObject);
            myGameManager.AddScore();
        }
        else if (collision.CompareTag("ItemBad"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if (collision.CompareTag("DeathZone"))
        {
            PlayerDeath();
        }
    }
    
    void PlayerDeath()
    {
        // Aquí puedes añadir lógica de muerte
        // Por ejemplo: recargar la escena
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}