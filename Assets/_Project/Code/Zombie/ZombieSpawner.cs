using System.Collections;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public static event System.Action Killed;
    public static void NotifyKilled() => Killed?.Invoke();

    public int baseCount = 6;
    public int perWave = 2;
    public float spawnRadius = 12f;
    public float waveDelay = 4f;
    public float zombieSpeed = 2.2f;
    public int zombieHp = 80;
    public Color zombieColor = new Color(0.45f, 0.75f, 0.35f, 1f);

    private int _wave;
    private int _alive;
    private bool _waiting;
    private Transform _player;
    private Sprite _sprite;

    public int Wave => _wave;

    private void Start()
    {
        Killed += OnKilled;
        _sprite = MakeZombieSprite();
        var mv = FindFirstObjectByType<Player.Movement>();
        if (mv != null) _player = mv.transform;
        NextWave();
    }

    private void OnDestroy() => Killed -= OnKilled;

    private void OnKilled()
    {
        _alive--;
        if (_alive <= 0 && !_waiting) StartCoroutine(Delay());
    }

    private IEnumerator Delay()
    {
        _waiting = true;
        yield return new WaitForSeconds(waveDelay);
        _waiting = false;
        NextWave();
    }

    private void NextWave()
    {
        _wave++;
        int n = baseCount + (_wave - 1) * perWave;
        _alive = n;
        for (int i = 0; i < n; i++) SpawnOne();
    }

    private void SpawnOne()
    {
        Vector3 center = _player != null ? _player.position : Vector3.zero;
        float ang = Random.Range(0f, Mathf.PI * 2f);
        float r = spawnRadius * Random.Range(0.85f, 1.15f);
        Vector3 pos = center + new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 0f);

        var go = new GameObject("Zombie");
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.7f, 1.3f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _sprite;
        sr.sortingOrder = 100;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.simulated = true;

        var ai = go.AddComponent<ZombieAI>();
        ai.maxHp = zombieHp + (_wave - 1) * 10;
        ai.speed = zombieSpeed + (_wave - 1) * 0.1f;
    }

    private Sprite MakeZombieSprite()
    {
        const int w = 12, h = 20;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var cols = new Color[w * h];
        var dark = new Color(zombieColor.r * 0.6f, zombieColor.g * 0.6f, zombieColor.b * 0.6f, 1f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool body = x >= 2 && x < w - 2 && y >= 3 && y < h - 1;
                bool head = x >= 3 && x < w - 3 && y >= h - 6;
                cols[y * w + x] = (body || head) ? zombieColor : dark;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), h);
    }
}
