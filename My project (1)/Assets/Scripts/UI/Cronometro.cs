using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    public Text cronometro;
    public GameObject Roleta;
    bool First = false; 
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

        if (Variaveis.segundos > 50 && First == false)
        {
            Variaveis.cooldowninimigos = 0.5f;
            First = true;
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
