using UnityEngine;

public class MeteoroMovimento : MonoBehaviour
{
    public float velocidadeZ = 30f;
    private float zSpawn = 150f;
    private float zDestino = 50f;

    public int vida = 1;
    private float tamanhoInicial = 1f; // Começa sempre com tamanho 1
    private float escalaFinal; // Será definida pelo SpawnManager

    // --- MUDANÇA AQUI ---
    // Função para receber o tamanho final aleatório do SpawnManager
    public void DefinirEscalaFinal(float novaEscalaFinal)
    {
        escalaFinal = novaEscalaFinal;
        // Vida baseada no tamanho final que ele vai atingir
        vida = Mathf.RoundToInt(escalaFinal);
    }
    // ---------------------

    void Start()
    {
        transform.localScale = Vector3.one; // Começa pequeno (1, 1, 1)
    }

    void Update()
    {
        transform.Translate(Vector3.back * velocidadeZ * Time.deltaTime);

        // --- LÓGICA DE CRESCIMENTO ---
        float distanciaPercorrida = zSpawn - transform.position.z;
        float distanciaTotal = zSpawn - zDestino;

        float proporcao = Mathf.Clamp01(distanciaPercorrida / distanciaTotal);

        // Cresce de 1 até a escalaFinal específica deste meteoro
        float tamanhoAtual = tamanhoInicial + (proporcao * (escalaFinal - tamanhoInicial));

        if (transform.position.z > zDestino)
        {
            transform.localScale = new Vector3(tamanhoAtual, tamanhoAtual, tamanhoAtual);
        }
        // -----------------------------

        if (transform.position.z < -5f) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se colidiu com o Jogador
        if (other.gameObject.CompareTag("Player"))
        {
            // Pega o script do jogador e chama a função de dano
            MovimentoNave nave = other.gameObject.GetComponent<MovimentoNave>();
            if (nave != null)
            {
                nave.ReceberDano(); // Chama a função que criamos no script da nave
            }

            // Destrói o meteoro ao colidir
            Destroy(gameObject);
        }

        if (other.gameObject.CompareTag("Laser"))
        {
            Destroy(other.gameObject);
            vida--;
            if (vida <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

}