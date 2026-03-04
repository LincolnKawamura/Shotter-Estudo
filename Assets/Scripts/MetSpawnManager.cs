using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public GameObject meteoroPrefab;
    public float areaSpawnX = 15f;

    public int meteorosPorOndaMin = 5;
    public int meteorosPorOndaMax = 15;
    public float tempoEntreMeteorosMin = 0.2f;
    public float tempoEntreMeteorosMax = 2.0f;

    public float descansoMin = 10f;
    public float descansoMax = 30f;

    void Start()
    {
        StartCoroutine(GerenciarOndas());
    }

    IEnumerator GerenciarOndas()
    {
        while (true)
        {
            float tempoDescanso = Random.Range(descansoMin, descansoMax);
            yield return new WaitForSeconds(tempoDescanso);

            int quantidade = Random.Range(meteorosPorOndaMin, meteorosPorOndaMax + 1);

            for (int i = 0; i < quantidade; i++)
            {
                CriarMeteoro();

                float tempoProximoMeteoro = Random.Range(tempoEntreMeteorosMin, tempoEntreMeteorosMax);
                yield return new WaitForSeconds(tempoProximoMeteoro);
            }
        }
    }

    void CriarMeteoro()
    {
        float posicaoXAleatoria = Random.Range(-areaSpawnX, areaSpawnX);
        Vector3 posicaoSpawn = new Vector3(posicaoXAleatoria, transform.position.y, 150f);

        // --- MUDANÇA AQUI ---
        // Cria o meteoro
        GameObject novoMeteoro = Instantiate(meteoroPrefab, posicaoSpawn, Quaternion.identity);

        // Sorteia o tamanho final entre 1 e 5
        float tamanhoFinalSorteado = Random.Range(1f, 5f);

        // Passa o tamanho sorteado para o script do meteoro
        novoMeteoro.GetComponent<MeteoroMovimento>().DefinirEscalaFinal(tamanhoFinalSorteado);
        // ---------------------
    }
}