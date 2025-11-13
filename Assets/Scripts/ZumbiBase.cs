using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public abstract class ZumbiBase : MonoBehaviour
{
    [Header("Atributos Básicos do Zumbi")]
    [SerializeField]
    protected int saude = 150;

    [SerializeField]
    protected float velocidadeMovimento = 0.5f;

    [Header("Atributos de Ataque")]
    [SerializeField]
    protected int danoAtaque = 25;

    [SerializeField]
    protected float cadenciaAtaque = 1.0f;

    // --- Variáveis de Controle ---
    protected PlantaBase plantaAlvo;
    private float timerAtaque;
    protected Rigidbody2D rb;

    // --- MÉTODOS DA UNITY ---

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    protected virtual void Update()
    {
        if (plantaAlvo != null)
        {
            ProcessarAtaque();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (plantaAlvo == null)
        {
            Mover();
        }
        else
        {
            Parar();
        }
    }

    // --- MÉTODOS DE COMPORTAMENTO (FÍSICA) ---

    protected virtual void Mover()
    {
        // CORREÇÃO: Usando linearVelocity
        rb.linearVelocity = new Vector2(-velocidadeMovimento, rb.linearVelocity.y);
    }

    protected virtual void Parar()
    {
        // CORREÇÃO: Usando linearVelocity
        rb.linearVelocity = Vector2.zero;
    }

    // --- MÉTODOS DE COMPORTAMENTO (LÓGICA DE JOGO) ---

    protected virtual void ProcessarAtaque()
    {
        timerAtaque += Time.deltaTime;

        if (timerAtaque >= cadenciaAtaque)
        {
            timerAtaque = 0f;
            if (plantaAlvo != null)
            {
                plantaAlvo.ReceberDano(danoAtaque);
            }
        }
    }

    public virtual void ReceberDano(int dano)
    {
        saude -= dano;
        if (saude <= 0)
        {
            Morrer();
        }
    }

    protected virtual void Morrer()
    {
        // CORREÇÃO: Usando linearVelocity
        rb.linearVelocity = Vector2.zero; // Para o corpo imediatamente
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false; 

        // TODO: Tocar animação de morte
        
        Destroy(gameObject, 2.0f); 
    }

    // --- DETECÇÃO DE COLISÃO ---

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (plantaAlvo != null) return;

        if (collision.gameObject.CompareTag("Planta"))
        {
            PlantaBase planta = collision.gameObject.GetComponent<PlantaBase>();
            if (planta != null)
            {
                plantaAlvo = planta;
                timerAtaque = 0f; 
            }
        }
    }

    protected virtual void OnCollisionExit2D(Collision2D collision)
    {
        if (plantaAlvo != null && collision.gameObject == plantaAlvo.gameObject)
        {
            plantaAlvo = null;
        }
    }
}