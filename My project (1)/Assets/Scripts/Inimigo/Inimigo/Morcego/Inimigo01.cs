using UnityEngine;

public class Inimigo01 : MonoBehaviour
{
    float VidaMaxima = Variaveis.vida_max_inimigo1;
    float VidaAtual;
    float velocidade = Variaveis.velocidade_inimigo1;
    public Rigidbody2D rb;
    public GameObject prefab_dano;
    public GameObject prefab_xp;
    public GameObject prefab_cura;
    public GameObject lava_prefab;
    Transform player_transform;
    private Animator animator;
    private bool morreu = false;

    void Start()
    {
        VidaAtual = VidaMaxima;
        player_transform = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    void Morte()
    {
        if (morreu) return;
        morreu = true;

        if (animator != null)
        {
            animator.SetTrigger("morrer");
        }

        rb.linearVelocity = Vector2.zero;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        int spawnCura = Random.Range(1,101);
        if (spawnCura < 3)
        {
            Instantiate(prefab_cura,transform.position,Quaternion.identity);
        }
        Destroy(gameObject, 0.7f);
        if (Variaveis.minutos < 1)
        {
            
           Instantiate(prefab_xp, transform.position, Quaternion.identity);
            
        }
        else if (Variaveis.minutos == 1)
        {
            if (Random.Range(1, 3) == 1)
            {
                Instantiate(prefab_xp, transform.position, Quaternion.identity);
            }
        }
        else if (Variaveis.minutos > 1)
        {
            if (Random.Range(1, 20) == 1)
            {
                Instantiate(prefab_xp, transform.position, Quaternion.identity);
            }
        }
        Variaveis.inimigos_atuais -= 1;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Bala"))
        {
            if (morreu) return;
            Destroy(col.gameObject);
            float dano = Mathf.RoundToInt(Random.Range(Variaveis.dano_player / 1.20f, Variaveis.dano_player * 1.20f));
            VidaAtual -= dano;
            Dano_PopUp.Create(transform.position, dano, prefab_dano);
            if (VidaAtual <= 0)
            {
                Morte();
            }
        }

        if (col.gameObject.CompareTag("BolaDeFogo"))
        {
            Destroy(col.gameObject);
            float dano = Mathf.RoundToInt(Random.Range(Variaveis.dano_player / 1.20f, Variaveis.dano_player * 1.20f));
            VidaAtual -= dano;
            Dano_PopUp.Create(transform.position, dano, prefab_dano);
            BolaFogo_Instanciada.LavaSpawn(transform, lava_prefab);
            if (VidaAtual <= 0)
            {
                Morte();
            }
        }
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Lava"))
        {
            float dano = Mathf.RoundToInt(Random.Range(Variaveis.BolaFogo_DanoLava / 1.20f, Variaveis.BolaFogo_DanoLava * 1.20f));
            VidaAtual -= dano / 100;
            Dano_PopUp.Create(transform.position, dano / 100, prefab_dano);
            if (VidaAtual <= 0)
            {
                Morte();
            }
        }
    }

    void FixedUpdate()
    {
        if (morreu) return;
        Vector2 vector_dist = player_transform.position - transform.position;
        Vector2 dist_norm = vector_dist.normalized;
        rb.linearVelocity = dist_norm * velocidade; //transform.right
    }
}
