using UnityEngine;
using System.Collections;

public class Garras : MonoBehaviour
{
    public GameObject modelo;
    Transform player_transform;
    Transform bala_transform;

    // Update is called once per frame
    void Start()
    {
        player_transform = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(Tempo());

    }

    IEnumerator Tempo()
    {
        while (true)
        {
            yield return new WaitForSeconds(Variaveis.Garras_cooldown);
            //cada (cooldown) segundos executa a parte de baixo

            GameObject Tiro_INST = Instantiate(modelo, player_transform.position, Quaternion.Euler(0, 0, 0));
            //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

            Garras_Instanciada tiro = Tiro_INST.AddComponent<Garras_Instanciada>();
            //adiciona a script 'bala instanciada' a bala, e colocamos o apelido tiro para ser possivel mexer nela via script Gatilho

            tiro.Chefe();
            //chamamos o metodo chefe no script instaciado
        }
    }
}
