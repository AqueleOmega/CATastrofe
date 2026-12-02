using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Rendering;

public class Roleta : MonoBehaviour
{
    public float RotatatePower = 1000f;
    public float StopPower = 300f;
    public GameObject painelRoleta;

    private float velocidadeAtual = 0f;
    private int inRotate = 0;
    private float t = 0f;

    private Rigidbody2D rbody;

    private void Update()
    {
        if (velocidadeAtual > 0)
        {
            transform.Rotate(0f, 0f, velocidadeAtual * Time.unscaledDeltaTime);
            velocidadeAtual -= StopPower * Time.unscaledDeltaTime;
            velocidadeAtual = Mathf.Clamp(velocidadeAtual, 0f, 1440f);
        }

        if (velocidadeAtual == 0 && inRotate == 1)
        {
            t += Time.unscaledDeltaTime;
            if (t >= 0.5f)
            {
                GetReward();
                inRotate = 0;
                t = 0;
                StartCoroutine(FecharRoleta());
            }
        }
    }
    public void rotate()
    {
        if (inRotate == 0)
        {
            velocidadeAtual = RotatatePower + Random.Range(0f, 350f);
            inRotate = 1;
        }
    }
    private IEnumerator FecharRoleta()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        Time.timeScale = 1f;

        if (painelRoleta != null)
        {
            painelRoleta.SetActive(false);
        }
    }
    public void GetReward()
    {
        float rot = transform.eulerAngles.z;

        if (rot > 22f && rot <= 67f)
        {
            Win(200);
        }
        else if (rot > 67f && rot <= 112f)
        {
            Win(300);
        }
        else if (rot > 112f && rot <= 157f)
        {
            Win(400);
        }
        else if (rot > 157f && rot <= 202f)
        {
            Win(500);
        }
        else if (rot > 202f && rot <= 247f)
        {
            Win(600);
        }
        else if (rot > 247f && rot <= 292f)
        {
            Win(700);
        }
        else if (rot > 292f && rot <= 337f)
        {
            Win(800);
        }
        else
        {
            Win(100);
        }
    }

    public void Win(int Score)
    {
        switch (Score)
        {
            case 100:
                Variaveis.cooldown_bala -= 0.5f;
                Debug.Log("menos speed bala");
                break;

            case 200:
                Variaveis.vida += 5;
                Debug.Log("Cura");
                break;

            case 300:
                Variaveis.dano_inimigo1 += 2;
                Variaveis.dano_inimigo2 += 2;
                Variaveis.dano_inimigo3 += 2;
                Debug.Log("Dano inimigos");
                break;

            case 400:
                Variaveis.vida_max_inimigo1 += 2;
                Variaveis.vida_max_inimigo2 += 2;
                Variaveis.vida_max_inimigo3 += 2;
                Debug.Log("Vida inimigo");
                break;

            case 500:
                Variaveis.vida -= 5;
                Debug.Log("dano tomado");
                break;

            case 600:
                Variaveis.dano_player += 5;
                Debug.Log("Dano aumentado");
                break;

            case 700:
                Variaveis.velocidade_player -= 2;
                Debug.Log("velocidade menos");
                break;

            case 800:
                Variaveis.velocidade_player += 5;
                Debug.Log("velocidade aumentada");
                break;
        }
    }
}