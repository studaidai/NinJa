using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    public float speed = 2f;
    [Range(0f, 1f)]
    public float wanderFactor = 0.5f; //  Wander factor (0 = purely chases player, 1 = purely random wandering)
    public float minChangeTime = 0.5f;
    public float maxChangeTime = 2.0f;

    private float changeTimer;
    private Vector2 targetDirection;
    private Rigidbody2D rb;
    private GameObject player; // 用于缓存玩家对象

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 查找玩家对象（请确保你的玩家对象上挂载了 PlayerControl 脚本，或者名字是 "Player"）
        // 这里我们通过查找 PlayerControl 组件来定位玩家，更安全。
        PlayerControl playerScript = FindObjectOfType<PlayerControl>();
        if (playerScript != null)
        {
            player = playerScript.gameObject;
        }
        else
        {
            // 如果找不到，尝试通过名字查找
            player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("找不到玩家对象，敌人将只会无规律游荡。");
            }
        }

        // 初始化
        WanderAndChase();
        changeTimer = GetRandomChangeTime();
    }

    void FixedUpdate()
    {
        changeTimer -= Time.deltaTime;

        if (changeTimer < 0)
        {
            WanderAndChase();
            changeTimer = GetRandomChangeTime();
        }

        if (targetDirection != Vector2.zero)
        {
            // 使用 MovePosition 实现物理平滑移动
            Vector2 position = rb.position;
            position.x += targetDirection.x * speed * Time.deltaTime;
            position.y += targetDirection.y * speed * Time.deltaTime;
            rb.MovePosition(position);
        }
    }

    private void WanderAndChase()
    {
        Vector2 finalDirection = Vector2.zero;

        // 1. 计算指向玩家的追踪向量 (Chase)
        if (player != null)
        {
            finalDirection = ((Vector2)player.transform.position - rb.position).normalized;
        }

        // 2. 生成随机扰动向量 (Wander)
        // 使用 Random.insideUnitCircle 获取一个随机的二维单位向量
        Vector2 wanderVector = Random.insideUnitCircle.normalized;

        // 3. 将追踪向量和随机扰动向量混合
        // wanderFactor 越大，敌人越随机；wanderFactor 越小，敌人越倾向于追玩家
        finalDirection = Vector2.Lerp(finalDirection, wanderVector, wanderFactor);

        // 如果计算出的方向是零向量（例如玩家不存在且随机向量刚好抵消），则给一个默认方向
        targetDirection = finalDirection == Vector2.zero ? Vector2.right : finalDirection.normalized;
    }

    private float GetRandomChangeTime()
    {
        return Random.Range(minChangeTime, maxChangeTime);
    }
}