using UnityEngine;

[CreateAssetMenu(fileName = "Armas", menuName = "ScriptableObjects/ArmasScriptableObjects")]
public class ArmasScriptableObjects : ScriptableObject
{
    public string nome;
    public string resumo;
    public Texture2D imagem;

    public string NomeDoMetodo;
}
