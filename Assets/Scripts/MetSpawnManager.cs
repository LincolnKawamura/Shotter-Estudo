using UnityEngine;
using System.Collections;

public class MetSpawnManager : MonoBehaviour
{
    #region VARIÁVEIS DE CONFIGURAÇÃO

    [Header("Prefabs e Organização")]
    public GameObject meteoroPrefab;
    [Tooltip("Arraste o objeto 'MeteoroContainer' da Hierarchy para cá.")]
    public Transform containerMeteoros;

    [Header("Configurações de Área")]
    public float areaSpawnX = 15f;
    public float distanciaSpawnZ = 150f;

    [Header("Configurações da Onda")]
    public int meteorosPorOndaMin = 5;
    public int meteorosPorOndaMax = 15;
    [Space(5)]
    public float tempoEntreMeteorosMin = 0.2f;
    public float tempoEntreMeteorosMax = 2.0f;

    [Header("Intervalo entre Ondas")]
    public float descansoMin = 10f;
    public float descansoMax = 30f;

    #endregion

    #region MÉTODOS NATIVOS

    void Start()
    {
        StartCoroutine(GerenciarOndas());
    }

    #endregion

    #region LÓGICA DE ONDAS

    IEnumerator GerenciarOndas()
    {
        while (true)
        {
            // Descanso entre ondas
            float tempoDescanso = Random.Range(descansoMin, descansoMax);
            yield return new WaitForSeconds(tempoDescanso);

            // Início da onda
            int quantidade = Random.Range(meteorosPorOndaMin, meteorosPorOndaMax + 1);

            for (int i = 0; i < quantidade; i++)
            {
                CriarMeteoro();

                float tempoProximoMeteoro = Random.Range(tempoEntreMeteorosMin, tempoEntreMeteorosMax);
                yield return new WaitForSeconds(tempoProximoMeteoro);
            }
        }
    }

    #endregion

    #region LÓGICA DE INSTANCIAÇÃO

    void CriarMeteoro()
    {
        float posicaoXAleatoria = Random.Range(-areaSpawnX, areaSpawnX);
        Vector3 posicaoSpawn = new Vector3(posicaoXAleatoria, transform.position.y, distanciaSpawnZ);

        // Cria o meteoro com ou sem container
        GameObject novoMeteoro;
        if (containerMeteoros != null)
        {
            novoMeteoro = Instantiate(meteoroPrefab, posicaoSpawn, Quaternion.identity, containerMeteoros);
        }
        else
        {
            novoMeteoro = Instantiate(meteoroPrefab, posicaoSpawn, Quaternion.identity);
        }

        // Configura o tamanho dele
        ConfigurarTamanhoMeteoro(novoMeteoro);
    }

    void ConfigurarTamanhoMeteoro(GameObject meteoro)
    {
        float tamanhoFinalSorteado = Random.Range(1f, 5f);

        MeteoroMovimento scriptMeteoro = meteoro.GetComponent<MeteoroMovimento>();
        if (scriptMeteoro != null)
        {
            scriptMeteoro.DefinirEscalaFinal(tamanhoFinalSorteado);
        }
    }

    #endregion
}