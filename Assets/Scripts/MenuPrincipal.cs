using UnityEngine;
using UnityEngine.SceneManagement; // Essencial para trocar de cena

public class MenuPrincipal : MonoBehaviour
{
    public void IniciarJogo()
    {
        // Carrega a cena que está na posição 1 do Build Settings (seu jogo)
        SceneManager.LoadScene(1);
    }

    public void SairDoJogo()
    {
        // Fecha o jogo (só funciona no jogo buildado, não no editor)
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}