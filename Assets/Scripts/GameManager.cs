using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float initialGameSpeed = 5f;
    public float gameSpeedIncrease = 0.1f;
    public float gameSpeed { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI hiscoreText;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private Button retryButton;
    [Tooltip("Segundos de animación de muerte antes de la pantalla de salvación")]
    [SerializeField] private float deathAnimationTime = 1f;

    private Player player;
    private Spawner spawner;

    private BackgroundManager backgroundManager; //cambio fondos
    private GroundManager groundManager;

    [Header("Sonido Game Over")]  // audio
    [SerializeField] private AudioSource gameOverAudioSource;
    [SerializeField] private AudioClip gameOverSound;

    //mensaje final
    [Header("Pantalla de exterminación")]
    [SerializeField] private string exterminationText = "THREAT NEUTRALIZED";
    [SerializeField] private TMP_FontAsset exterminationFont;
    [SerializeField] private float exterminationTypingSpeed = 0.06f;
    [SerializeField] private float exterminationWaitTime = 1.5f;
    [SerializeField] private Vector2 exterminationTextPosition = Vector2.zero;
    [SerializeField] private float exterminationTextSize = 45f;
    [SerializeField] private Color exterminationTextColor = Color.white;
    [SerializeField] private string exterminationBackgroundColor = "#0F2D6E";
    [SerializeField] private AudioClip exterminationSound;


    private GameObject exterminationPanel;
    private TextMeshProUGUI exterminationTMP;


    // ---- AÑADIDO: salvación ----
    private RescueMinigame rescue;
    private float speedBeforeDeath;
    private bool rescueUsed;
    public bool IsRescuing { get; private set; }
    public bool IsReviving { get; private set; }
    // ----------------------------

    private float score;
    public float Score => score;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        // ocultar cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        //musica 
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayGameMusic();
        }


        player = FindFirstObjectByType<Player>();
        spawner = FindFirstObjectByType<Spawner>();
        backgroundManager = FindFirstObjectByType<BackgroundManager>();// cambio fondo
        groundManager = FindFirstObjectByType<GroundManager>();

        // AÑADIDO: si no hay RescueMinigame en la escena, el juego funciona como el original
        rescue = FindFirstObjectByType<RescueMinigame>();

        NewGame();
    }

    public void NewGame()
    {
        // Ocultar cursor al volver a jugar
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Volver a reproducir la música del juego
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayGameMusic();
        }

        Obstacle[] obstacles = FindObjectsOfType<Obstacle>();

        foreach (var obstacle in obstacles)
        {
            Destroy(obstacle.gameObject);
        }

        score = 0f;
        gameSpeed = initialGameSpeed;
        enabled = true;
        backgroundManager.ResetToFirstZone(); //reset fondos


        // AÑADIDO
        rescueUsed = false;
        IsRescuing = false;

        player.gameObject.SetActive(true);
        player.GetComponent<AnimatedSprite>().ResetToRun();

        spawner.gameObject.SetActive(true);
        gameOverText.SetActive(false);
        retryButton.gameObject.SetActive(false);

        UpdateHiscore();
    }

    // MODIFICADO: ahora decide si hay salvación o game over definitivo
    public void GameOver()
    {
        if (IsRescuing) return; // ya estamos en la salvación (por si hay dos choques en el mismo frame)

        if (rescue != null && !rescueUsed)
        {
            rescueUsed = true; // una salvación por partida
            StartRescue();
            return;
        }

        FinalGameOver();
    }

    // Este es el GameOver() original, sin cambios
    private void FinalGameOver()
    {
        //parar musica
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }


        
        gameSpeed = 0f;
        enabled = false;

        player.gameObject.SetActive(false);
        spawner.gameObject.SetActive(false);
        gameOverText.SetActive(false);
        retryButton.gameObject.SetActive(false);

        // Mostrar cursor para poder pulsar RETRY
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;


        UpdateHiscore();

        //mensaje final
        CreateExterminationScreen();
        StartCoroutine(ShowGameOverAfterText());
    }
    //mensaje final
    private void CreateExterminationScreen()
    {
        exterminationPanel = new GameObject("ExterminationScreen");

        Canvas canvas = exterminationPanel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        exterminationPanel.AddComponent<UnityEngine.UI.CanvasScaler>();
        exterminationPanel.AddComponent<GraphicRaycaster>();

        Image background = exterminationPanel.AddComponent<Image>();

        if (ColorUtility.TryParseHtmlString(exterminationBackgroundColor, out Color bgColor))
        {
            background.color = bgColor;
        }

        // Crear texto
        GameObject textObject = new GameObject("ExterminationText");
        textObject.transform.SetParent(exterminationPanel.transform, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1600, 200);
        rect.anchoredPosition = exterminationTextPosition;

        exterminationTMP = textObject.AddComponent<TextMeshProUGUI>();

        exterminationTMP.text = "";
        exterminationTMP.font = exterminationFont;
        exterminationTMP.fontSize = exterminationTextSize;
        exterminationTMP.color = exterminationTextColor;
        exterminationTMP.alignment = TextAlignmentOptions.Center;
        exterminationTMP.textWrappingMode = TextWrappingModes.NoWrap;
        exterminationTMP.enableAutoSizing = false;
    }
    private IEnumerator ShowGameOverAfterText()
    {
        exterminationTMP.text = "";

        // Reproducir sonido de exterminación
        if (gameOverAudioSource != null && exterminationSound != null)
        {
            gameOverAudioSource.clip = exterminationSound;
            gameOverAudioSource.loop = false;
            gameOverAudioSource.Play();
        }

        foreach (char letter in exterminationText)
        {
            exterminationTMP.text += letter;
            yield return new WaitForSeconds(exterminationTypingSpeed);
        }

        yield return new WaitForSeconds(exterminationWaitTime);

        Destroy(exterminationPanel);

        // Cortar sonido de exterminación
        if (gameOverAudioSource != null)
        {
            gameOverAudioSource.Stop();
        }


        gameOverText.SetActive(true);
        retryButton.gameObject.SetActive(true);

        // Sonido cuando aparece el Game Over
        if (gameOverAudioSource != null && gameOverSound != null)
        {
            gameOverAudioSource.PlayOneShot(gameOverSound);
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // ---- AÑADIDO ----
    private void StartRescue()
    {
        IsRescuing = true;
        
        //parar musica
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }

        speedBeforeDeath = gameSpeed;

        gameSpeed = 0f;   // congela suelo y obstáculos
        enabled = false;  // congela puntuación y subida de velocidad
        spawner.gameObject.SetActive(false);

        player.Die();     // animación de muerte (el jugador sigue visible)
        StartCoroutine(RescueAfterDeath());
    }

    private IEnumerator RescueAfterDeath()
    {
        yield return new WaitForSeconds(deathAnimationTime);

        // Limpiamos obstáculos: al revivir no habrá nada encima del dino, y evitamos que
        // AnimatedSprite divida entre gameSpeed = 0 en los pájaros que estén vivos.
        foreach (Obstacle obstacle in FindObjectsOfType<Obstacle>())
        {
            Destroy(obstacle.gameObject);
        }

        player.gameObject.SetActive(false);
        rescue.Begin(OnRescueFinished);
    }

    private void OnRescueFinished(bool success)
    {
        IsRescuing = false;

        if (success)
        {

            //musica
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.PlayGameMusic();
            }


            // Al ganar el minijuego, comienza la Zona 2
            if (backgroundManager != null)
            {
                backgroundManager.ChangeToSecondZone();
            }
            Revive();
        }
        else
        {
            FinalGameOver();
        }
    }

    private void Revive()
    {
        gameSpeed = speedBeforeDeath; // antes de activar al jugador (AnimatedSprite divide entre gameSpeed)
        enabled = true;

        IsReviving = true;
        player.gameObject.SetActive(true);
        player.GetComponent<AnimatedSprite>().ResetToRun();
        IsReviving = false;

        // El spawner arranca con su retraso aleatorio, así que hay margen antes del siguiente obstáculo
        spawner.gameObject.SetActive(true);
    }
    // -----------------

    private void Update()
    {
        gameSpeed += gameSpeedIncrease * Time.deltaTime;
        score += gameSpeed * Time.deltaTime;
        scoreText.text = Mathf.FloorToInt(score).ToString("D5");
    }

    private void UpdateHiscore()
    {
        float hiscore = PlayerPrefs.GetFloat("hiscore", 0);

        if (score > hiscore)
        {
            hiscore = score;
            PlayerPrefs.SetFloat("hiscore", hiscore);
        }

        hiscoreText.text = Mathf.FloorToInt(hiscore).ToString("D5");
    }

}