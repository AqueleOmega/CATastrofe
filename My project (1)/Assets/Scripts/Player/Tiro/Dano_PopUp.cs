using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem.Controls;

public class Dano_PopUp : MonoBehaviour
{

    public static void Create (Vector3 position, float Damage, GameObject pf_dano)
    {
        if (Damage < 4)
        {
            int Sorteio = Random.Range(1, 5);
            if (Sorteio == 4)
            {
                GameObject popup_danoTransform = Instantiate(pf_dano, Vector3.zero, Quaternion.identity);
                popup_danoTransform.transform.position = position;
                Dano_PopUp dano_script = popup_danoTransform.GetComponent<Dano_PopUp>();
                TextMeshPro textmesh = popup_danoTransform.GetComponent<TextMeshPro>();
                dano_script.Setup(Damage * 4, textmesh);
                dano_script.StartCoroutine(dano_script.Animacao(popup_danoTransform));
            }
        }
        else
        {
            GameObject popup_danoTransform = Instantiate(pf_dano, Vector3.zero, Quaternion.identity);
            popup_danoTransform.transform.position = position;
            Dano_PopUp dano_script = popup_danoTransform.GetComponent<Dano_PopUp>();
            TextMeshPro textmesh = popup_danoTransform.GetComponent<TextMeshPro>();
            dano_script.Setup(Damage, textmesh);
            dano_script.StartCoroutine(dano_script.Animacao(popup_danoTransform));
        }
    }

    public static void CreateLevel(Vector3 position, GameObject pf_dano)
    {
        GameObject popup_danoTransform = Instantiate(pf_dano, Vector3.zero, Quaternion.identity);
        popup_danoTransform.transform.position = position;
        Dano_PopUp dano_script = popup_danoTransform.GetComponent<Dano_PopUp>();
        TextMeshPro textmesh = popup_danoTransform.GetComponent<TextMeshPro>();
        dano_script.SetupString("LEVEL UP!", textmesh);
        Debug.Log("Subiu de nivel1");
        dano_script.StartCoroutine(dano_script.AnimacaoXP(popup_danoTransform));
    }


    public void Setup(float Damage, TextMeshPro textMesh)
    {
        textMesh.SetText(Damage.ToString());
    }

    public void SetupString(string Texto, TextMeshPro textMesh)
    {
        textMesh.SetText(Texto);
    }

    IEnumerator Animacao(GameObject numero)
    {
        float tempo = 0;
        float variaçãox = Random.Range(-0.03f, 0.03f);
        while (tempo < Variaveis.tempo_popup_dano_na_tela) //0.5 segundos
        {
            yield return new WaitForFixedUpdate();
            numero.transform.position += new Vector3(variaçãox, 0.06f);
            variaçãox *= 0.99f;
            tempo += Time.deltaTime;
        }
        Destroy(numero);
    }

    IEnumerator AnimacaoXP(GameObject numero)
    {
        float tempo = 0;
        float variaçãox = Random.Range(-0.03f, 0.03f);
        while (tempo < 1f) //0.5 segundos
        {
            yield return new WaitForFixedUpdate();
            numero.transform.position += new Vector3(variaçãox, 0.06f);
            variaçãox *= 0.99f;
            tempo += Time.deltaTime;
        }
        Destroy(numero);
    }
}
