using System.Collections.Generic;
using UnityEngine;

// To'siqlar, yulduzlar va rang almashtirgichlarni yaratadi.
public class LevelSpawner : MonoBehaviour
{
    const float Spacing = 8f;
    const float Thickness = 0.4f;

    readonly List<GameObject> spawned = new List<GameObject>();
    float nextY;
    int count;

    public void ResetLevel()
    {
        foreach (GameObject item in spawned)
            if (item != null) { item.SetActive(false); Destroy(item); }
        spawned.Clear();
        nextY = 2f;
        count = 0;
        UpdateLevel(0f, 0);
    }

    // Kamera yuqoriga chiqqan sari yangi to'siqlar qo'shiladi.
    public void UpdateLevel(float cameraY, int score)
    {
        while (nextY < cameraY + 20f) SpawnNext(score);

        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            if (spawned[i] == null) { spawned.RemoveAt(i); continue; }
            if (spawned[i].transform.position.y < cameraY - 14f)
            {
                Destroy(spawned[i]);
                spawned.RemoveAt(i);
            }
        }
    }

    void SpawnNext(int score)
    {
        // Ochko oshgani sari tezlik ortadi.
        float speed = Mathf.Min(70f + score * 4f, 140f);
        float direction = Random.value < 0.5f ? 1f : -1f;

        int type = count < 4 ? count : Random.Range(0, 4);
        var position = new Vector2(0f, nextY);

        if (type == 0) CreateRing(position, speed * direction);
        else if (type == 1) CreateSquare(position, speed * 0.8f * direction);
        else if (type == 2) CreateBars(position, speed / 30f * direction);
        else CreateCross(position, speed * 1.1f);

        CreateStar(position);
        CreateSwitcher(position + Vector2.up * (Spacing * 0.5f));

        nextY += Spacing;
        count++;
    }

    GameObject CreateRoot(string name, Vector2 position)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        var body = root.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        spawned.Add(root);
        return root;
    }

    GameObject CreatePart(Transform parent, string key, Vector2[] shape, Vector2[] hitPoints, int colorIndex)
    {
        var part = new GameObject("Part");
        part.transform.SetParent(parent, false);

        var view = part.AddComponent<SpriteRenderer>();
        view.sprite = ShapeFactory.Stroke(key, shape, Thickness);
        view.color = GameManager.Colors[colorIndex];

        var edge = part.AddComponent<EdgeCollider2D>();
        edge.points = hitPoints;
        edge.edgeRadius = Thickness * 0.45f;
        edge.isTrigger = true;

        part.AddComponent<ColorPart>().colorIndex = colorIndex;
        return part;
    }

    static Vector2[] Arc(float radius, float from, float to)
    {
        var points = new Vector2[17];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = Mathf.Lerp(from, to, i / 16f) * Mathf.Deg2Rad;
            points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
        return points;
    }

    // 1-tur: to'rt rangli aylanuvchi halqa.
    void CreateRing(Vector2 position, float speed)
    {
        GameObject root = CreateRoot("Ring", position);
        for (int i = 0; i < 4; i++)
        {
            float from = i * 90f;
            CreatePart(root.transform, "arc" + i, Arc(2.2f, from, from + 90f), Arc(2.2f, from + 3f, from + 87f), i);
        }
        root.AddComponent<Rotator>().degreesPerSecond = speed;
    }

    // 2-tur: aylanuvchi kvadrat.
    void CreateSquare(Vector2 position, float speed)
    {
        GameObject root = CreateRoot("Square", position);
        const float s = 1.9f;
        Vector2[] corners = { new Vector2(s, s), new Vector2(-s, s), new Vector2(-s, -s), new Vector2(s, -s) };
        for (int i = 0; i < 4; i++)
        {
            Vector2 a = corners[i], b = corners[(i + 1) % 4];
            CreatePart(root.transform, "side" + i, new[] { a, b },
                new[] { Vector2.Lerp(a, b, 0.07f), Vector2.Lerp(a, b, 0.93f) }, i);
        }
        root.AddComponent<Rotator>().degreesPerSecond = speed;
    }

    // 3-tur: yonga suriluvchi rangli chiziq.
    void CreateBars(Vector2 position, float speed)
    {
        GameObject root = CreateRoot("Bars", position + Vector2.down * 1.5f);
        const float length = 2.4f;
        Vector2[] shape = { new Vector2(-length / 2f + 0.2f, 0f), new Vector2(length / 2f - 0.2f, 0f) };
        for (int i = 0; i < 8; i++)
        {
            GameObject part = CreatePart(root.transform, "bar", shape, shape, i % 4);
            part.transform.localPosition = new Vector3(-8.4f + i * length, 0f, 0f);
            var slider = part.AddComponent<Slider2D>();
            slider.speed = speed;
            slider.limit = length * 4f;
        }
    }

    // 4-tur: chetda aylanuvchi xoch.
    void CreateCross(Vector2 position, float speed)
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        GameObject root = CreateRoot("Cross", position + new Vector2(1.3f * side, -1.8f));
        for (int i = 0; i < 4; i++)
        {
            Vector2 dir = Quaternion.Euler(0f, 0f, i * 90f) * Vector2.right;
            CreatePart(root.transform, "arm" + i, new[] { dir * 0.1f, dir * 1.8f },
                new[] { dir * 0.35f, dir * 1.8f }, i);
        }
        root.AddComponent<Rotator>().degreesPerSecond = speed * side;
    }

    void CreateStar(Vector2 position)
    {
        GameObject star = CreateItem("Star", position, ShapeFactory.Star(0.4f), Color.white);
        star.AddComponent<Pickup>();
    }

    void CreateSwitcher(Vector2 position)
    {
        GameObject item = CreateItem("Switcher", position, ShapeFactory.Circle(0.6f), Color.white);
        item.AddComponent<Pickup>().isSwitcher = true;
        for (int i = 0; i < 4; i++)
        {
            var dot = new GameObject("Dot");
            dot.transform.SetParent(item.transform, false);
            dot.transform.localPosition = Quaternion.Euler(0f, 0f, i * 90f + 45f) * Vector2.right * 0.14f;
            var view = dot.AddComponent<SpriteRenderer>();
            view.sprite = ShapeFactory.Circle(0.24f);
            view.color = GameManager.Colors[i];
            view.sortingOrder = 2;
        }
        item.AddComponent<Rotator>().degreesPerSecond = 120f;
    }

    GameObject CreateItem(string name, Vector2 position, Sprite sprite, Color color)
    {
        var item = new GameObject(name);
        item.transform.position = position;
        var view = item.AddComponent<SpriteRenderer>();
        view.sprite = sprite;
        view.color = color;
        view.sortingOrder = 1;
        var circle = item.AddComponent<CircleCollider2D>();
        circle.radius = 0.3f;
        circle.isTrigger = true;
        spawned.Add(item);
        return item;
    }
}
