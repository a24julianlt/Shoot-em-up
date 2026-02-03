using UnityEngine;

using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    static GameManager instance;

    const int LIVES = 3;
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtMaxScore;
    [SerializeField] TextMeshProUGUI txtMessage;
    //Array paara las imágenes que marcan las vidas 
    [SerializeField] GameObject[] imgLives;

    public static bool gameOver = false;

    static int score;
    static int maxScore;
    //Inicializamos las vidas a la constante 
    static int lives = LIVES;

    // Método estático para obtener la instancia del GameManager
    public static GameManager GetInstance()
    {
        return instance;
    }

    // Función Awake se ejecuta cuando se instancia el objeto
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Evitar que el objeto se destruya al cambiar de escena
        }
        else if (instance != this)
        {
            // Si ya existe una instancia, destruimos el nuevo GameManager para mantener la singularidad
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (lives <= 0 && !gameOver)
        {
            txtMessage.gameObject.SetActive(true);
            gameOver = true;
        }

        if (gameOver && Input.anyKeyDown)
        {
            ResetGame();
        }
    }

    private void OnGUI()
    {
        for (int i = 0; i < imgLives.Length; i++)
        {
            imgLives[i].SetActive(i < lives);
        }
        txtScore.text = string.Format("{0,4:D4}", score);
        if (score > maxScore)
        {
            txtMaxScore.text = string.Format("{0,4:D4}", score);
        }
        else
        {
            txtMaxScore.text = string.Format("{0,4:D4}", maxScore);
        }
    }

    public void ResetGame()
    {
        score = 0;
        lives = LIVES;
        gameOver = false;
    }

    public static void UpdateScore(int points)
    {
        score += points;
        if (score >= 2000 && lives < 3)
        {
            lives++;
        }
    }
    public static void UpdateLives()
    {
        if (score > maxScore)
        {
            maxScore = score;
        }

        score = 0;
        lives--;
    }
}
