using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LevelUP_Manager : MonoBehaviour
{
    public List<ArmasScriptableObjects> ItensDisponiveis = new List<ArmasScriptableObjects>(); //Linha mais complicada do codigo
    //resumidamente, existe um tipo de classe chamado Scriptable objects,onde vc cria objetos que tem data.
    //E isso é exatamente oq eu quero, então não tem pq eu ecrever um monte de codigo se eu posso fazer isso em 5 cliques
    //Então essa linha eu pego a Data dos itens disponiveis(que eu quero pro sorteio) e coloco em uma lista

    public GameObject Janela;
    public GameObject Logo;
    public GameObject Player;
    public TextMeshProUGUI Texto;
    int QuantiaEscolhida = 3;


    void Start()
    {
        //nada
    }


    public void AbrirMenu()
    {
        int[] numerossorteados = ItemRandom();
        Setup(numerossorteados);
        Janela.SetActive(true);
    }

    //isso aqui é só pra escolher 3 numeros aleatorios para sortar qual item aparece quando upa de nivel, pode esconder
     int[] ItemRandom()
     {
        int[] numeros = new int[QuantiaEscolhida]; //cria um array com 3(ou+) espaços

        for (int i = 0; i < QuantiaEscolhida; i++)
        {
            int novoNumero;
            bool jaExiste;

            novoNumero = Random.Range(1, ItensDisponiveis.Count + 1); // Sorteia de 1 a Quantia de itens disponiveis na lista
            jaExiste = false;
            
            //Olho os números que já foram sorteados para ver se o novo já existe
            for (int j = 0; j < i; j++)
            {
                if (numeros[j] == novoNumero)
                {
                        jaExiste = true;
                        break;
                }
            }

            if (jaExiste == false)
            {
                numeros[i] = novoNumero;
            }

        }
        return numeros;
     }

     void Setup(int[] numeros)
     {
        ArmasScriptableObjects primeiro = ItensDisponiveis[0];
        Texto.text = primeiro.nome;

     }

    public void PrimeiraOpção()
    {
        Debug.Log("aqui11");
        // Procura o componente no Player pelo nome da classe (ex: "FireballAbility")
        var component = Player.GetComponent(ItensDisponiveis[0].NomeDoMetodo) as MonoBehaviour;
        Debug.Log("aqui111");
        component.enabled = true; //essa linha ta quebrando o codigo <------
        Debug.Log("aqui1");
        Janela.SetActive(false);
    }
}
