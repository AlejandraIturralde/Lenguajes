using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject gameOverPanel;
    public TMP_Text scoreText;
    private int score = 0;
    public AudioSource musicaFondo;
    public GameObject contenedorVidas;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (scoreText != null) scoreText.text = "Puntaje: " + score.ToString();
    }

    public void AddScore(int points)
    {
        score += points;

        if (scoreText != null)
        {
            scoreText.text = "Puntaje: " + score.ToString();
        }
    }

    public void GameOver()
    {
        if (musicaFondo != null)
        {
            musicaFondo.Stop();
        }
        if (contenedorVidas != null)
        {
            contenedorVidas.SetActive(false);
        }
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SalirJuego()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
