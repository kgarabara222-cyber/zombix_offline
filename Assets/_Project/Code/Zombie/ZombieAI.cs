using System.Collections;
using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    public int maxHp = 80;
    public float speed = 2.2f;
    public int damage = 10;
    public float attackRange = 1.1f;
    public float attackCooldown = 1f;
    public int expReward = 15;

    private int _hp;
    private float _atk;
    private Transform _player;
    private Player.Stats _stats;
    private SpriteRenderer _sr;

    private void Start()
    {
        _hp = maxHp;
        _sr = GetComponentInChildren<SpriteRenderer>();
        var mv = FindFirstObjectByType<Player.Movement>();
        if (mv != null)
        {
            _player = mv.transform;
            _stats = mv.GetComponent<Player.Stats>();
        }
    }

    private void Update()
    {
        if (_player == null) return;
        Vector2 to = (Vector2)_player.position - (Vector2)transform.position;
        float d = to.magnitude;
        if (d > attackRange)
        {
            transform.position += (Vector3)(to.normalized * speed * Time.deltaTime);
            if (_sr != null) _sr.flipX = to.x < 0f;
        }
        else
        {
            _atk -= Time.deltaTime;
            if (_atk <= 0f)
            {
                _atk = attackCooldown;
                if (_stats != null) _stats.TakeDamage(damage);
            }
        }
    }

    public void TakeDamage(int dmg)
    {
        _hp -= dmg;
        if (_sr != null) StartCoroutine(Flash());
        if (_hp <= 0) Die();
    }

    private IEnumerator Flash()
    {
        var c = _sr.color;
        _sr.color = new Color(1f, 0.3f, 0.3f, 1f);
        yield return new WaitForSeconds(0.05f);
        if (_sr != null) _sr.color = c;
    }

    private void Die()
    {
        if (_stats != null) _stats.AddExp(expReward);
        ZombieSpawner.NotifyKilled();
        Destroy(gameObject);
    }
}
