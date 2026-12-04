using UnityEngine;
using UnityEngine.Video;

public class SorteadorIMG : MonoBehaviour
{
    public GameObject Fundo;

    public VideoClip clip01;
    public VideoClip clip02;
    public VideoClip clip03;

    int x;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Oi");
        x = 3;
        x = Random.Range(1,4); // de 1 pra 3
        Debug.Log(x);
        if (x == 1)
        {
            Fundo.GetComponent<VideoPlayer>().clip = clip01;
            //fundo 1
        }

        if (x == 2)
        {
            Fundo.GetComponent<VideoPlayer>().clip = clip02;
            //fundo 2
        }

        if (x == 3)
        {
            Fundo.GetComponent<VideoPlayer>().clip = clip03;
            //fundo 3
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
