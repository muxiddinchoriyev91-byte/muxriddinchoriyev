using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Menyu, hisob, pauza va yakuniy oyna.
public class UIManager : MonoBehaviour
{
    GameManager game;
    Font font;
    RectTransform safeArea;
    GameObject menu, hud, pause, over, help;
    Text menuBest, scoreText, hintText, overScore, overBest, soundLabel;
    RectTransform pauseButton;

    public void Setup(GameManager manager)
    {
        game = manager;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

        safeArea = Panel(canvasObject.transform, "SafeArea", Color.clear);
        Rect safe = Screen.safeArea;
        safeArea.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
        safeArea.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);

        BuildMenu();
        BuildHud();
        BuildPause();
        BuildGameOver();
        BuildHelp();
    }

    void BuildMenu()
    {
        menu = Panel(safeArea, "Menu", new Color(0.07f, 0.07f, 0.1f, 0.97f)).gameObject;
        Label(menu.transform, "COLOR", 150, 620, GameManager.Colors[0]);
        Label(menu.transform, "SWITCH", 150, 460, GameManager.Colors[1]);
        menuBest = Label(menu.transform, "", 56, 250, Color.white);
        Button(menu.transform, "O'YNASH", 20, GameManager.Colors[3], game.StartGame);
        Button(menu.transform, "QOIDALAR", -170, GameManager.Colors[2], () => help.SetActive(true));
        soundLabel = Button(menu.transform, "", -360, new Color(0.25f, 0.25f, 0.32f), ToggleSound)
            .GetComponentInChildren<Text>();
        Button(menu.transform, "CHIQISH", -550, new Color(0.25f, 0.25f, 0.32f), Application.Quit);
        RefreshSound();
    }

    void BuildHud()
    {
        hud = Panel(safeArea, "Hud", Color.clear).gameObject;

        scoreText = Label(hud.transform, "0", 120, 0, Color.white);
        Place(scoreText.rectTransform, new Vector2(0f, 1f), new Vector2(180f, -110f), new Vector2(300f, 150f));

        Button button = Button(hud.transform, "II", 0, new Color(0.25f, 0.25f, 0.32f), game.Pause);
        pauseButton = (RectTransform)button.transform;
        Place(pauseButton, new Vector2(1f, 1f), new Vector2(-110f, -110f), new Vector2(150f, 150f));

        hintText = Label(hud.transform, "Sakrash uchun ekranga bosing", 50, -760, Color.white);
    }

    void BuildPause()
    {
        pause = Panel(safeArea, "Pause", new Color(0f, 0f, 0f, 0.85f)).gameObject;
        Label(pause.transform, "PAUZA", 120, 400, Color.white);
        Button(pause.transform, "DAVOM ETISH", 80, GameManager.Colors[3], game.Resume);
        Button(pause.transform, "QAYTA BOSHLASH", -110, GameManager.Colors[2], game.StartGame);
        Button(pause.transform, "MENYU", -300, new Color(0.25f, 0.25f, 0.32f), game.ShowMenu);
    }

    void BuildGameOver()
    {
        over = Panel(safeArea, "GameOver", new Color(0f, 0f, 0f, 0.85f)).gameObject;
        Label(over.transform, "O'YIN TUGADI", 100, 500, GameManager.Colors[0]);
        overScore = Label(over.transform, "", 80, 300, Color.white);
        overBest = Label(over.transform, "", 56, 180, GameManager.Colors[1]);
        Button(over.transform, "QAYTA O'YNASH", -60, GameManager.Colors[3], game.StartGame);
        Button(over.transform, "MENYU", -250, new Color(0.25f, 0.25f, 0.32f), game.ShowMenu);
    }

    void BuildHelp()
    {
        help = Panel(safeArea, "Help", new Color(0.07f, 0.07f, 0.1f, 1f)).gameObject;
        Label(help.transform, "QOIDALAR", 100, 560, Color.white);
        Text text = Label(help.transform,
            "Ekranga bosing, shar sakraydi.\n\nTo'siqning faqat shar rangidagi\nqismidan o'ting.\n\nRangli doira shar rangini\nalmashtiradi.\n\nHar bir yulduz 1 ochko beradi.",
            48, 100, Color.white);
        text.rectTransform.sizeDelta = new Vector2(1000f, 700f);
        Button(help.transform, "ORQAGA", -480, GameManager.Colors[2], () => help.SetActive(false));
        help.SetActive(false);
    }

    public void ShowMenu(int best)
    {
        menuBest.text = "Rekord: " + best;
        Show(menu);
    }

    public void ShowHud()
    {
        Show(hud);
        SetScore(0);
        hintText.gameObject.SetActive(true);
    }

    public void ShowPause() => Show(pause);

    public void ResumeHud() => Show(hud);

    public void ShowGameOver(int score, int best, bool record)
    {
        overScore.text = "Ochko: " + score;
        overBest.text = record ? "YANGI REKORD!" : "Rekord: " + best;
        Show(over);
    }

    public void SetScore(int score) => scoreText.text = score.ToString();

    public void HideHint() => hintText.gameObject.SetActive(false);

    public bool IsOverPauseButton(Vector2 screenPoint)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(pauseButton, screenPoint, null);
    }

    void Show(GameObject panel)
    {
        menu.SetActive(panel == menu);
        hud.SetActive(panel == hud);
        pause.SetActive(panel == pause);
        over.SetActive(panel == over);
        if (help != null) help.SetActive(false);
    }

    void ToggleSound()
    {
        game.Sound.Enabled = !game.Sound.Enabled;
        RefreshSound();
    }

    void RefreshSound()
    {
        soundLabel.text = game.Sound.Enabled ? "OVOZ: YOQILGAN" : "OVOZ: O'CHIQ";
    }

    static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static RectTransform Panel(Transform parent, string name, Color color)
    {
        var panel = new GameObject(name, typeof(RectTransform));
        var rect = (RectTransform)panel.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        if (color.a > 0f) panel.AddComponent<Image>().color = color;
        return rect;
    }

    Text Label(Transform parent, string content, int size, float y, Color color)
    {
        var item = new GameObject("Label", typeof(RectTransform));
        item.transform.SetParent(parent, false);
        var text = item.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        Place(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(1000f, size * 1.4f));
        return text;
    }

    Button Button(Transform parent, string caption, float y, Color color, UnityEngine.Events.UnityAction action)
    {
        var item = new GameObject(caption + " Button", typeof(RectTransform));
        item.transform.SetParent(parent, false);
        var image = item.AddComponent<Image>();
        image.color = color;
        var button = item.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Place((RectTransform)item.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(700f, 150f));

        Text label = Label(item.transform, caption, 56, 0, Color.white);
        var shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
        shadow.effectDistance = new Vector2(3f, -3f);
        return button;
    }
}
