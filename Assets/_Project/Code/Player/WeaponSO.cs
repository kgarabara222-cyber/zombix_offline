using UnityEngine;

public enum FireMode { Single, Auto, Burst, Shotgun }

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class WeaponSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "Gun";
    public string type = "Mashinegun";

    [Header("Ballistics")]
    public FireMode fireMode = FireMode.Auto;
    public float fireRate = 8f;          // shots per second
    public int damage = 20;
    public float range = 20f;
    public int pellets = 1;              // shotgun > 1
    public float spreadDeg = 1.5f;
    public float aoeRadius = 0f;         // rpg

    [Header("Ammo")]
    public int magSize = 30;
    public int reserveAmmo = 180;
    public float reloadTime = 2f;

    [Header("Presentation")]
    public Sprite icon;
    public AudioClip fireSound;
    public AudioClip reloadSound;
}
