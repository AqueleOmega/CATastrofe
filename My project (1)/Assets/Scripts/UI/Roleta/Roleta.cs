using UnityEngine;
using System.Collections;
using TMPro;

public class Roleta : MonoBehaviour
{
    public float RotatatePower = 1200f;
    public float StopPower = 600f;
    public GameObject painelRoleta;
    public GameObject tmesh;

    private TextMeshProUGUI textmesh;
    private float velocidadeAtual = 0f;
    private bool emRotacao = false;
    private float tempoParado = 0f;

    public AudioSource audioSource;
    public AudioSource audioSource01;
    public AudioSource audioSourceMusicaOG;
    public AudioClip Ganhar;
    public AudioClip Girando;

    private void Awake()
    {
        // Pega o componente de texto de UI (Canvas) uma única vez
        if (tmesh != null)
        {
            textmesh = tmesh.GetComponent<TextMeshProUGUI>();
            tmesh.SetActive(false);
        }
    }

    private void OnEnable()
    {
        audioSource01.mute = false;
        audioSourceMusicaOG.mute = true;

        if (tmesh != null)
        {
            tmesh.SetActive(false);
        }
    }

    private void Update()
    {
        if (velocidadeAtual > 0f)
        {
            transform.Rotate(0f, 0f, velocidadeAtual * Time.unscaledDeltaTime);
            velocidadeAtual -= StopPower * Time.unscaledDeltaTime;
            if (velocidadeAtual < 0f)
            {
                velocidadeAtual = 0f;
            }
        }
        else if (emRotacao)
        {
            tempoParado += Time.unscaledDeltaTime;
            if (tempoParado >= 0.5f)
            {
                GetReward();
                emRotacao = false;
                tempoParado = 0f;
                StartCoroutine(FecharRoleta());
            }
        }

        if (emRotacao)
        {
            audioSource.PlayOneShot(Girando);
        }
    }

    public void rotate()
    {
        if (!emRotacao)
        {
            if (tmesh != null) tmesh.SetActive(false);
            velocidadeAtual = RotatatePower + Random.Range(0f, 1500f);
            emRotacao = true;
        }
    }
    private IEnumerator FecharRoleta()
    {
        audioSource.Stop();

        // Espera 2 segundos para o jogador ler o que ganhou
        yield return new WaitForSecondsRealtime(2f);

        if (tmesh != null)
        {
            tmesh.SetActive(false);
        }
        Time.timeScale = 1f;
        LigarMusicaPrincipal();
        if (painelRoleta != null)
        {
            audioSource01.mute = true;
            painelRoleta.SetActive(false);
            StartCoroutine(XP());
        }
    }

    IEnumerator XP()
    {
        float tamanhoOG = Variaveis.tamanho_coletor_xp;
        tamanho_circulo.Mudar_Alcance_XP(10000);
        Variaveis.velocidade_xp *= 3;
        yield return new WaitForSeconds(1);
        Variaveis.velocidade_xp /= 3;
        tamanho_circulo.Mudar_Alcance_XP(tamanhoOG);
    }
    private void LigarMusicaPrincipal()
    {
        if (audioSourceMusicaOG != null)
        {
            audioSourceMusicaOG.gameObject.SetActive(true);
            audioSourceMusicaOG.mute = false;

            if (!audioSourceMusicaOG.isPlaying)
            {
                audioSourceMusicaOG.Play();
            }
        }
    }

    public void GetReward()
    {
        float rot = transform.localEulerAngles.z % 360f;
        if (rot < 0f) rot += 360f;
        if (rot > 22f && rot <= 67f) { Win(200); }
        else if (rot > 67f && rot <= 112f) { Win(300); }
        else if (rot > 112f && rot <= 157f) { Win(400); }
        else if (rot > 157f && rot <= 202f) { Win(500); }
        else if (rot > 202f && rot <= 247f) { Win(600); }
        else if (rot > 247f && rot <= 292f) { Win(700); }
        else if (rot > 292f && rot <= 337f) { Win(800); }
        else { Win(100); }
    }

    public void Win(int Score)
    {
        audioSource.PlayOneShot(Ganhar);

        if (tmesh != null)
        {
            tmesh.SetActive(true);
        }

        switch (Score)
        {
            case 100:
                Variaveis.cooldown_bala += 0.5f;
                if (textmesh != null) textmesh.text = "Azar! Cooldown da bala aumentou";
                break;

            case 200:
                Variaveis.vida += 5;
                if (textmesh != null) textmesh.text = "Sorte! Você ganhou Vida!";
                break;

            case 300:
                Variaveis.dano_inimigo1 += 2;
                Variaveis.dano_inimigo2 += 2;
                Variaveis.dano_inimigo3 += 2;
                if (textmesh != null) textmesh.text = "Cuidado! Inimigos ganharam Dano!";
                break;

            case 400:
                Variaveis.vida_max_inimigo1 += 2;
                Variaveis.vida_max_inimigo2 += 2;
                Variaveis.vida_max_inimigo3 += 2;
                if (textmesh != null) textmesh.text = "Inimigos ficaram mais resistentes!";
                break;

            case 500:
                Variaveis.vida -= 5;
                if (textmesh != null) textmesh.text = "Armadilha! Você perdeu Vida!";
                break;

            case 600:
                Variaveis.dano_player += 5;
                if (textmesh != null) textmesh.text = "Poder! Seu dano aumentou!";
                break;

            case 700:
                Variaveis.velocidade_player += 0.5f;
                if (textmesh != null) textmesh.text = "Agilidade! Sua velocidade aumentou!";
                break;

            case 800:
                Variaveis.velocidade_player -= 0.2f;
                if (textmesh != null) textmesh.text = "Lentidão! Sua velocidade diminuiu!";
                break;
        }
    }
}
