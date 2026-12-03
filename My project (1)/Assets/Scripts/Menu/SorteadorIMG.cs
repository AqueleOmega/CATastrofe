using UnityEngine;

public class SorteadorIMG : MonoBehaviour
{
    public GameObject Fundo;
    int x;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        x = Random.Range(1,4); // de 1 pra 3
        if (x == 1)
        {
            Fundo.GetComponent<Image>().sprite = Terceiro.imagem;
            //fundo 1
        }

        if (x == 2)
        {
            //fundo 2
        }

        if (x == 3)
        {
            //fundo 3
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
