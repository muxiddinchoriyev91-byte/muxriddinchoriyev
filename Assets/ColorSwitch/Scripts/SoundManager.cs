using UnityEngine;

// Ovozlarni kod yordamida hosil qiladi.
public class SoundManager : MonoBehaviour
{
    AudioSource source;
    AudioClip jump, star, change, lose;

    public bool Enabled
    {
        get => PlayerPrefs.GetInt("sound", 1) == 1;
        set { PlayerPrefs.SetInt("sound", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        jump = Tone("jump", 420f, 620f, 0.08f);
        star = Tone("star", 880f, 1320f, 0.18f);
        change = Tone("change", 520f, 1040f, 0.15f);
        lose = Tone("lose", 300f, 80f, 0.45f);
    }

    public void Jump() => Play(jump, 0.35f);
    public void Star() => Play(star, 0.6f);
    public void Change() => Play(change, 0.5f);
    public void Lose() => Play(lose, 0.8f);

    void Play(AudioClip clip, float volume)
    {
        if (Enabled) source.PlayOneShot(clip, volume);
    }

    static AudioClip Tone(string name, float from, float to, float seconds)
    {
        const int rate = 44100;
        var data = new float[Mathf.CeilToInt(rate * seconds)];
        float phase = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / data.Length;
            phase += 2f * Mathf.PI * Mathf.Lerp(from, to, t) / rate;
            data[i] = Mathf.Sin(phase) * (1f - t) * 0.5f;
        }
        var clip = AudioClip.Create(name, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
