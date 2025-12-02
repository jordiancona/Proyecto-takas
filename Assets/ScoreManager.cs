using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    // Singleton sencillo para acceder desde otros scripts
    public static ScoreManager Instance;

    [Header("Puntaje")]
    public int score = 0;
    public int attempts = 0;

    public TextMeshProUGUI scoreText;   // Texto "Score"
    public TextMeshProUGUI levelText;   // Texto "Nivel"

    [Header("Dificultad (1 = fácil, 3 = difícil)")]
    [Range(1, 3)]
    public int difficultyLevel = 1;

    // Canasta que se va a mover para cambiar dificultad
    public Transform hoopTransform;

    // Offsets para cada nivel (relativo a la posición inicial)
    public Vector3 easyOffset = Vector3.zero;
    public Vector3 mediumOffset = new Vector3(0f, 0f, 0.5f);
    public Vector3 hardOffset = new Vector3(0f, 0f, 1f);

    [Header("Parámetros de la 'IA'")]
    public int windowSize = 5;                 // cuántos últimos tiros se usan
    [Range(0f, 1f)] public float upToMedium = 0.6f;
    [Range(0f, 1f)] public float upToHard = 0.8f;
    [Range(0f, 1f)] public float downLevel = 0.4f;

    private Queue<bool> lastShots = new Queue<bool>();
    private Vector3 hoopBasePosition;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (hoopTransform != null)
        {
            hoopBasePosition = hoopTransform.position;
        }

        ApplyDifficultySettings();
        UpdateUI();
    }

    /// <summary>
    /// Llamar este método cada vez que haya un tiro.
    /// madeShot = true si fue canasta, false si falló.
    /// </summary>
    public void RegisterShot(bool madeShot)
    {
        attempts++;
        if (madeShot)
        {
            score++;
        }

        lastShots.Enqueue(madeShot);
        if (lastShots.Count > windowSize)
        {
            lastShots.Dequeue();
        }

        UpdateUI();
        EvaluateDifficulty();
    }

    private void EvaluateDifficulty()
    {
        if (lastShots.Count == 0) return;

        int madeCount = lastShots.Count(s => s);
        float accuracy = (float)madeCount / lastShots.Count;

        Debug.Log($"[IA] Precisión reciente: {accuracy:P0}  (Nivel actual: {difficultyLevel})");

        int oldLevel = difficultyLevel;

        // Subir dificultad
        if (accuracy >= upToHard && difficultyLevel < 3)
        {
            difficultyLevel = 3;
        }
        else if (accuracy >= upToMedium && difficultyLevel < 2)
        {
            difficultyLevel = 2;
        }
        // Bajar dificultad
        else if (accuracy <= downLevel && difficultyLevel > 1)
        {
            difficultyLevel = difficultyLevel - 1;
        }

        if (difficultyLevel != oldLevel)
        {
            ApplyDifficultySettings();
            Debug.Log($"[IA] Ajustando dificultad a nivel {difficultyLevel}");
        }
    }

    private void ApplyDifficultySettings()
    {
        if (hoopTransform == null) return;

        Vector3 offset = Vector3.zero;

        switch (difficultyLevel)
        {
            case 1:
                offset = easyOffset;
                break;
            case 2:
                offset = mediumOffset;
                break;
            case 3:
                offset = hardOffset;
                break;
        }

        hoopTransform.position = hoopBasePosition + offset;
        UpdateLevelText();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score} / {attempts}";
        }

        UpdateLevelText();
    }

    private void UpdateLevelText()
    {
        if (levelText == null) return;

        string levelName = "Fácil";

        if (difficultyLevel == 2) levelName = "Medio";
        else if (difficultyLevel == 3) levelName = "Difícil";

        levelText.text = $"Nivel: {levelName}";
    }
}