using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("Layout")]
    public Vector2 origin = new Vector2(200f, 200f);
    public float size = 60f;
    public int obstacles = 34;
    public bool teleportPlayer = true;

    [Header("Optional art (leave empty for procedural)")]
    public GameObject[] obstaclePrefabs;

    private Sprite _ground, _wall, _block;

    private void Start()
    {
        _ground = MakeChecker(64, new Color(0.11f, 0.12f, 0.13f), new Color(0.14f, 0.15f, 0.16f));
        _wall = MakeSolid(new Color(0.34f, 0.29f, 0.26f));
        _block = MakeSolid(new Color(0.24f, 0.21f, 0.19f));

        BuildGround();
        BuildWalls();
        BuildObstacles();
        if (teleportPlayer) TeleportPlayer();
    }

    private void BuildGround()
    {
        var go = new GameObject("Ground");
        go.transform.position = origin;
        go.transform.localScale = new Vector3(size, size, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _ground;
        sr.sortingOrder = -1000;
    }

    private void BuildWalls()
    {
        float h = size * 0.5f;
        Wall("WallTop", origin + new Vector2(0f, h), new Vector2(size, 1f));
        Wall("WallBottom", origin + new Vector2(0f, -h), new Vector2(size, 1f));
        Wall("WallLeft", origin + new Vector2(-h, 0f), new Vector2(1f, size));
        Wall("WallRight", origin + new Vector2(h, 0f), new Vector2(1f, size));
    }

    private void Wall(string name, Vector2 pos, Vector2 sz)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(sz.x, sz.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _wall;
        sr.sortingOrder = -50;
        var bc = go.AddComponent<BoxCollider2D>();
        bc.size = Vector2.one;
    }

    private void BuildObstacles()
    {
        for (int i = 0; i < obstacles; i++)
        {
            float x = Random.Range(-size * 0.45f, size * 0.45f);
            float y = Random.Range(-size * 0.45f, size * 0.45f);
            if (new Vector2(x, y).magnitude < 4f) continue;

            Vector2 pos = origin + new Vector2(x, y);
            if (obstaclePrefabs != null && obstaclePrefabs.Length > 0)
            {
                var prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
                if (prefab != null)
                {
                    Instantiate(prefab, pos, Quaternion.identity);
                    continue;
                }
            }

            float w = Random.Range(0.7f, 2.6f);
            float hh = Random.Range(0.7f, 2.6f);
            var go = new GameObject("Obstacle");
            go.transform.position = pos;
            go.transform.localScale = new Vector3(w, hh, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _block;
            sr.sortingOrder = -40;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = Vector2.one;
        }
    }

    private void TeleportPlayer()
    {
        var mv = FindFirstObjectByType<Player.Movement>();
        if (mv == null) return;
        mv.transform.position = origin;
        var rb = mv.GetComponent<Rigidbody2D>();
        if (rb != null) rb.position = origin;
    }

    private static Sprite MakeSolid(Color c) => MakeChecker(4, c, c);

    private static Sprite MakeChecker(int px, Color a, Color b)
    {
        var tex = new Texture2D(px, px, TextureFormat.RGBA32, false);
        var cols = new Color[px * px];
        for (int y = 0; y < px; y++)
            for (int x = 0; x < px; x++)
                cols[y * px + x] = (((x / 4) + (y / 4)) % 2 == 0) ? a : b;
        tex.SetPixels(cols);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(tex, new Rect(0, 0, px, px), new Vector2(0.5f, 0.5f), px);
    }
}
