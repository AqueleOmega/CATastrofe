using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    public Text cronometro;
    public GameObject Roleta;
    public GameObject prefabSlimeRei;
    bool First = false; 
    bool Second = false;
    bool Third = false;
    bool Fourth = false;
    bool Fifth = false;
    bool Sixth = false;
    bool Seventh = false;
    bool Roletainicia = false;
    
    // Update is called once per frame
    void Update()
    {
        Variaveis.segundos += Time.deltaTime * Variaveis.acel_tempo;
        float tempoarrendodado = Mathf.CeilToInt(Variaveis.segundos) - Variaveis.minutos * 60;
        if (tempoarrendodado >= 60)
        {
            Debug.Log(tempoarrendodado);
            tempoarrendodado -= 60;
            Variaveis.minutos += 1;
            Roletainicia = false;
        }

        if (Variaveis.minutos == 0)
        {
            cronometro.text = "Tempo: " + tempoarrendodado + "s";
        }

        else
        {
            cronometro.text = "Tempo: " + Variaveis.minutos + "m" + tempoarrendodado + "s";
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 20 && First == false)
        {
            Debug.Log("1");
            Variaveis.cooldowninimigos = 0.8f;
            Variaveis.inimigos_maximos = 30;
            First = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 60 && Second == false)
        {
            Debug.Log("2");
            Variaveis.cooldowninimigos = 2f;
            Variaveis.inimigos_maximos = 20;
            Variaveis.xp_inimigo1 *= 2;
            Second = true;
        }

        if(Mathf.CeilToInt(Variaveis.segundos) == 90 && Third == false) //90
        {
            Debug.Log("3");
            Variaveis.cooldowninimigos = 0.3f;
            Variaveis.inimigos_maximos = 100;
            Third = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 180 && Fourth == false)
        {
            Debug.Log("4");
            Variaveis.cooldowninimigos = 0.2f;
            Variaveis.inimigos_maximos = 300;
            Fourth = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 200 && Fifth == false)
        {
            Debug.Log("5");
            Variaveis.cooldowninimigos = 0.02f;
            Variaveis.velocidade_inimigo3 = 5f;
            Variaveis.inimigos_maximos = 1000;
            Fifth = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 240 && Sixth == false) //240
        {
            Debug.Log("5");
            Variaveis.cooldowninimigos = 0.02f;
            Variaveis.velocidade_inimigo3 = 6f;
            Variaveis.inimigos_maximos = 1000;
            Variaveis.xp_inimigo3 *= 4;
            Sixth = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) == 250 && Seventh == false) //250
        {
            Debug.Log("6");
            Instantiate(prefabSlimeRei, GameObject.FindGameObjectWithTag("Player").transform.position + new Vector3(0, 10, 0), Quaternion.identity);
            Seventh = true;
        }



        // Ativa a roleta a cada x minutos
        if (Variaveis.minutos > 0 && Variaveis.minutos % 1 == 0 && !Roletainicia)
        {
            Roleta.SetActive(true);
            Roletainicia = true;
            Time.timeScale = 0f;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) % 60 == 0) 
        {
            tamanho_circulo.Mudar_Alcance_XP(1000);
        }
        else
        {
            tamanho_circulo.Mudar_Alcance_XP(Variaveis.tamanho_coletor_xp);
        }
    }
}
