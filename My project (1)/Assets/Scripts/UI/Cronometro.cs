using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    public Text cronometro;
    public GameObject Roleta;
    bool First = false; 
    bool Second = false;
    bool Third = false;
    bool Fourth = false;

    bool Fifth = false;
    bool Roletainicia = false;
    
    // Update is called once per frame
    void Update()
    {
        Variaveis.segundos += Time.deltaTime * Variaveis.acel_tempo;
        float tempoarrendodado = Mathf.CeilToInt(Variaveis.segundos);
        if (tempoarrendodado >= 60)
        {
            Variaveis.segundos -= 60;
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

        if (Mathf.CeilToInt(Variaveis.segundos) % 20 == 0 && First == false)
        {
            Variaveis.cooldowninimigos = 0.8f;
            Variaveis.inimigos_maximos = 30;
            First = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) % 60 == 0 && Second == false)
        {
            Variaveis.cooldowninimigos = 1f;
            Variaveis.inimigos_maximos = 20;
            Second = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) % 90 == 0 && Third == false)
        {
            Variaveis.cooldowninimigos = 0.7f;
            Variaveis.inimigos_maximos = 200;
            Third = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) % 180 == 0 && Fourth == false)
        {
            Variaveis.cooldowninimigos = 0.02f;
            Variaveis.inimigos_maximos = 1000;
            Fourth = true;
        }

        if (Mathf.CeilToInt(Variaveis.segundos) % 200 == 0 && Fifth == false)
        {
            Variaveis.cooldowninimigos = 0.02f;
            Variaveis.velocidade_inimigo3 = 5f;
            Variaveis.inimigos_maximos = 1000;
            Fourth = true;
        }



        // Ativa a roleta a cada x minutos
        if (Variaveis.minutos > 0 && Variaveis.minutos % 1 == 0 && !Roletainicia)
        {
            Roleta.SetActive(true);
            Roletainicia = true;
            Time.timeScale = 0f;
        }
    }
}
