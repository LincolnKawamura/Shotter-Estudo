using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Configurações de Pontuação")]
    public int pontuacaoAtual = 0;
    public int meteorosDestruidos = 0;
    public TextMeshProUGUI textoScore;

    [Header("Interface de Game Over")]
    public GameObject painelGameOver;
    public TextMeshProUGUI textoPontosFinal;
    public TextMeshProUGUI textoDestruidosFinal;

    void Awake()
    {
        // Singleton: impede que o erro de duplicidade aconteça no código
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (painelGameOver != null) painelGameOver.SetActive(false);
        AtualizarInterface();
    }

    public void AdicionarPontos(int pontosQueGanhou)
    {
        pontuacaoAtual += pontosQueGanhou;
        meteorosDestruidos++;
        AtualizarInterface();
    }

    void AtualizarInterface()
    {
        if (textoScore != null) textoScore.text = pontuacaoAtual.ToString();
    }

    public void FinalizarJogo()
    {
        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
            if (textoPontosFinal != null) textoPontosFinal.text = "Pontuação Total: " + pontuacaoAtual;
            if (textoDestruidosFinal != null) textoDestruidosFinal.text = "Destruídos: " + meteorosDestruidos;
        }
    }

    public void ReiniciarPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarAoMenu()
    {
        // Carrega a cena do Menu (Index 0 que definimos no Build Settings)
        SceneManager.LoadScene(0);
    }
}