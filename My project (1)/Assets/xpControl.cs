using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;



public class xpControl : MonoBehaviour
{

    List<GameObject> ListaXPAtraido = new List<GameObject>();
    List<Rigidbody2D> Listarb = new List<Rigidbody2D>();
    GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GameObject[] ListaXP = GameObject.FindGameObjectsWithTag("XP");
        NativeArray<Vector2> valores =
            new NativeArray<Vector2>(ListaXPAtraido.Count, Allocator.TempJob);

        for (int i = 0; i < ListaXPAtraido.Count; i++)
        {
            valores[i] = ListaXPAtraido[i].transform.position;
        }


        movimentojob job = new movimentojob
        {
            XPPos = valores,
            PlayerPos = player.transform.position

        };



        JobHandle handle = job.Schedule(ListaXPAtraido.Count, 64);

        handle.Complete();

        for (int i = 0; i < valores.Length; i++)
        {
            ListaXPAtraido[i].GetComponent<Rigidbody2D>().linearVelocity = valores[i] * Variaveis.velocidade_xp;
        }

        valores.Dispose();

    }

    public void add_XP(GameObject xp)
    {
        if (!ListaXPAtraido.Contains(xp)) {
            ListaXPAtraido.Add(xp);
            Listarb.Add(xp.GetComponent<Rigidbody2D>());

        }
       

    }
    public void rem_XP(GameObject xp)
    {
        if (ListaXPAtraido.Contains(xp))
        {
            ListaXPAtraido.Remove(xp);
            Listarb.Remove(xp.GetComponent<Rigidbody2D>());
        }
            
    }


}

[BurstCompile]
public struct movimentojob : IJobParallelFor
{
    public NativeArray<Vector2> XPPos;
    public Vector2 PlayerPos;

    public void Execute(int index)
    {
        Vector2 vector_dist = PlayerPos - XPPos[index];
        Vector2 dist_norm = vector_dist.normalized;
        XPPos[index] = dist_norm;
    }
}
