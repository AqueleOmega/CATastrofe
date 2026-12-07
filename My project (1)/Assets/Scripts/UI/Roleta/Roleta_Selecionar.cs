using UnityEngine;
using UnityEngine.EventSystems;

public class Roleta_Selecionar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
