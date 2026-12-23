using UnityEngine;

/// <summary>
/// 挂在关卡入口的触发区上，只负责检测玩家是否经过。
/// 真正在哪里、生成多少怪，交给场景中央的 EnemySpawner 决定。
/// </summary>
public class CreateCheck : MonoBehaviour
{
    public EnemySpawner spawner;    // 场景中央的刷怪器，拖进来即可；不填会自动在场景里找

    private bool isCreated = false; // 只触发一次，防止玩家反复进出重复刷怪

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Player") return; // 不是玩家就不处理
        if (isCreated) return;                 // 已经触发过了就直接结束
        isCreated = true;

        if (spawner == null) spawner = FindObjectOfType<EnemySpawner>(); // 没指定就自动找
        if (spawner == null)
        {
            Debug.LogError("CreateCheck：场景里没找到 EnemySpawner！", this);
            return;
        }

        spawner.SpawnEnemies(); // 让刷怪器在它自己的位置周围生成怪
    }
}
