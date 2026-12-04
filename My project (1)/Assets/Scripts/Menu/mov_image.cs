using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Menu_FundoMexer : MonoBehaviour
{
    [SerializeField] private List<GameObject> Objetos = new List<GameObject>();
    [SerializeField] private float multBalanço = 20f;

    private List<Vector3> posicoesIniciais = new List<Vector3>();

    void Start()
    {
        foreach (GameObject objeto in Objetos)
        {
            if (objeto != null)
            {
                posicoesIniciais.Add(objeto.transform.position);
            }
        }
    }

    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        Vector2 scalePos = new Vector2(
            (mousePos.x - 960f) / -multBalanço,
            (mousePos.y - 540f) / -multBalanço
        );

        for (int i = 0; i < Objetos.Count; i++)
        {
            if (Objetos[i] != null)
            {
                Objetos[i].transform.position = new Vector3(
                    posicoesIniciais[i].x + scalePos.x,
                    posicoesIniciais[i].y + scalePos.y,
                    posicoesIniciais[i].z
                );
            }
        }
    }
}
