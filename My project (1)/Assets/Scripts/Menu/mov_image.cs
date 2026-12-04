using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Menu_FundoMexer : MonoBehaviour
{
    [SerializeField] private List<GameObject> Objetos = new List<GameObject>();
    private Vector3 MousePos;
    Vector2 imagemPosInicial;
    [SerializeField] private float multBalanço;

    void Start()
    {
        foreach (GameObject objeto in Objetos)
        {
            imagemPosInicial = objeto.transform.position;
        }
    }

    void FixedUpdate()
    {
        //X = 0 a 1920, Y = 0 a 1080
        foreach (GameObject objeto in Objetos)
        {
            MousePos = Input.mousePosition;
            Vector2 ScalePos = new Vector2((MousePos.x - 960) / -multBalanço, (MousePos.y - 540) / -multBalanço); //se tem alguma duvida fala comigo (jeony)
            objeto.transform.position = new Vector3(imagemPosInicial.x + ScalePos.x, imagemPosInicial.y + ScalePos.y);
        }
    }
}