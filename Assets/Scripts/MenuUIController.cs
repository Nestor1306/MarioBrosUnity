using UnityEngine;
using UnityEngine.UIElements;

public class MenuUIController : MonoBehaviour
{
    [Header("Assets UI")]
    public StyleSheet menuStyle;

    [Header("Texto")]
    public string studentName = "Tu Nombre (A01234567)";

    [TextArea(4, 10)]
    public string helpText =
        "Controles:\n\n" +
        "A / D o flechas = moverte\n" +
        "Espacio = saltar\n\n" +
        "Aplasta a los Goombas desde arriba.\n" +
        "Evita tocarlos de lado.\n" +
        "Usa los bloques y tubos para avanzar.";

    [TextArea(10, 30)]
    public string creditsText =
        "Créditos\n\n" +
        "Alumno: Tu Nombre\n" +
        "Matrícula: A01234567\n" +
        "Proyecto: Super Mario Bros\n" +
        "Motor: Unity 6\n\n" +
        "Gracias por jugar.\n\n" +
        "Alumno: Tu Nombre\n" +
        "Matrícula: A01234567\n" +
        "Proyecto: Super Mario Bros\n" +
        "Motor: Unity 6\n\n" +
        "Gracias por jugar.\n\n" +
        "Alumno: Tu Nombre\n" +
        "Matrícula: A01234567\n" +
        "Proyecto: Super Mario Bros\n" +
        "Motor: Unity 6\n\n" +
        "Gracias por jugar.";

    public float creditsSpeed = 25f;

    private VisualElement root;
    private VisualElement menuScreen;
    private VisualElement gameScreen;
    private VisualElement helpScreen;
    private VisualElement creditsScreen;

    private Label nameLabel;
    private Label helpTextLabel;
    private Label creditsLabel;

    private ScrollView creditsScroll;

    private Button playButton;
    private Button helpButton;
    private Button creditsButton;
    private Button closeAppButton;
    private Button closeHelpButton;
    private Button closeCreditsButton;
    private Button backToMenuButton;

    void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        if (menuStyle != null && !root.styleSheets.Contains(menuStyle))
        {
            root.styleSheets.Add(menuStyle);
        }

        menuScreen = root.Q<VisualElement>("menuScreen");
        gameScreen = root.Q<VisualElement>("gameScreen");
        helpScreen = root.Q<VisualElement>("helpScreen");
        creditsScreen = root.Q<VisualElement>("creditsScreen");

        nameLabel = root.Q<Label>("nameLabel");
        helpTextLabel = root.Q<Label>("helpTextLabel");
        creditsLabel = root.Q<Label>("creditsLabel");

        creditsScroll = root.Q<ScrollView>("creditsScroll");

        playButton = root.Q<Button>("playButton");
        helpButton = root.Q<Button>("helpButton");
        creditsButton = root.Q<Button>("creditsButton");
        closeAppButton = root.Q<Button>("closeAppButton");
        closeHelpButton = root.Q<Button>("closeHelpButton");
        closeCreditsButton = root.Q<Button>("closeCreditsButton");
        backToMenuButton = root.Q<Button>("backToMenuButton");

        if (nameLabel != null) nameLabel.text = studentName;
        if (helpTextLabel != null) helpTextLabel.text = helpText;
        if (creditsLabel != null) creditsLabel.text = creditsText;

        if (playButton != null) playButton.clicked += StartGame;
        if (helpButton != null) helpButton.clicked += OpenHelp;
        if (creditsButton != null) creditsButton.clicked += OpenCredits;
        if (closeHelpButton != null) closeHelpButton.clicked += ClosePanels;
        if (closeCreditsButton != null) closeCreditsButton.clicked += ClosePanels;
        if (closeAppButton != null) closeAppButton.clicked += ExitGame;
        if (backToMenuButton != null) backToMenuButton.clicked += ReturnToMenu;

        ShowMenu();
    }

    void Update()
    {
        if (creditsScreen == null || creditsScroll == null) return;
        if (creditsScreen.resolvedStyle.display == DisplayStyle.None) return;

        var scroller = creditsScroll.verticalScroller;
        if (scroller == null) return;

        float nextValue = scroller.value + creditsSpeed * Time.unscaledDeltaTime;

        if (nextValue >= scroller.highValue)
            nextValue = scroller.lowValue;

        scroller.value = nextValue;
    }

    void ShowMenu()
    {
        if (root != null)
            root.style.display = DisplayStyle.Flex;

        if (menuScreen != null)
            menuScreen.style.display = DisplayStyle.Flex;

        if (gameScreen != null)
            gameScreen.style.display = DisplayStyle.None;

        if (helpScreen != null)
            helpScreen.style.display = DisplayStyle.None;

        if (creditsScreen != null)
            creditsScreen.style.display = DisplayStyle.None;

        Time.timeScale = 0f;
    }

    void StartGame()
    {
        if (menuScreen != null)
            menuScreen.style.display = DisplayStyle.None;

        if (gameScreen != null)
            gameScreen.style.display = DisplayStyle.Flex;

        if (helpScreen != null)
            helpScreen.style.display = DisplayStyle.None;

        if (creditsScreen != null)
            creditsScreen.style.display = DisplayStyle.None;

        Time.timeScale = 1f;
    }

    void ReturnToMenu()
    {
        ShowMenu();
    }

    void OpenHelp()
    {
        if (helpScreen != null)
            helpScreen.style.display = DisplayStyle.Flex;
    }

    void OpenCredits()
    {
        if (creditsScreen != null)
            creditsScreen.style.display = DisplayStyle.Flex;

        if (creditsScroll != null && creditsScroll.verticalScroller != null)
            creditsScroll.verticalScroller.value = 0f;
    }

    void ClosePanels()
    {
        if (helpScreen != null)
            helpScreen.style.display = DisplayStyle.None;

        if (creditsScreen != null)
            creditsScreen.style.display = DisplayStyle.None;
    }

    void ExitGame()
    {
        Application.Quit();
    }
}