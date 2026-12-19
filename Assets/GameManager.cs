using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public int vidas = 3;
    public float limiteQueda = -10f;
    public Transform jogador;
    public GameObject menuReiniciar;

    private bool fimDeJogo = false;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        menuReiniciar.SetActive(false);
    }

    void Update()
    {
        if (!fimDeJogo && jogador.position.y < limiteQueda)
        {
            FimDeJogo();
        }
    }

    public void PerderVida()
    {
        if (fimDeJogo) return;

        vidas--;
        if (vidas <= 0)
        {
            FimDeJogo();
        }
    }

    void FimDeJogo()
    {
        fimDeJogo = true;
        menuReiniciar.SetActive(true);
        Time.timeScale = 0f; // pára o jogo
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}