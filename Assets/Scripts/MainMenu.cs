using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Fondo del menú")]
    [SerializeField] private Sprite backgroundSprite;

    [Header("Posiciones de los textos")]
    [SerializeField] private Vector2 titlePosition = new Vector2(0, 250);
    [SerializeField] private Vector2 subtitlePosition = new Vector2(0, 150);
    [SerializeField] private Color subtitleColor = Color.cyan;
    [SerializeField] private Vector2 playPosition = new Vector2(0, 50);
    [SerializeField] private Vector2 optionsPosition = new Vector2(0, -100);
    [SerializeField] private Vector2 exitPosition = new Vector2(0, -250);

    [Header("Tamaño de los textos")]
    [SerializeField] private float titleSize = 100;
    [SerializeField] private float subtitleSize = 35;
    [SerializeField] private float buttonTextSize = 60;

    [Header("Colores de los botones")]
    [SerializeField] private Color normalButtonColor = Color.white;
    [SerializeField] private Color hoverButtonColor = Color.cyan;


    [Header("Fuentes")]
    [SerializeField] private TMP_FontAsset titleFont;
    [SerializeField] private TMP_FontAsset buttonFont;

    private Canvas canvas;
    private Button playButton;
    private Button optionsButton;
    private Button exitButton;

    [Header("Cursor personalizado")]
    [SerializeField] private Texture2D mouseSprite;
    [SerializeField] private Vector2 mouseHotspot = Vector2.zero;

    //optionsss------
    [Header("Fondo de OPTIONS")]
    [SerializeField] private Sprite optionsBackground;

    [Header("Posiciones de OPTIONS")]
    [SerializeField] private Vector2 optionsTitlePosition = new Vector2(0, 250);
    [SerializeField] private Vector2 musicPosition = new Vector2(0, 100);
    [SerializeField] private Vector2 soundPosition = new Vector2(0, -50);
    [SerializeField] private Vector2 controlsPosition = new Vector2(0, -200);
    [SerializeField] private Vector2 closePosition = new Vector2(750, 400);

    [Header("Tamaño de OPTIONS")]
    [SerializeField] private float optionsTitleSize = 80;
    [SerializeField] private float optionsTextSize = 45;
    [SerializeField] private float closeSize = 50;

    [Header("Color de los textos de OPTIONS")]
    [SerializeField] private string optionsTextColor = "#D6B56D";

    private GameObject optionsPanel;

    //audio
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Posiciones de los sliders")]
    [SerializeField] private Vector2 musicSliderPosition = new Vector2(0, 200);
    [SerializeField] private Vector2 soundSliderPosition = new Vector2(0, -110);

    [SerializeField] private float sliderWidth = 400;
    [SerializeField] private float sliderHeight = 30;

    [Header("Sonido de botones")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private float buttonVolume = 1f;

    private AudioSource buttonAudioSource;
    //--------------

    // pantalla carga
    [Header("Pantalla de entrada")]
    [SerializeField] private string loadingText = "ENTRANDO EN LA NAVE...";
    [SerializeField] private float typingSpeed = 0.06f;
    [SerializeField] private Vector2 loadingTextPosition = new Vector2(0, 0);
    [SerializeField] private float loadingTextSize = 45;
    [SerializeField] private Color loadingTextColor = Color.cyan;
    [SerializeField] private string loadingBackgroundColor = "#050F28";

    private GameObject loadingPanel;
    private TextMeshProUGUI loadingTMP;
    private bool startingGame = false;

    [Header("Sonido de pantalla de carga")]
    [SerializeField] private AudioClip loadingSound;
    [SerializeField] private float loadingSoundVolume = 1f;

    private AudioSource loadingAudioSource;



    private void Start()
    {
        ShowMouse();

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMenuMusic();
        }
        buttonAudioSource = gameObject.AddComponent<AudioSource>();
        buttonAudioSource.playOnAwake = false;
        buttonAudioSource.spatialBlend = 0f;
        buttonAudioSource.outputAudioMixerGroup = sfxGroup;
        //audio pantalla carga
        loadingAudioSource = gameObject.AddComponent<AudioSource>();
        loadingAudioSource.playOnAwake = false;
        loadingAudioSource.spatialBlend = 0f;
        loadingAudioSource.volume = loadingSoundVolume;
        loadingAudioSource.outputAudioMixerGroup = sfxGroup;


        CreateCanvas();
        CreateBackground();
        CreateMenuTexts();
        CreateMenuButtons();

        CreateOptionsPanel();
        CreateLoadingPanel();

    }

    // CREAR CANVAS
    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas");

        canvasObject.transform.SetParent(transform);

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        // EventSystem
        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");

            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    // CREAR FONDO
    private void CreateBackground()
    {
        GameObject backgroundObject = new GameObject("Background");

        backgroundObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = backgroundObject.AddComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = backgroundObject.AddComponent<Image>();

        image.sprite = backgroundSprite;
        image.color = Color.white;
        image.preserveAspect = false;
    }
    // CREAR TITULO Y TEXTOS DEL MENU
    private void CreateMenuTexts()
    {
        CreateText("Title", "   ", titlePosition, titleSize);
        CreateText("Subtitle", "SYSTEM CONTROL LOST", subtitlePosition, subtitleSize);

        CreateText("PlayText", "PLAY", playPosition, buttonTextSize);

        CreateText("OptionsText", "OPTIONS", optionsPosition, buttonTextSize);

        CreateText("ExitText", "EXIT", exitPosition, buttonTextSize);
    }
    private void CreateText(string objectName, string text, Vector2 position, float size)
    {
        // Crear objeto
        GameObject textObject = new GameObject(objectName);

        // Meterlo dentro del Canvas
        textObject.transform.SetParent(canvas.transform, false);

        // Posición y tamaño
        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(800, 150);

        // Añadir TextMeshPro
        TextMeshProUGUI tmp = textObject.AddComponent<TextMeshProUGUI>();

        tmp.text = text;
        tmp.raycastTarget = false;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.color = objectName == "Subtitle" ? subtitleColor : Color.white;

        // Asignar fuente
        if (objectName == "Title")
            tmp.font = titleFont;
        else
            tmp.font = buttonFont;
    }
    // BOTONES ----------------------------
    private void CreateButton(string buttonName, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(buttonName);



        // Buscar el texto asociado al botón
        string textName = buttonName.Replace("Button", "Text");

        Transform textTransform = canvas.transform.Find(textName);

        if (textTransform != null)
        {
            TextMeshProUGUI buttonText = textTransform.GetComponent<TextMeshProUGUI>();

            if (buttonText != null)
            {
                buttonText.color = normalButtonColor;

                ButtonHoverEffect hover = buttonObject.AddComponent<ButtonHoverEffect>();
                hover.Initialize(buttonText, normalButtonColor, hoverButtonColor);
            }
        }




        buttonObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(800, 150);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(1, 1, 1, 0);

        Button button = buttonObject.AddComponent<Button>();
        if (buttonName != "PlayButton")
        {
            button.onClick.AddListener(PlayButtonSound);
        }

        button.onClick.AddListener(action);

        // El botón será invisible, pero seguirá recibiendo clics
        image.raycastTarget = true;
    }


    public void Play()
    {
        if (startingGame) return;

        startingGame = true;

        // Hacer desaparecer la música del menú
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.FadeOutMusic();
        }

        optionsPanel.SetActive(false);
        loadingPanel.SetActive(true);

        if (loadingSound != null)
        {
            loadingAudioSource.PlayOneShot(loadingSound, loadingSoundVolume);
        }

        StartCoroutine(TypeLoadingText());
    }
    private IEnumerator TypeLoadingText()
    {
        loadingTMP.text = "";

        foreach (char letter in loadingText)
        {
            loadingTMP.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene("Game");
    }

    public void Options()
    {
        optionsPanel.SetActive(true);
    }

    public void Exit()
    {
        Application.Quit();

#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    private void CreateMenuButtons()
    {
        CreateButton("PlayButton", playPosition, Play);
        CreateButton("OptionsButton", optionsPosition, Options);
        CreateButton("ExitButton", exitPosition, Exit);
    }

    public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private TextMeshProUGUI buttonText;
        private Color normalColor;
        private Color hoverColor;

        public void Initialize(TextMeshProUGUI text, Color normal, Color hover)
        {
            buttonText = text;
            normalColor = normal;
            hoverColor = hover;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (buttonText != null)
            {
                buttonText.color = hoverColor;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (buttonText != null)
            {
                buttonText.color = normalColor;
            }
        }
    }

    // CURSOR-------------------
    private void ShowMouse()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.SetCursor(mouseSprite, mouseHotspot, CursorMode.Auto);
    }


    //OPCIONES--------------
    private void CreateOptionsPanel()
    {
        // Crear panel
        optionsPanel = new GameObject("OptionsPanel");
        optionsPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = optionsPanel.AddComponent<RectTransform>();

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Fondo del panel
        Image panelImage = optionsPanel.AddComponent<Image>();
        panelImage.sprite = optionsBackground;
        panelImage.color = Color.white;
        panelImage.preserveAspect = false;

        // Título
        CreatePanelText("OptionsTitle", "OPTIONS",
            optionsTitlePosition, optionsTitleSize, optionsPanel.transform);

        // Apartado de audio
        CreatePanelText("MusicText", "MUSIC VOLUME",
            musicPosition, optionsTextSize, optionsPanel.transform);

        CreatePanelText("SoundText", "SOUND EFFECTS",
            soundPosition, optionsTextSize, optionsPanel.transform);

        // Apartado de controles
        CreatePanelText("ControlsTitle", "CONTROLS",
            controlsPosition, optionsTextSize, optionsPanel.transform);

        CreatePanelText("JumpText", "JUMP: SPACE",
    controlsPosition + new Vector2(0, -85), 25, optionsPanel.transform);

        CreatePanelText("MovementText", "MOVEMENT: W / S",
            controlsPosition + new Vector2(0, -125), 25, optionsPanel.transform);

        CreatePanelText("AbilityText", "SPECIAL ABILITY: E",
            controlsPosition + new Vector2(0, -165), 25, optionsPanel.transform);

        CreateVolumeSlider("MusicSlider", musicSliderPosition, "MusicVolume");
        CreateVolumeSlider("SoundSlider", soundSliderPosition, "SFXVolume");

        // Botón de cerrar
        CreateCloseButton();

        // Ocultar el panel al iniciar
        optionsPanel.SetActive(false);
    }
    private void CreatePanelText(string objectName, string text,
    Vector2 position, float size, Transform parent)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(900, 100);

        TextMeshProUGUI tmp = textObject.AddComponent<TextMeshProUGUI>();

        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        ColorUtility.TryParseHtmlString(optionsTextColor, out Color parsedColor);
        tmp.color = parsedColor;
        tmp.font = buttonFont;
        tmp.raycastTarget = false;
    }

    private void CreateVolumeSlider(string objectName, Vector2 position, string parameter)
    {
        GameObject sliderObject = new GameObject(objectName);
        sliderObject.transform.SetParent(optionsPanel.transform, false);

        RectTransform rect = sliderObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(sliderWidth, sliderHeight);

        Slider slider = sliderObject.AddComponent<Slider>();

        // Fondo del slider
        GameObject background = new GameObject("Background");
        background.transform.SetParent(sliderObject.transform, false);

        RectTransform backgroundRect = background.AddComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        Image backgroundImage = background.AddComponent<Image>();
        backgroundImage.color = Color.gray;

        // Zona que se rellena
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObject.transform, false);

        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(5, 5);
        fillAreaRect.offsetMax = new Vector2(-5, -5);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);

        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = Color.white;

        // Punto que se mueve
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(sliderObject.transform, false);

        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(sliderHeight, sliderHeight);

        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = Color.white;

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        slider.onValueChanged.AddListener(value =>
        {
            if (audioMixer != null)
            {
                float volume = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
                audioMixer.SetFloat(parameter, volume);
            }
        });
    }


    private void CreateCloseButton()
    {
        GameObject closeObject = new GameObject("CloseButton");
        closeObject.transform.SetParent(optionsPanel.transform, false);

        RectTransform rect = closeObject.AddComponent<RectTransform>();
        rect.anchoredPosition = closePosition;
        rect.sizeDelta = new Vector2(100, 100);

        Image image = closeObject.AddComponent<Image>();
        image.color = new Color(1, 1, 1, 0);

        Button button = closeObject.AddComponent<Button>();
        button.onClick.AddListener(PlayButtonSound);
        button.onClick.AddListener(CloseOptions);

        GameObject xText = new GameObject("X");
        xText.transform.SetParent(closeObject.transform, false);

        RectTransform textRect = xText.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = xText.AddComponent<TextMeshProUGUI>();
        tmp.text = "X";
        tmp.fontSize = closeSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.font = buttonFont;
        tmp.raycastTarget = false;
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    //audio 
    private void PlayButtonSound()
    {
        if (buttonClickSound != null && buttonAudioSource != null)
        {
            buttonAudioSource.PlayOneShot(buttonClickSound, buttonVolume);
        }
    }


    // pantalla carga 
    private void CreateLoadingPanel()
    {
        loadingPanel = new GameObject("LoadingPanel");
        loadingPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = loadingPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Fondo azul configurable mediante HEX
        Image background = loadingPanel.AddComponent<Image>();

        if (ColorUtility.TryParseHtmlString(loadingBackgroundColor, out Color parsedBackgroundColor))
        {
            background.color = parsedBackgroundColor;
        }

        // Crear texto
        GameObject textObject = new GameObject("LoadingText");
        textObject.transform.SetParent(loadingPanel.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchoredPosition = loadingTextPosition;
        textRect.sizeDelta = new Vector2(1400, 150);

        loadingTMP = textObject.AddComponent<TextMeshProUGUI>();
        loadingTMP.text = "";
        loadingTMP.fontSize = loadingTextSize;
        loadingTMP.alignment = TextAlignmentOptions.Center;
        loadingTMP.color = loadingTextColor;
        loadingTMP.font = buttonFont;
        loadingTMP.raycastTarget = false;

        // Ocultar hasta que se pulse PLAY
        loadingPanel.SetActive(false);
    }
}