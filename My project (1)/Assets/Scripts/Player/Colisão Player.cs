using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class ColisãoPlayer : MonoBehaviour
{
    public Bau_Mestre scriptBau;

    public GameObject prefabLevelUp;

    public GameObject LevelUpWindow;

    public AudioSource audioSource;

    public AudioClip Bau;

    public AudioClip levelUp;

    public AudioClip cura;

    void Update()
    {
        if (Variaveis.vida < 0)
        {
            Morte();
        }
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Variaveis.vida -= Variaveis.dano_inimigo1 / 100;
        }

        //xps
        if (collision.gameObject.CompareTag("XP"))
        {
            collision.gameObject.GetComponent<IrAtePlayer>().enabled = true;
            Variaveis.xp += Variaveis.orbe_1;
            nivel.ChecarNivel(transform.position, prefabLevelUp, LevelUpWindow, audioSource, levelUp);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("XP2"))
        {
            collision.gameObject.GetComponent<IrAtePlayer>().enabled = true;
            Variaveis.xp += Variaveis.orbe_2;
            nivel.ChecarNivel(transform.position, prefabLevelUp, LevelUpWindow, audioSource, levelUp);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("XP3"))
        {
            collision.gameObject.GetComponent<IrAtePlayer>().enabled = true;
            Variaveis.xp += Variaveis.orbe_3;
            nivel.ChecarNivel(transform.position, prefabLevelUp, LevelUpWindow, audioSource, levelUp);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Cura"))
        {
            audioSource.PlayOneShot(cura);
            GanharVida.Life_Change(4);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Bau"))
        {
            audioSource.PlayOneShot(Bau);

            scriptBau.AbrirBau();

            Destroy(collision.gameObject);
        }
    }
    void Morte()
    {
        SceneManager.LoadScene("Morte");
    }
}