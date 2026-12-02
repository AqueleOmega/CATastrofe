using UnityEngine;
using System.Collections;

public class BolaFogo_Lava : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Morte());
    }

    IEnumerator Morte()
    {
        yield return new WaitForSeconds(Variaveis.BolaFogo_LavaTempo);
        Destroy(gameObject);
    }
}
