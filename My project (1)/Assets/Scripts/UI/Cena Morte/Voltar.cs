using UnityEngine;
using UnityEngine.SceneManagement;

public class Voltar : MonoBehaviour
{
    public void Jogo()
    {
        Reset();
        SceneManager.LoadScene(1);

    }

    public void Menu()
    {
        Reset();
        SceneManager.LoadScene(0);
    }

    void Reset() //TODA VARIAVEL NOVA COLOCAR AQUI
    {
        //variaveis jogador
        Variaveis.level = 0;
        Variaveis.levelup_xp = 10;
        Variaveis.xp = 0;
        Variaveis.vida = 10;
        Variaveis.vida_max = 10;
        Variaveis.velocidade_player = 5;
        Variaveis.tempo_popup_dano_na_tela = 0.8f;

        //bala inicial
        Variaveis.velocidade_bala = 6;
        Variaveis.cooldown_bala = 1.5f;
        Variaveis.dano_player = 8;
        Variaveis.Bala_Nivel = 1;

        //Bola de Fogo
        Variaveis.BolaFogo_Velocidade = 6;
        Variaveis.BolaFogo_Cooldown = 4;
        Variaveis.BolaFogo_DanoTiro = 10;
        Variaveis.BolaFogo_DanoLava = 38; //divide por 100 quando é aplicado (ex: 38 vira 0.38 por tick)
        Variaveis.BolaFogo_LavaTempo = 3;
        Variaveis.BolaFogo_Nivel = 0;

        //variaveis UI
        Variaveis.segundos = 0;
        Variaveis.minutos = 0;
        Variaveis.acel_tempo = 1;

        //variaveis inimigo global
        Variaveis.inimigos_maximos = 10;
        Variaveis.inimigos_atuais = 0;
        Variaveis.cooldowninimigos = 1.5f;
        Variaveis.distancia_inimigos = 20;

        //variaveis inimigo1
        Variaveis.dano_inimigo1 = 4;
        Variaveis.xp_inimigo1 = 5;
        Variaveis.vida_max_inimigo1 = 8;
        Variaveis.velocidade_inimigo1 = 3;

        //variaveis inimigo2
        Variaveis.dano_inimigo2 = 10;
        Variaveis.xp_inimigo2 = 5;
        Variaveis.vida_max_inimigo2 = 17;
        Variaveis.velocidade_inimigo2 = 2f;

        //variaveis inimigo3
        Variaveis.dano_inimigo3 = 17;
        Variaveis.xp_inimigo3 = 5;
        Variaveis.vida_max_inimigo3 = 40;
        Variaveis.velocidade_inimigo3 = 2f;

        //variaveis XP
        Variaveis.orbe_1 = 3;
        Variaveis.orbe_2 = 25;
        Variaveis.orbe_3 = 45;
        Variaveis.velocidade_xp = 6;
        Variaveis.tamanho_coletor_xp = 3;

        //variaveis artefatos
        Variaveis.ArtefatoEstrela = false;
}
}
