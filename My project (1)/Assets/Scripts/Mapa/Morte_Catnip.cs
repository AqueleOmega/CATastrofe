
using System.Collections;
using UnityEngine;

public class Morte_Catnip : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Morte());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator Morte()
    {
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
        
    }
}
