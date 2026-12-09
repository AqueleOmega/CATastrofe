using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class LevelUP_Manager : MonoBehaviour
{
    public List<ArmasScriptableObjects> ItensDisponiveis = new List<ArmasScriptableObjects>(); //Linha mais complicada do codigo
    //resumidamente, existe um tipo de classe chamado Scriptable objects,onde vc cria objetos que tem data.
    //E isso � exatamente oq eu quero, ent�o n�o tem pq eu ecrever um monte de codigo se eu posso fazer isso em 5 cliques
    //Ent�o essa linha eu pego a Data dos itens disponiveis(que eu quero pro sorteio) e coloco em uma lista
    public GameObject Janela;

    [Header("Opção01")]
    public TextMeshProUGUI Texto01;

    [Header("Opcão02")]
    public TextMeshProUGUI Texto02;

    [Header("Scripts")]
    public BolaFogo_Gatilho scriptFogo;


    //int QuantiaEscolhida = 3;
    public GameObject Player;


    void Start()
    {
        //nada
    }

    
    public void AbrirMenu()
    {
        Variaveis.levelup_xp = Mathf.CeilToInt(1.1f * Variaveis.levelup_xp);
        Texto01.text = $"(lv. {Variaveis.Bala_Nivel})";
        Texto02.text = $"(lv. {Variaveis.BolaFogo_Nivel})";
        Janela.SetActive(true);
        Time.timeScale = 0f;
    }

    /*
    //isso aqui é só pra escolher 3 numeros aleatorios para sortar qual item aparece quando upa de nivel, pode esconder
    int[] ItemRandom()
    {
        int[] numeros = new int[QuantiaEscolhida];

        for (int i = 0; i < QuantiaEscolhida; i++)
        {
            int novoNumero;
            bool jaExiste;
            do
            {
                novoNumero = UnityEngine.Random.Range(1, ItensDisponiveis.Count + 1);
                jaExiste = false;
                for (int j = 0; j < i; j++)
                {
                    if (numeros[j] == novoNumero)
                    {
                        jaExiste = true;
                        break;
                    }
                }
            } while (jaExiste);

            numeros[i] = novoNumero;
        }
        return numeros;
    }

    void Setup(int[] numeros)
    {
        ArmasScriptableObjects primeiro = ItensDisponiveis[numeros[0] - 1];
        Texto01.text = primeiro.nome;
        Logo01.GetComponent<Image>().sprite = primeiro.imagem;

        ArmasScriptableObjects Segundo = ItensDisponiveis[numeros[1] - 1];
        Texto02.text = Segundo.nome;
        Logo02.GetComponent<Image>().sprite = Segundo.imagem;

        ArmasScriptableObjects Terceiro = ItensDisponiveis[numeros[2] - 1];
        Texto03.text = Terceiro.nome;
        Logo03.GetComponent<Image>().sprite = Terceiro.imagem;
    }
    */

    public void PrimeiraOpção()
    {
        if (Variaveis.Bala_Nivel == 1)
        {
            Variaveis.dano_player += 8;
            Variaveis.Bala_Nivel += 1;
        }

        else if (Variaveis.Bala_Nivel == 2)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.25f;
            Variaveis.Bala_Nivel += 1;
        }

        else if(Variaveis.Bala_Nivel == 3)
        {
            Variaveis.dano_player += 8;
            Variaveis.Bala_Nivel += 1;
        }

        else if(Variaveis.Bala_Nivel == 4)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.25f;
            Variaveis.Bala_Nivel += 1;
        }

        else if(Variaveis.Bala_Nivel == 5)
        {
            Variaveis.dano_player += 8;
            Variaveis.Bala_Nivel += 1;
        }

        else  if (Variaveis.Bala_Nivel == 6)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.25f;
            Variaveis.Bala_Nivel += 1;
        }

        else if(Variaveis.Bala_Nivel > 6 && Variaveis.Bala_Nivel < 10)
        {
            Variaveis.dano_player += 8;
            Variaveis.Bala_Nivel += 1;
        }

        else if (Variaveis.Bala_Nivel == 10)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.4f;
            Variaveis.Bala_Nivel += 1;
        }

        else if (Variaveis.Bala_Nivel > 10 && Variaveis.Bala_Nivel < 15)
        {
            Variaveis.dano_player += 8;
            Variaveis.Bala_Nivel += 1;
            Variaveis.velocidade_bala += 0.4f;
        }

        else if (Variaveis.Bala_Nivel == 15)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.25f;
            Variaveis.Bala_Nivel += 1;
        }

        else if (Variaveis.Bala_Nivel > 15)
        {
            Variaveis.dano_player += 8;
            Variaveis.cooldown_bala /= 1.2f;
            Variaveis.Bala_Nivel += 1;
            Variaveis.velocidade_bala += 0.2f;
        }

        Fechar();
    }

    public void SegundaOpção()
    {
        if (scriptFogo.isActiveAndEnabled == false)
        {
            scriptFogo.enabled = true;
            Variaveis.BolaFogo_Nivel = 1;

        }

        else if (Variaveis.BolaFogo_Nivel == 1)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if(Variaveis.BolaFogo_Nivel == 2)
        {
            Variaveis.BolaFogo_Cooldown /= 1.25f; // um quarto
            Variaveis.BolaFogo_Velocidade += 1;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if(Variaveis.BolaFogo_Nivel == 3)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if(Variaveis.BolaFogo_Nivel == 4)
        {
            Variaveis.BolaFogo_Cooldown /= 1.25f; // um quarto
            Variaveis.BolaFogo_Velocidade += 2;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if(Variaveis.BolaFogo_Nivel == 5)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if(Variaveis.BolaFogo_Nivel == 6)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Cooldown /= 1.25f; // um quarto
            Variaveis.BolaFogo_Velocidade += 2;
            Variaveis.BolaFogo_Nivel += 1;
        }
        else if(Variaveis.BolaFogo_Nivel > 6 && Variaveis.BolaFogo_Nivel < 10)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if (Variaveis.BolaFogo_Nivel == 10)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Cooldown /= 1.4f; 
            Variaveis.BolaFogo_Velocidade += 2;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if (Variaveis.BolaFogo_Nivel > 10 && Variaveis.BolaFogo_Nivel < 15)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if (Variaveis.BolaFogo_Nivel == 15)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Cooldown /= 1.25f; // um quarto
            Variaveis.BolaFogo_Velocidade += 2;
            Variaveis.BolaFogo_Nivel += 1;
        }

        else if (Variaveis.BolaFogo_Nivel > 15)
        {
            Variaveis.BolaFogo_DanoTiro += 4;
            Variaveis.BolaFogo_DanoLava += 4;
            Variaveis.BolaFogo_Velocidade += 2;
            Variaveis.BolaFogo_Cooldown /= 1.1f;
            Variaveis.BolaFogo_Nivel += 1;
        }

        Fechar();
    }

    void Fechar()
    {
        GanharVida.Life_Change(1);
        Time.timeScale = 1f;
        Janela.SetActive(false);
    }
}
