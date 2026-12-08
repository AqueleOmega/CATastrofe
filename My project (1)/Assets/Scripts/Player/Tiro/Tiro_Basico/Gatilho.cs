using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Gatilho : MonoBehaviour
{
    public GameObject modelo;
    public GameObject modelo2;
    public GameObject modelo3;
    public GameObject modelo4;
    public GameObject modelo5;
    Transform player_transform;
    Transform bala_transform;
    public AudioSource audioSource;
    public AudioClip Tiro;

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
            yield return new WaitForSeconds(Variaveis.cooldown_bala);
            //cada (cooldown) segundos executa a parte de baixo

            if (Variaveis.ArtefatoEstrela == false)
            {
                GameObject Tiro_INST = Instantiate(modelo, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

                Bala_Instanciada tiro = Tiro_INST.AddComponent<Bala_Instanciada>();
                //adiciona a script 'bala instanciada' a bala, e colocamos o apelido tiro para ser possivel mexer nela via script Gatilho

                tiro.rb = Tiro_INST.GetComponent<Rigidbody2D>();
                //colocamos um rigidbody no objeto instaciado para ele conseguir se mover

                audioSource.PlayOneShot(Tiro);
                //toca o som de tiro

                tiro.Chefe();
                //chamamos o metodo chefe no script instaciado
            }
            else
            {
                GameObject Tiro_INST = Instantiate(modelo, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

                Bala_Instanciada tiro = Tiro_INST.AddComponent<Bala_Instanciada>();
                //adiciona a script 'bala instanciada' a bala, e colocamos o apelido tiro para ser possivel mexer nela via script Gatilho

                GameObject Tiro_Auxiliar01 = Instantiate(modelo2, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

                GameObject Tiro_Auxiliar02 = Instantiate(modelo3, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

                GameObject Tiro_Auxiliar03 = Instantiate(modelo4, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

                GameObject Tiro_Auxiliar04 = Instantiate(modelo5, player_transform.position, Quaternion.Euler(0, 0, 0));
                //instancia uma bala baseado no mobelo(prefab) na posição do jogador e com rotação 0

            }
        }
    }
}

