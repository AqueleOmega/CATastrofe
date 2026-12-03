using UnityEngine;
using System.Collections;
using TMPro;

public class Roleta : MonoBehaviour
{
    public float RotatatePower = 1200f;
    public float StopPower = 600f;
    public GameObject painelRoleta;
    public GameObject tmesh;

    private float velocidadeAtual = 0f;
    private bool emRotacao = false;
    private float tempoParado = 0f;

    private void Update()
    {
        if (velocidadeAtual > 0f)
        {
            transform.Rotate(0f, 0f, velocidadeAtual * Time.unscaledDeltaTime);
            velocidadeAtual -= StopPower * Time.unscaledDeltaTime;

            if (velocidadeAtual < 0f)
            {
                velocidadeAtual = 0f;
            }
        }
        else if (emRotacao)
        {
            tempoParado += Time.unscaledDeltaTime;

            if (tempoParado >= 0.5f)
            {
                GetReward();
                emRotacao = false;
                tempoParado = 0f;
                StartCoroutine(FecharRoleta());
            }
        }
    }

    public void rotate()
    {
        if (!emRotacao)
        {
            // Aumentamos a variação aleatória
            velocidadeAtual = RotatatePower + Random.Range(0f, 1500f);
            emRotacao = true;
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
        // Usa localEulerAngles e garante um valor limpo entre 0 e 360
        float rot = transform.localEulerAngles.z % 360f;
        if (rot < 0f) rot += 360f;

        if (rot > 22f && rot <= 67f) { Win(200); }
        else if (rot > 67f && rot <= 112f) { Win(300); }
        else if (rot > 112f && rot <= 157f) { Win(400); }
        else if (rot > 157f && rot <= 202f) { Win(500); }
        else if (rot > 202f && rot <= 247f) { Win(600); }
        else if (rot > 247f && rot <= 292f) { Win(700); }
        else if (rot > 292f && rot <= 337f) { Win(800); }
        else { Win(100); }
    }

    public void Win(int Score)
    {
        TextMeshPro textmesh = tmesh.GetComponent<TextMeshPro>();
        switch (Score)
        {
            case 100:
                Variaveis.cooldown_bala += 0.5f;
                Debug.Log("mais cooldown bala 100");
                Debug.Log(Variaveis.cooldown_bala);
                textmesh.SetText(100.ToString());

                break;
            case 200:
                Variaveis.vida += 5;
                Debug.Log("mais vida 200");
                Debug.Log(Variaveis.vida);
                textmesh.SetText(200.ToString());

                break;
            case 300:
                Variaveis.dano_inimigo1 += 2;
                Variaveis.dano_inimigo2 += 2;
                Variaveis.dano_inimigo3 += 2;
                Debug.Log("mais dano inimigo 300");
                Debug.Log(Variaveis.dano_inimigo1);
                Debug.Log(Variaveis.dano_inimigo2);
                Debug.Log(Variaveis.dano_inimigo3);
                textmesh.SetText(300.ToString());

                break;
            case 400:
                Variaveis.vida_max_inimigo1 += 2;
                Variaveis.vida_max_inimigo2 += 2;
                Variaveis.vida_max_inimigo3 += 2;
                Debug.Log("mais vida inimigo 400");
                Debug.Log(Variaveis.vida_max_inimigo1);
                Debug.Log(Variaveis.vida_max_inimigo2);
                Debug.Log(Variaveis.vida_max_inimigo3);
                textmesh.SetText(400.ToString());

                break;
            case 500:
                Variaveis.vida -= 5;
                Debug.Log("tomou dano 500");
                Debug.Log(Variaveis.vida);
                textmesh.SetText(500.ToString());

                break;
            case 600:
                Variaveis.dano_player += 5;
                Debug.Log("dano mais 5 600");
                Debug.Log(Variaveis.dano_player);
                textmesh.SetText(600.ToString());

                break;
            case 700:
                Variaveis.velocidade_player += 0.5f;
                Debug.Log("velocidade mais 2 700");
                Debug.Log(Variaveis.velocidade_player);
                textmesh.SetText(700.ToString());

                break;
            case 800:
                Variaveis.velocidade_player -= 2;
                Debug.Log("velocidade menos 2 800");
                Debug.Log(Variaveis.velocidade_player);
                textmesh.SetText(800.ToString());

                break;
        }
    }
}
