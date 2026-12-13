using UnityEngine;

// O'yinchi boshqaradigan shar.
public class Ball : MonoBehaviour
{
    const float JumpSpeed = 8.5f;
    const float Gravity = 2.8f;

    public int ColorIndex { get; private set; }

    GameManager game;
    Rigidbody2D body;
    SpriteRenderer view;

    public void Setup(GameManager manager)
    {
        game = manager;

        view = gameObject.AddComponent<SpriteRenderer>();
        view.sprite = ShapeFactory.Circle(0.5f);
        view.sortingOrder = 5;

        body = gameObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        var circle = gameObject.AddComponent<CircleCollider2D>();
        circle.radius = 0.22f;
        circle.isTrigger = true;

        SetColor(Random.Range(0, GameManager.Colors.Length));
    }

    public void SetColor(int index)
    {
        ColorIndex = index;
        view.color = GameManager.Colors[index];
    }

    public void Jump()
    {
        body.gravityScale = Gravity;
        body.linearVelocity = Vector2.up * JumpSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!game.IsPlaying) return;

        if (other.TryGetComponent(out Pickup pickup))
        {
            if (pickup.isSwitcher)
            {
                int next = (ColorIndex + Random.Range(1, GameManager.Colors.Length)) % GameManager.Colors.Length;
                SetColor(next);
                game.PlaySwitch();
            }
            else
            {
                game.AddScore();
            }
            pickup.gameObject.SetActive(false);
            Destroy(pickup.gameObject);
        }
        else if (other.TryGetComponent(out ColorPart part) && part.colorIndex != ColorIndex)
        {
            game.Lose();
        }
    }
}
