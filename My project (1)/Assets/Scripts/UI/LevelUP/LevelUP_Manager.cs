using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelUP_Manager : MonoBehaviour
{
    public List<ArmasScriptableObjects> ItensDisponiveis = new List<ArmasScriptableObjects>(); //Linha mais complicada do codigo
    //resumidamente, existe um tipo de classe chamado Scriptable objects,onde vc cria objetos que tem data.
    //E isso � exatamente oq eu quero, ent�o n�o tem pq eu ecrever um monte de codigo se eu posso fazer isso em 5 cliques
    //Ent�o essa linha eu pego a Data dos itens disponiveis(que eu quero pro sorteio) e coloco em uma lista
    public GameObject Janela;
    [Header("Op��o01")]
    public GameObject Logo01;
    public TextMeshProUGUI Texto01;

    [Header("Op��o02")]
    public GameObject Logo02;
    public TextMeshProUGUI Texto02;

    [Header("Op��o03")]
    public GameObject Logo03;
    public TextMeshProUGUI Texto03;

    [Header("Scripts ")]
    public BolaFogo_Gatilho scriptFogo;


    int QuantiaEscolhida = 3;
    public GameObject Player;


    void Start()
    {
        //nada
    }


    public void AbrirMenu()
    {
        int[] numerossorteados = ItemRandom();
        
        foreach (int nunmero in numerossorteados) 
        {
            Debug.Log(nunmero);
        }
        
        Setup(numerossorteados);
        Janela.SetActive(true);
        Time.timeScale = 0f;
    }

    //isso aqui � s� pra escolher 3 numeros aleatorios para sortar qual item aparece quando upa de nivel, pode esconder
     int[] ItemRandom() // Erro
     {
        int[] numeros = new int[QuantiaEscolhida]; //cria um array com 3(ou+) espa�os

        for (int i = 0; i < QuantiaEscolhida; i++)
        {
            bool jaExiste = false;
            int novoNumero;
            while (jaExiste == false)
            {
                novoNumero = UnityEngine.Random.Range(1, ItensDisponiveis.Count + 1); // Sorteia de 1 a Quantia de itens disponiveis na lista

                //Olho os n�meros que j� foram sorteados para ver se o novo j� existe
                for (int j = 0; j < i; j++)
                {
                    if (numeros[j] == novoNumero)
                    {
                        break;
                    }
                }

                if (jaExiste == false)
                {
                    numeros[i] = novoNumero;
                    jaExiste = true;
                }
            }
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
/*
    public void PrimeiraOp��o()
    {
        ArmasScriptableObjects primeiro = ItensDisponiveis[0];

        if (primeiro.nome == "Bola De Fogo")
        {
            if (scriptFogo.isEnabled())
            {
                //buffa
            }
            else
            {
                scriptFogo.enabled = true;
            }
        }

        if (primeiro.nome == "Garras")
        {
            Debug.Log("67");
            Debug.Log("Garras");
        }

        if(primeiro.nome == "Magia")
        {
            Debug.Log("69");
        }

        Fechar();
    }
*/
    void Fechar()
    {
        Time.timeScale = 1f;
        Variaveis.levelup_xp = Mathf.CeilToInt(1.1f * Variaveis.levelup_xp);
        Janela.SetActive(false);
    }
}
