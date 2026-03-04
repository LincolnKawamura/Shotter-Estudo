using UnityEngine;
using TMPro;
using Unity.VisualScripting; // Nescessario para usar a UI de texto

public class MovimentoNave : MonoBehaviour
{
    //Velocidade de movimento da nave
    public float Velocidade = 10f;
    //limites da tela para a nave não fugir
    public float limiteHorizontal = 8f;

    // ---------------------
    // Esta variável vai receber o "molde" do laser que você criou
    public GameObject prefabLaser;
    // Onde o laser vai aparecer (na frente da nave)
    public Transform pontoDisparo;
    // ---------------------

    // --- SISTEMA DE VIDA ---
    public int vidaJogador = 3;
    // ----------------------------

    //Variavel para guardar o texto da tela
    [Header("Interface")]
    public TextMeshProUGUI textoVidas;

    void Start()
    {
        //garante que o texto comece mostrando a vida correta quando der play
        AtualizarTextoVida();
    }

    void Update()
    {
        // 1. Ler o input do jogador (setas ou A/D)
        float moverHorizontal = Input.GetAxisRaw("Horizontal");

        // 2. Calcular o movimento baseado na velocidade e no tempo (Time.deltaTime)
        Vector3 movimento = new Vector3(moverHorizontal, 0f, 0f) * Velocidade * Time.deltaTime;

        // 3. Aplicar o movimento a posição da nave
        transform.Translate(movimento);

        //4. Limitar a posição dentro da tela
        float posicaoXClamped = Mathf.Clamp(transform.position.x, -limiteHorizontal, limiteHorizontal);
        transform.position = new Vector3(posicaoXClamped, transform.position.y, transform.position.z);

        // "GetButtonDown" verifica se você apertou o botão uma vez. 
        // "Fire1" é o padrão para a tecla 'Ctrl' esquerda ou o clique do mouse.
        if (Input.GetButtonDown("Fire1"))
        {
            Atirar();
        }

        void Atirar()
        {
            // O comando Instantiate cria a cópia do laser
            // (O que criar, Onde criar, Com qual rotação)
            Instantiate(prefabLaser, pontoDisparo.position, pontoDisparo.rotation);

            Debug.Log("Laser disparado!");
        }
    }

    // Esta função será chamada quando um meteoro tocar na nave
    public void ReceberDano()
    {
        vidaJogador--;
        Debug.Log("Nave atingida! Vidas restantes: " + vidaJogador);

        // Atualiza a tela sempre que tomar dano
        AtualizarTextoVida();

        if (vidaJogador <= 0)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject); // Destrói a nave
        }
    }

    // Função que muda a frase lá na tela do jogo
    void AtualizarTextoVida()
    {
        //o "if" previne erros caso você esqueça de colocar o texto no inspector
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidaJogador.ToString();
        }
    }
}
