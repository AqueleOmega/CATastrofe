using UnityEngine;
using System.Collections;

public class Spawn : MonoBehaviour
{
    public GameObject inimigo01;
    public GameObject inimigo02;
    public GameObject inimigo03;

    Transform player_transform;
    float distancia = Variaveis.distancia_inimigos;
    float quantia_maxima = Variaveis.inimigos_maximos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_transform = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(spawn());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(Variaveis.cooldowninimigos);

            float randomX = Random.Range(-100, 100);
            float randomY = Random.Range(-100, 100);

            Vector2 dist_norm = new Vector2(randomX,randomY).normalized * distancia;

            if (dist_norm == new Vector2 (0,0))
            {
                randomY = 10;
                dist_norm = new Vector2(randomX,randomY).normalized;
            }

            Vector2 dist_true = new Vector2(player_transform.position.x, player_transform.position.y) + dist_norm;


            if (Variaveis.inimigos_atuais < Variaveis.inimigos_maximos) //se tem espa�o pro inimigo spawnar
            {
                if (Variaveis.minutos < 1)
                {
                    GameObject Inimigo = Instantiate(inimigo01, dist_true, transform.rotation);
                }
                else if (Variaveis.minutos == 1)
                {
                    GameObject Inimigo = Instantiate(inimigo02, dist_true, transform.rotation);
                }
                else
                {
                    GameObject Inimigo = Instantiate(inimigo03, dist_true, transform.rotation);
                }

                Variaveis.inimigos_atuais += 1;
            }
        

        }
    }
}
