using UnityEngine;
using Unity.Cinemachine;

public class CameraSeguidora : MonoBehaviour
{
    public CinemachineCamera vcam;
    public Transform alvoJogador; // Arraste o Jogador para cá no Inspector!

    [Header("Configurações de Rotação (Y)")]
    public float intensidadeRotacao = 5f;
    public float suavidadeRotacao = 3f;

    [Header("Configurações de Posição (X)")]
    // --- MUDANÇA AQUI ---
    public float fatorMovimentoX = 0.25f; // Mantemos o 1/4 (0.25f)
    // --------------------
    public float suavidadePosicaoX = 5f;

    private float rotacaoInicialY;

    void Start()
    {
        if (vcam != null)
        {
            rotacaoInicialY = vcam.transform.rotation.eulerAngles.y;
        }
    }

    void Update()
    {
        if (vcam == null || alvoJogador == null) return;

        // --- 1. ROTAÇÃO NO EIXO Y (Baseada no Input) ---
        float movimentoInput = Input.GetAxisRaw("Horizontal");
        float anguloAlvoY = rotacaoInicialY + (movimentoInput * intensidadeRotacao);

        Quaternion rotacaoAlvo = Quaternion.Euler(vcam.transform.rotation.eulerAngles.x, anguloAlvoY, 0f);
        vcam.transform.rotation = Quaternion.Lerp(vcam.transform.rotation, rotacaoAlvo, suavidadeRotacao * Time.deltaTime);

        // --- 2. MOVIMENTO NO EIXO X (Sincronizado com o Jogador) ---
        // A posição alvo da câmera é 1/4 da posição atual do jogador
        float posicaoAlvoX = alvoJogador.position.x * fatorMovimentoX;

        Vector3 novaPosicao = new Vector3(Mathf.Lerp(vcam.transform.position.x, posicaoAlvoX, suavidadePosicaoX * Time.deltaTime),
                                          vcam.transform.position.y,
                                          vcam.transform.position.z);

        vcam.transform.position = novaPosicao;
    }
}