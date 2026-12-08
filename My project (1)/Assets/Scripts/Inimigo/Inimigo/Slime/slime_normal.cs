using UnityEngine;

public class slime_normal : MonoBehaviour
{
    private bool morreu = false;
    private float VidaMaxima = Variaveis.slimeVidaMaxima;
    private float VidaAtual;
    private float velocidade = Variaveis.slimeVelocidade;
    public Rigidbody2D rb;
    public GameObject prefab_dano;
    public GameObject prefab_xp;
    public GameObject lava_prefab;
    private Transform player_transform;
    private Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_transform = GameObject.FindGameObjectWithTag("Player").transform;
        //animator = GetComponent<Animator>();
        VidaAtual = VidaMaxima;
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

    void Morte()
    {
        if (morreu) return;
        morreu = true;


        if (animator != null)
        {
            animator.SetTrigger("morrer");
        }



        rb.linearVelocity = Vector2.zero;

        Destroy(gameObject, 0.7f);
        if (Variaveis.minutos < 1)
        {

            Instantiate(prefab_xp, transform.position, Quaternion.identity);

        }
        else
        {
            if (Random.Range(1, 3) == 1)
            {
                Instantiate(prefab_xp, transform.position, Quaternion.identity);
            }
        }
        Variaveis.inimigos_atuais -= 1;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (morreu) return;
        Vector2 vector_dist = player_transform.position - transform.position;
        Vector2 dist_norm = vector_dist.normalized;
        rb.linearVelocity = dist_norm * velocidade; //transform.right
    }
}
