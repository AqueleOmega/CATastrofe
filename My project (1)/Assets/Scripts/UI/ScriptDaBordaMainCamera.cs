using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioBorda : MonoBehaviour
{
    [Header("Proporção Alvo do Jogo (Ex: 16 por 9)")]
    public float larguraAlvo = 16f;
    public float alturaAlvo = 9f;

    private Camera cam;
    private int ultimaLarguraTela;
    private int ultimaAlturaTela;

    void Start()
    {
        cam = GetComponent<Camera>();
        AtualizarViewport();
    }

    void Update()
    {
        // Só recalcula se o jogador redimensionar a janela ou mudar de monitor
        if (Screen.width != ultimaLarguraTela || Screen.height != ultimaAlturaTela)
        {
            AtualizarViewport();
        }
    }

    void AtualizarViewport()
    {
        ultimaLarguraTela = Screen.width;
        ultimaAlturaTela = Screen.height;

        float proporcaoAlvo = larguraAlvo / alturaAlvo;
        float proporcaoAtual = (float)Screen.width / Screen.height;
        float escalaAltura = proporcaoAtual / proporcaoAlvo;

        Rect rect = cam.rect;

        if (escalaAltura < 1.0f)
        {
            // Tela mais "alta" que o jogo (barras em cima e embaixo - Letterbox)
            rect.width = 1.0f;
            rect.height = escalaAltura;
            rect.x = 0;
            rect.y = (1.0f - escalaAltura) / 2.0f;
        }
        else
        {
            // Tela mais "larga" que o jogo, ex: Ultrawide (barras nas laterais - Pillarbox)
            float escalaLargura = 1.0f / escalaAltura;
            rect.width = escalaLargura;
            rect.height = 1.0f;
            rect.x = (1.0f - escalaLargura) / 2.0f;
            rect.y = 0;
        }

        cam.rect = rect;
    }
}
