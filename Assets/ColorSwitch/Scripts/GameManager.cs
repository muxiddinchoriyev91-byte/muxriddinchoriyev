using UnityEngine;
using UnityEngine.InputSystem;

// O'yin holatini boshqaruvchi asosiy skript.
public class GameManager : MonoBehaviour
{
    public static readonly Color[] Colors =
    {
        new Color32(255, 0, 128, 255),   // pushti
        new Color32(250, 225, 0, 255),   // sariq
        new Color32(140, 40, 245, 255),  // binafsha
        new Color32(30, 200, 235, 255)   // moviy
    };

    enum State { Menu, Playing, Paused, Over }

    State state;
    Camera cam;
    Ball ball;
    LevelSpawner level;
    UIManager ui;
    int score;
    bool started;

    public SoundManager Sound { get; private set; }
    public bool IsPlaying => state == State.Playing;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;

        cam = Camera.main;
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(24, 24, 32, 255);

        Sound = gameObject.AddComponent<SoundManager>();
        level = gameObject.AddComponent<LevelSpawner>();
        ui = gameObject.AddComponent<UIManager>();
        ui.Setup(this);
    }

    void Start()
    {
        ShowMenu();
    }

    public void ShowMenu()
    {
        Time.timeScale = 1f;
        state = State.Menu;
        ClearBall();
        level.ResetLevel();
        MoveCamera(0f);
        ui.ShowMenu(PlayerPrefs.GetInt("best", 0));
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        score = 0;
        started = false;
        ClearBall();
        level.ResetLevel();
        MoveCamera(0f);

        var ballObject = new GameObject("Ball");
        ballObject.transform.position = new Vector3(0f, -3f, 0f);
        ball = ballObject.AddComponent<Ball>();
        ball.Setup(this);

        state = State.Playing;
        ui.ShowHud();
    }

    public void Pause()
    {
        if (state != State.Playing) return;
        state = State.Paused;
        Time.timeScale = 0f;
        ui.ShowPause();
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        state = State.Playing;
        ui.ResumeHud();
    }

    public void AddScore()
    {
        score++;
        ui.SetScore(score);
        Sound.Star();
    }

    public void PlaySwitch() => Sound.Change();

    public void Lose()
    {
        if (state != State.Playing) return;
        state = State.Over;
        Sound.Lose();
        Explode(ball.transform.position);
        ClearBall();

        int best = PlayerPrefs.GetInt("best", 0);
        bool record = score > best;
        if (record)
        {
            best = score;
            PlayerPrefs.SetInt("best", best);
            PlayerPrefs.Save();
        }
        ui.ShowGameOver(score, best, record);
    }

    void Update()
    {
        // Ekran kengligi tor telefonlarda ham to'siqlar sig'ishi kerak.
        cam.orthographicSize = Mathf.Max(8f, 3.4f / cam.aspect);

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (state == State.Playing) Pause();
            else if (state == State.Paused) Resume();
        }

        if (state != State.Playing) return;

        if (TappedThisFrame())
        {
            started = true;
            ui.HideHint();
            ball.Jump();
            Sound.Jump();
        }

        // Boshlang'ich holatdan pastga tushsa yoki ekrandan chiqsa, o'yin tugaydi.
        if (started && ball.transform.position.y < cam.transform.position.y - cam.orthographicSize)
            Lose();
    }

    void LateUpdate()
    {
        if (state != State.Playing || ball == null) return;

        // Kamera faqat yuqoriga harakatlanadi.
        if (ball.transform.position.y > cam.transform.position.y)
            MoveCamera(ball.transform.position.y);
        level.UpdateLevel(cam.transform.position.y, score);
    }

    bool TappedThisFrame()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) return true;

        Pointer pointer = Pointer.current;
        return pointer != null && pointer.press.wasPressedThisFrame
            && !ui.IsOverPauseButton(pointer.position.ReadValue());
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && ui != null) Pause();
    }

    void MoveCamera(float y)
    {
        cam.transform.position = new Vector3(0f, y, -10f);
    }

    void ClearBall()
    {
        if (ball == null) return;
        ball.gameObject.SetActive(false);
        Destroy(ball.gameObject);
        ball = null;
    }

    void Explode(Vector3 position)
    {
        for (int i = 0; i < 20; i++)
        {
            var piece = new GameObject("Piece");
            piece.transform.position = position;
            var view = piece.AddComponent<SpriteRenderer>();
            view.sprite = ShapeFactory.Circle(0.16f);
            view.color = Colors[i % Colors.Length];
            view.sortingOrder = 6;
            piece.AddComponent<Particle>().velocity = Random.insideUnitCircle * 8f;
        }
    }
}
