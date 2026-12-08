using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Bau_Mestre : MonoBehaviour
{
    public GameObject painel_bau;
    public GameObject Roleta;
    public GameObject deathButton;
    public GameObject starButton;

    public void AbrirBau()
    {
        Time.timeScale = 0;

        deathButton.SetActive(true);
        starButton.SetActive(true);

        if(Variaveis.ArtefatoEstrela == false)
        {
            EsconderMorte();
        }
        else
        {
            EsconderEstrela();
        }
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
        Time.timeScale = 0f;
    }

    public void Morrer()
    {
        Variaveis.vida = -2;
    }

    public void Estrela()
    {
        Variaveis.ArtefatoEstrela = true;
    }

    public void EsconderMorte()
    {
        deathButton.SetActive(false);
    }
    public void EsconderEstrela()
    {
        starButton.SetActive(false);
    }
}
