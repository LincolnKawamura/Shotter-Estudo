using UnityEngine;
using TMPro;

public class MovimentoNave : MonoBehaviour
{
    #region VARIÁVEIS DE CONFIGURAÇÃO

    [Header("Movimentação")]
    [Tooltip("Velocidade lateral da nave.")]
    public float Velocidade = 10f;
    [Tooltip("O ponto máximo que a nave pode ir para os lados.")]
    public float limiteHorizontal = 8f;

    [Header("Combate")]
    public GameObject prefabLaser;
    public Transform pontoDisparo;
    [Space(5)] // Cria um pequeno respiro no Inspector
    public float intervaloTiro = 0.2f;
    private float tempoProximoTiro = 0f;

    [Header("Sistema de Vida & UI")]
    public int vidaJogador = 3;
    public TextMeshProUGUI textoVidas;

    [Header("Organização da Hierarchy")]
    public Transform containerLaser;

    #endregion

    #region MÉTODOS NATIVOS (Start/Update)

    void Start()
    {
        AtualizarTextoVida();
    }

    void Update()
    {
        // O Update agora é apenas um "índice". 
        // Ele diz O QUE o código faz, mas não COMO faz.
        ProcessarMovimento();
        ProcessarTiro();
    }

    #endregion

    #region LÓGICA DE MOVIMENTAÇÃO

    void ProcessarMovimento()
    {
        float moverHorizontal = Input.GetAxisRaw("Horizontal");
        Vector3 movimento = new Vector3(moverHorizontal, 0f, 0f) * Velocidade * Time.deltaTime;
        transform.Translate(movimento);

        AplicarLimitesDeTela();
    }

    void AplicarLimitesDeTela()
    {
        float posicaoXClamped = Mathf.Clamp(transform.position.x, -limiteHorizontal, limiteHorizontal);
        transform.position = new Vector3(posicaoXClamped, transform.position.y, transform.position.z);
    }

    #endregion

    #region LÓGICA DE COMBATE

    void ProcessarTiro()
    {
        if (Input.GetButton("Fire1") && Time.time >= tempoProximoTiro)
        {
            Atirar();
            tempoProximoTiro = Time.time + intervaloTiro;
        }
    }

    void Atirar()
    {
        if (containerLaser != null)
        {
            Instantiate(prefabLaser, pontoDisparo.position, pontoDisparo.rotation, containerLaser);
        }
        else
        {
            Instantiate(prefabLaser, pontoDisparo.position, pontoDisparo.rotation);
        }
    }

    #endregion

    #region SISTEMA DE DANO E INTERFACE

    public void ReceberDano()
    {
        vidaJogador--;
        AtualizarTextoVida();

        if (vidaJogador <= 0)
        {
            Morrer();
        }
    }

    void AtualizarTextoVida()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidaJogador.ToString();
        }
    }

    void Morrer()
    {
        // Primeiro: Avisamos o gerente para mostrar a tela
        if (GameManager.instance != null)
        {
            GameManager.instance.FinalizarJogo();
        }

        // Segundo: Destruímos a nave
        Destroy(gameObject);
    }

    #endregion
}