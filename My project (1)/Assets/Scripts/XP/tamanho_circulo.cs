using UnityEngine;

public class tamanho_circulo : MonoBehaviour
{
    void Start()
    {
        transform.localScale = new Vector3(Variaveis.tamanho_coletor_xp, Variaveis.tamanho_coletor_xp, Variaveis.tamanho_coletor_xp);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("XP"))
        {
            collision.GetComponent<IrAtePlayer>().enabled = true;
        }
        if (collision.CompareTag("XP2"))
        {
            collision.GetComponent<IrAtePlayer>().enabled = true;
        }
        if (collision.CompareTag("XP3"))
        {
            collision.GetComponent<IrAtePlayer>().enabled = true;
        }
    }
    public static void Mudar_Alcance_XP(float tamanho)
    {
        GameObject Circulo = GameObject.FindGameObjectWithTag("XP_Circle");
        Circulo.transform.localScale = new Vector3(tamanho,tamanho,tamanho);
    }
}
