using UnityEngine;

public class nivel : MonoBehaviour
{
    public static void ChecarNivel(Vector3 Position, GameObject prefab, GameObject LevelUpWindow, AudioSource audioSource, AudioClip levelup)
    {
        while (Variaveis.xp >= Variaveis.levelup_xp)
        {
            Variaveis.xp -= Variaveis.levelup_xp;
            Variaveis.level++;

            Dano_PopUp.CreateLevel(Position, prefab);

            audioSource.PlayOneShot(levelup);

            LevelUP_Manager gerenciador = LevelUpWindow.GetComponent<LevelUP_Manager>();
            gerenciador.AbrirMenu();

            /*
             
            GanharVida.Life_Change(1);
            Variaveis.dano_player +=  1;

            Variaveis.cooldown_bala = Variaveis.cooldown_bala / 1.05f;

            Variaveis.BolaFogo_Cooldown = Variaveis.BolaFogo_Cooldown / 1.05f;

            Variaveis.tamanho_coletor_xp *= 1.02f;

            Variaveis.levelup_xp = Mathf.CeilToInt(1.1f * Variaveis.levelup_xp);

            tamanho_circulo.Mudar_Alcance_XP(Variaveis.tamanho_coletor_xp); */


        }
    }
}


