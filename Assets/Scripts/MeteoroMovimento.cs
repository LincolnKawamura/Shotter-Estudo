using UnityEngine;

public class MeteoroMovimento : MonoBehaviour
{
    #region CONFIGURAÇÕES E VARIÁVEIS
    [Header("Configurações de Pontuação")]
    [Tooltip("Valor base de pontos. Será multiplicado pelo tamanho final do meteoro.")]
    public int pontosBasePorTamanho = 10;

    [Header("Movimentação e Limites")]
    public float velocidadeZ = 30f;
    private float zSpawn = 150f;
    private float zDestino = 50f;

    [Header("Atributos do Meteoro")]
    public int vida = 1;
    private float tamanhoInicial = 1f;
    private float escalaFinal;
    #endregion

    #region INICIALIZAÇÃO
    public void DefinirEscalaFinal(float novaEscalaFinal)
    {
        escalaFinal = novaEscalaFinal;
        vida = Mathf.RoundToInt(escalaFinal);
    }

    void Start()
    {
        transform.localScale = Vector3.one;
    }
    #endregion

    #region UPDATE E MOVIMENTO
    void Update()
    {
        transform.Translate(Vector3.back * velocidadeZ * Time.deltaTime);

        float distanciaPercorrida = zSpawn - transform.position.z;
        float distanciaTotal = zSpawn - zDestino;
        float proporcao = Mathf.Clamp01(distanciaPercorrida / distanciaTotal);

        float tamanhoAtual = tamanhoInicial + (proporcao * (escalaFinal - tamanhoInicial));

        if (transform.position.z > zDestino)
        {
            transform.localScale = new Vector3(tamanhoAtual, tamanhoAtual, tamanhoAtual);
        }

        if (transform.position.z < -5f) Destroy(gameObject);
    }
    #endregion

    #region COLISÕES
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            MovimentoNave nave = other.gameObject.GetComponent<MovimentoNave>();
            if (nave != null) nave.ReceberDano();
            Destroy(gameObject);
        }

        if (other.gameObject.CompareTag("Laser"))
        {
            Destroy(other.gameObject);
            vida--;

            if (vida <= 0)
            {
                Morrer();
            }
        }
    }

    void Morrer()
    {
        if (GameManager.instance != null)
        {
            // O cálculo que você pediu: Pontos Base * Tamanho Aleatório
            int pontosFinais = Mathf.RoundToInt(pontosBasePorTamanho * escalaFinal);
            GameManager.instance.AdicionarPontos(pontosFinais);
        }
        Destroy(gameObject);
    }
    #endregion
}