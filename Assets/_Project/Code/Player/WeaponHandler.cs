using System.Collections;
using UnityEngine;

namespace Player
{
    public class WeaponHandler : MonoBehaviour
    {
        [SerializeField] private WeaponSO _currentWeapon;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _autoAimRadius = 30f;

        private WeaponSO[] _inventory = new WeaponSO[0];
        private int _index;
        private int _ammo;
        private int _reserve;
        private float _cooldown;
        private bool _reloading;
        private Coroutine _reloadRoutine;
        private Camera _cam;
        private PlayerAnimation _anim;
        private Sprite _tracerSprite;

        public WeaponSO Current => _currentWeapon;
        public int Ammo => _ammo;
        public int Reserve => _reserve;
        public bool Reloading => _reloading;

        public string GetWeaponName() => _currentWeapon != null ? _currentWeapon.weaponName : "";
        public string GetWeaponType() => _currentWeapon != null ? _currentWeapon.type : "";

        private void Awake()
        {
            _cam = Camera.main;
            _anim = GetComponent<PlayerAnimation>();

            var loaded = Resources.LoadAll<WeaponSO>("Weapons");
            if (loaded != null && loaded.Length > 0) _inventory = loaded;
            if (_inventory.Length == 0 && _currentWeapon != null) _inventory = new[] { _currentWeapon };

            _index = System.Array.IndexOf(_inventory, _currentWeapon);
            if (_index < 0) _index = 0;
            if (_inventory.Length > 0) Equip(_inventory[_index]);
        }

        private void Update()
        {
            HandleSwitch();
            if (_reloading) return;

            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.R)) Reload();
            if (_currentWeapon == null) return;

            bool down = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);
            bool held = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
            bool want = _currentWeapon.fireMode == FireMode.Auto ? held : down;
            if (want) TryFire();
        }

        private void HandleSwitch()
        {
            if (_inventory.Length == 0) return;
            for (int i = 0; i < Mathf.Min(9, _inventory.Length); i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { _index = i; Equip(_inventory[i]); return; }
            }
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.1f)
            {
                _index = (_index + (scroll > 0 ? 1 : -1) + _inventory.Length) % _inventory.Length;
                Equip(_inventory[_index]);
            }
        }

        public void EquipWeapon(WeaponSO weapon) => Equip(weapon);

        private void Equip(WeaponSO w)
        {
            if (w == null) return;
            _currentWeapon = w;
            _ammo = w.magSize;
            _reserve = w.reserveAmmo;
            _reloading = false;
            if (_reloadRoutine != null) { StopCoroutine(_reloadRoutine); _reloadRoutine = null; }
            if (_anim != null) _anim.SetWeaponController(AnimIndex(w));
        }

        private static int AnimIndex(WeaponSO w)
        {
            switch (w.type)
            {
                case "Pistol": return 0;
                case "Deagle": return 1;
                case "AK": return 2;
                case "Mashinegun": return 3;
                case "Sniper": return 4;
                default: return 3;
            }
        }

        private void TryFire()
        {
            if (_cooldown > 0f) return;
            if (_ammo <= 0)
            {
                if (_reserve > 0) Reload();
                return;
            }
            Fire();
        }

        private void Fire()
        {
            var w = _currentWeapon;
            _ammo--;
            _cooldown = 1f / Mathf.Max(0.1f, w.fireRate);
            if (_anim != null) _anim.Shoot();

            Vector2 origin = _muzzle != null ? (Vector2)_muzzle.position : (Vector2)transform.position;
            Vector2 baseDir = AimDirection();
            int pellets = Mathf.Max(1, w.pellets);

            for (int p = 0; p < pellets; p++)
            {
                float spread = Random.Range(-w.spreadDeg, w.spreadDeg);
                Vector2 dir = Rotate(baseDir, spread);
                Vector2 point = origin + dir * w.range;

                var hits = Physics2D.RaycastAll(origin, dir, w.range);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (var h in hits)
                {
                    if (h.collider == null || h.collider.isTrigger) continue;
                    if (h.collider.transform.IsChildOf(transform)) continue;
                    point = h.point;
                    var z = h.collider.GetComponent<ZombieAI>();
                    if (z != null) z.TakeDamage(w.damage);
                    break;
                }

                if (w.aoeRadius > 0f)
                {
                    foreach (var c in Physics2D.OverlapCircleAll(point, w.aoeRadius))
                    {
                        if (c == null || c.isTrigger) continue;
                        var z = c.GetComponent<ZombieAI>();
                        if (z != null) z.TakeDamage(w.damage);
                    }
                }

                SpawnTracer(origin, point);
            }

            if (w.fireSound != null) AudioSource.PlayClipAtPoint(w.fireSound, origin);
            if (_ammo <= 0 && _reserve > 0) Reload();
        }

        private Vector2 AimDirection()
        {
            if (Input.mousePresent && _cam != null)
            {
                Vector2 mp = _cam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 d = mp - (Vector2)transform.position;
                if (d.sqrMagnitude > 0.0001f) return d.normalized;
            }
            var z = NearestZombie();
            if (z != null) return ((Vector2)z.transform.position - (Vector2)transform.position).normalized;
            return transform.right;
        }

        private ZombieAI NearestZombie()
        {
            ZombieAI best = null;
            float bd = _autoAimRadius;
            foreach (var z in FindObjectsByType<ZombieAI>(FindObjectsSortMode.None))
            {
                float d = Vector2.Distance(transform.position, z.transform.position);
                if (d < bd) { bd = d; best = z; }
            }
            return best;
        }

        private static Vector2 Rotate(Vector2 v, float deg)
        {
            float r = deg * Mathf.Deg2Rad;
            float c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }

        private void SpawnTracer(Vector2 a, Vector2 b)
        {
            if (_tracerSprite == null) _tracerSprite = MakeUnitSprite(Color.white);
            var go = new GameObject("tracer");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _tracerSprite;
            sr.color = new Color(1f, 0.9f, 0.35f, 1f);
            sr.sortingOrder = 999;
            Vector2 d = b - a;
            go.transform.position = a + d * 0.5f;
            go.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            go.transform.localScale = new Vector3(Mathf.Max(0.05f, d.magnitude), 0.06f, 1f);
            Destroy(go, 0.06f);
        }

        private static Sprite MakeUnitSprite(Color c)
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var cols = new Color[16];
            for (int i = 0; i < cols.Length; i++) cols[i] = c;
            tex.SetPixels(cols); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        private void Reload()
        {
            if (_reloading || _currentWeapon == null) return;
            if (_ammo >= _currentWeapon.magSize || _reserve <= 0) return;
            _reloadRoutine = StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            _reloading = true;
            if (_currentWeapon.reloadSound != null)
                AudioSource.PlayClipAtPoint(_currentWeapon.reloadSound, transform.position);
            yield return new WaitForSeconds(_currentWeapon.reloadTime);
            int take = Mathf.Min(_currentWeapon.magSize - _ammo, _reserve);
            _ammo += take;
            _reserve -= take;
            _reloading = false;
            _reloadRoutine = null;
        }

        public void Attack() { if (_currentWeapon != null) TryFire(); }
    }
}
