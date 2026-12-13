using UnityEngine;

// To'siqning bitta rangli bo'lagi.
public class ColorPart : MonoBehaviour
{
    public int colorIndex;
}

// Yulduz yoki rang almashtirgich.
public class Pickup : MonoBehaviour
{
    public bool isSwitcher;
}

// Doimiy aylanish.
public class Rotator : MonoBehaviour
{
    public float degreesPerSecond;

    void Update()
    {
        transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
    }
}

// Gorizontal harakatlanib, chetdan qayta chiqadigan bo'lak.
public class Slider2D : MonoBehaviour
{
    public float speed;
    public float limit;

    void Update()
    {
        Vector3 p = transform.localPosition;
        p.x += speed * Time.deltaTime;
        if (p.x > limit) p.x -= limit * 2f;
        if (p.x < -limit) p.x += limit * 2f;
        transform.localPosition = p;
    }
}

// Shar portlaganda uchadigan zarracha.
public class Particle : MonoBehaviour
{
    public Vector2 velocity;
    float life = 1f;

    void Update()
    {
        velocity.y -= 12f * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
    }
}
