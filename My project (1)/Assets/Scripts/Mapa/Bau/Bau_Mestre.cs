using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Bau_Mestre : MonoBehaviour
{
    public GameObject painel_bau;
    public GameObject Roleta;
    bool Roletainicia = false;
    public void AbrirBau()
    {
        Time.timeScale = 0;
        painel_bau.SetActive(true);
        
    }
    public void FecharBau()
    {
        painel_bau.SetActive(false);
        Time.timeScale = 1;
    }

    public void FecharBauRoleta()
    {
        painel_bau.SetActive(false);
    }

    public void Cura()
    {
        GanharVida.Life_Change(4);
    }

    public void Velocidade()
    {
        Variaveis.velocidade_player += 0.5f;
    }

    public void roleta()
    {
        Roleta.SetActive(true);
        Roletainicia = true;
        Time.timeScale = 0f;
    }

    public void Morrer()
    {
        Variaveis.vida = -2;
    }
}
