using UnityEngine;

/// <summary>
/// 挂在敌人身上：碰到玩家时扣玩家的生命值。
/// 需要敌人身上有 Collider2D + Rigidbody2D，玩家身上有 HealthSystem 并且 Tag 是 Player。
/// </summary>
public class EnemyAttract : MonoBehaviour
{
    [Header("对玩家造成的伤害")]
    public float damage = 10f;        // 每次碰到玩家扣多少血
    public float damageInterval = 1f; // 贴着玩家时，每隔多久再扣一次

    private float nextDamageTime;     // 下一次允许造成伤害的时间

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    // 检查撞到的是不是玩家，是就让玩家的生命系统扣血
    private void TryDamage(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // 只对玩家生效
        if (Time.time < nextDamageTime) return;  // 还在冷却中

        HealthSystem health = other.GetComponent<HealthSystem>();
        if (health == null) return;

        nextDamageTime = Time.time + damageInterval;
        health.TakeDamage(damage);
    }
}
