using UnityEngine;

public class LaserMovimento : MonoBehaviour
{
    public float velocidadeLaser = 20f;
    // Update is called once per frame
    void Update()
    {
        // move o laser para frente no espaço 3D
        transform.Translate(Vector3.forward * velocidadeLaser * Time.deltaTime);

        // Destroi o laser depois de 3 segundos para não pesar o jogo
        Destroy(gameObject, 3f);
    }
}
