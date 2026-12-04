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

    [Header("Opção01")]
    public GameObject Logo01;
    public TextMeshProUGUI Texto01;

    [Header("Opcão02")]
    public GameObject Logo02;
    public TextMeshProUGUI Texto02;

    [Header("Opcão03")]
    public GameObject Logo03;
    public TextMeshProUGUI Texto03;

    [Header("Scripts")]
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

        Setup(numerossorteados);
        Janela.SetActive(true);
        Time.timeScale = 0f;
    }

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
    public void PrimeiraOpção()
    {
        ArmasScriptableObjects primeiro = ItensDisponiveis[0];

        if (primeiro.nome == "Bola De Fogo")
        {
            if (scriptFogo.isActiveAndEnabled)
            {
                Debug.Log("AUra");
            }
            else
            {
                scriptFogo.enabled = true;
                Debug.Log("Aura");
            }
        }

        if (primeiro.nome == "Garras")
        {
            Debug.Log("Garras");
        }

        if (primeiro.nome == "Magia")
        {
            Debug.Log("69");
        }

        Fechar();

    }

    public void SegundaOpção()
    {
        ArmasScriptableObjects segunda = ItensDisponiveis[1];

        if (segunda.nome == "Bola De Fogo")
        {
            if (scriptFogo.isActiveAndEnabled)
            {
                Debug.Log("AUra");
            }
            else
            {
                scriptFogo.enabled = true;
                Debug.Log("Aura");
            }
        }

        if (segunda.nome == "Garras")
        {
            Debug.Log("Garras");
        }

        if (segunda.nome == "Magia")
        {
            Debug.Log("69");
        }

        Fechar();
    }


    public void TerceiraOpção()
    {
        ArmasScriptableObjects terceira = ItensDisponiveis[2];

        if (terceira.nome == "Bola De Fogo")
        {
            if (scriptFogo.isActiveAndEnabled)
            {
                Debug.Log("Funcionou");
                Debug.Log("AUra");
            }
            else
            {
                scriptFogo.enabled = true;
                Debug.Log("Aura");
            }
        }

        if (terceira.nome == "Garras")
        {
            Debug.Log("67");
            Debug.Log("Garras");
        }

        if (terceira.nome == "Magia")
        {
            Debug.Log("69");
        }

        Fechar();
    }
    void Fechar()
    {
        Time.timeScale = 1f;
        Variaveis.levelup_xp = Mathf.CeilToInt(1.1f * Variaveis.levelup_xp);
        Janela.SetActive(false);
    }
}
