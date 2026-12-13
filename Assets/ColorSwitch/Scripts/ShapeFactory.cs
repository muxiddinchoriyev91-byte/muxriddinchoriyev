using System.Collections.Generic;
using UnityEngine;

// Barcha rasmlarni kod yordamida chizadi, tashqi rasm fayllari kerak emas.
public static class ShapeFactory
{
    const float PixelsPerUnit = 64f;
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Nuqtalar bo'ylab qalin chiziq (yoy, tomon, doira).
    public static Sprite Stroke(string key, Vector2[] points, float thickness)
    {
        if (cache.TryGetValue(key, out Sprite found)) return found;

        float half = thickness * 0.5f;
        Vector2 min = points[0], max = points[0];
        foreach (Vector2 p in points)
        {
            min = Vector2.Min(min, p);
            max = Vector2.Max(max, p);
        }
        min -= Vector2.one * (half + 0.05f);
        max += Vector2.one * (half + 0.05f);

        return Build(key, min, max, pos =>
        {
            float best = Vector2.Distance(pos, points[0]);
            for (int i = 1; i < points.Length; i++)
                best = Mathf.Min(best, DistanceToSegment(pos, points[i - 1], points[i]));
            return Mathf.Clamp01((half - best) * PixelsPerUnit + 0.5f);
        });
    }

    public static Sprite Circle(float diameter)
    {
        return Stroke("circle" + diameter, new[] { Vector2.zero }, diameter);
    }

    public static Sprite Star(float radius)
    {
        string key = "star" + radius;
        if (cache.TryGetValue(key, out Sprite found)) return found;

        var corners = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = (90f + i * 36f) * Mathf.Deg2Rad;
            float r = i % 2 == 0 ? radius : radius * 0.45f;
            corners[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
        }
        Vector2 size = Vector2.one * (radius + 0.05f);
        return Build(key, -size, size, pos => Inside(pos, corners) ? 1f : 0f);
    }

    static Sprite Build(string key, Vector2 min, Vector2 max, System.Func<Vector2, float> alpha)
    {
        int width = Mathf.CeilToInt((max.x - min.x) * PixelsPerUnit);
        int height = Mathf.CeilToInt((max.y - min.y) * PixelsPerUnit);
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Vector2 pos = min + new Vector2(x + 0.5f, y + 0.5f) / PixelsPerUnit;
                pixels[y * width + x] = new Color32(255, 255, 255, (byte)(alpha(pos) * 255f));
            }
        texture.SetPixels32(pixels);
        texture.Apply();

        var pivot = new Vector2(-min.x * PixelsPerUnit / width, -min.y * PixelsPerUnit / height);
        var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        cache[key] = sprite;
        return sprite;
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 0.0001f));
        return Vector2.Distance(p, a + ab * t);
    }

    static bool Inside(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                inside = !inside;
        }
        return inside;
    }
}
