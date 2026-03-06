using UnityEngine;

public class FundoInfinito : MonoBehaviour
{
    // A velocidade que o fundo vai "correr"
    [SerializeField] private Vector2 velocidade;

    // A "roupa" (material) do objeto que vamos deslizar
    private Material meuMaterial;

    void Start()
    {
        // Pegamos o material do Sprite Renderer assim que o jogo começa
        meuMaterial = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        // Multiplicamos a velocidade pelo tempo para o movimento ser suave
        // O mainTextureOffset é o que faz a imagem "rolar" sem sair do lugar
        meuMaterial.mainTextureOffset += velocidade * Time.deltaTime;
    }
}