using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SelecionarUiEvento : MonoBehaviour
{
    //Peguei esse codigo de um tutorial do youtube mas n parece ser tão dificil de entender.

    [Header("Setup")]
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private Selectable elementToSelect;//o tipo 'Selectable' é uma 'class in UnityEngine.UI', na documentação fala 'Simple selectable object - derived from to create a selectable control.'
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void JumpToElement()
    {
        eventSystem.SetSelectedGameObject(elementToSelect.gameObject);
    }
}
