using UnityEditor;
using UnityEngine;

public static class Variaveis 
{

    //variaveis jogador
    public static int level = 0;
    public static float levelup_xp = 10;
    public static float xp = 0;
    public static float vida = 10;
    public static float vida_max = 10;
    public static float velocidade_player = 5;
    public static float tempo_popup_dano_na_tela = 0.8f;

    //bala inicial
    public static float Bala_Nivel = 1; //add
    public static float velocidade_bala = 6;
    public static float cooldown_bala = 1.5f; //1.5f
    public static int dano_player = 8; //8

    //Bola de Fogo
    public static float BolaFogo_Nivel = 0; //add
    public static float BolaFogo_Velocidade = 6;
    public static float BolaFogo_Cooldown = 4;
    public static int BolaFogo_DanoTiro = 10;
    public static int BolaFogo_DanoLava = 38; //divide por 100 quando é aplicado (ex: 38 vira 0.38 por tick)
    public static float BolaFogo_LavaTempo = 3;

    //Garras
    public static float Garras_velocidade = 6;
    public static float Garras_cooldown = 1.6f;
    public static int Garras_dano= 8;
    public static float Garras_alcance = 2;

    //variaveis UI
    public static float segundos = 1;
    public static int minutos = 0;
    public static float acel_tempo = 1;

    //variaveis inimigo global
    public static int inimigos_maximos = 10;
    public static int inimigos_atuais = 0;
    public static float cooldowninimigos = 1.5f;
    public static float distancia_inimigos = 20;

    //variaveis inimigo1
    public static float dano_inimigo1 = 4;
    public static float xp_inimigo1 = 5;
    public static float vida_max_inimigo1 = 8;
    public static float velocidade_inimigo1 = 3;

    //variaveis inimigo2
    public static float dano_inimigo2 = 10;
    public static float xp_inimigo2 = 5;
    public static float vida_max_inimigo2 = 20; //17
    public static float velocidade_inimigo2 = 2f;

    //variaveis inimigo3
    public static float dano_inimigo3 = 17;
    public static float xp_inimigo3 = 5;
    public static float vida_max_inimigo3 = 80; //40
    public static float velocidade_inimigo3 = 2f;

    //variaveis slime rei
    public static float slimeReiVidaMaxima = 1000000;
    public static float slimeReiDano = 50;
    public static float slimeReiVelocidade = 5f;

    //variaveis slime
    public static float slimeVidaMaxima = 300;
    public static float slimeDano = 20;
    public static float slimeVelocidade = 4f;

    //variaveis artefatos
    public static bool ArtefatoEstrela = false;

    //variaveis XP
    public static float orbe_1 = 3;
    public static float orbe_2 = 25;
    public static float orbe_3 = 45;
    public static float velocidade_xp = 6;
    public static float tamanho_coletor_xp = 3;


}
   
