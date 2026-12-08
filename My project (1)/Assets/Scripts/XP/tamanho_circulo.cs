using UnityEngine;

public class tamanho_circulo : MonoBehaviour
{


    public xpControl XPControl;


    void Start()
    {
        transform.localScale = new Vector3(Variaveis.tamanho_coletor_xp, Variaveis.tamanho_coletor_xp, Variaveis.tamanho_coletor_xp);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("XP"))
        {
            Debug.Log("entrou");
            XPControl.add_XP(col.gameObject);
        }
    }
    public static void Mudar_Alcance_XP(float tamanho)
    {
        GameObject Circulo = GameObject.FindGameObjectWithTag("XP_Circle");
        Circulo.transform.localScale = new Vector3(tamanho,tamanho,tamanho);
    }
}
