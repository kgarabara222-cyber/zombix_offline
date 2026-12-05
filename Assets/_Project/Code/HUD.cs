using UnityEngine;

public class HUD : MonoBehaviour
{
    private Player.WeaponHandler _w;
    private Player.Stats _s;
    private ZombieSpawner _sp;
    private GUIStyle _style;

    private void Start()
    {
        _w = FindFirstObjectByType<Player.WeaponHandler>();
        _s = FindFirstObjectByType<Player.Stats>();
        _sp = FindFirstObjectByType<ZombieSpawner>();
    }

    private void OnGUI()
    {
        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            _style.normal.textColor = Color.white;
        }

        string line1 = _w != null ? _w.GetWeaponName() + "   " + _w.Ammo + "/" + _w.Reserve : "";
        string line2 = _s != null ? "HP " + _s.Hp + "/" + _s.MaxHp + "   LVL " + _s.Level : "";
        string line3 = _sp != null ? "WAVE " + _sp.Wave : "";

        GUI.Label(new Rect(18, 14, 600, 30), line1, _style);
        GUI.Label(new Rect(18, 42, 600, 30), line2, _style);
        GUI.Label(new Rect(18, 70, 600, 30), line3, _style);
        if (_w != null && _w.Reloading)
            GUI.Label(new Rect(18, 98, 600, 30), "RELOADING...", _style);
    }
}
