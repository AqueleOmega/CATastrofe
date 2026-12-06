using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MouseToController : MonoBehaviour
{
    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    public void Selecionar()
    {
        // Faz o EventSystem selecionar este botão ao passar o mouse
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
}
