using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class HealthSystem : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public float minHealth = 0f;

    [Header("音效")]
    public AudioClip hurtAudio; // 玩家受伤时播放的音效（在 Inspector 里选，不选就不播放）
    private Collider2D cd;

    [Header("死亡设置")]
    public GameObject failPanel;   // 失败界面，留空就不显示
    public float reloadDelay = 2f; // 死亡后多少秒重开本场景，<=0 表示不自动重开

    private bool isDead;           // 防止死亡逻辑重复执行
    //public AudioClip collectClip;

    // Start is called before the first frame update
    void Start()
    {
        cd = GetComponent<Collider2D>();
        currentHealth = maxHealth;
        HPBarControl.instance.UpdateBar(currentHealth, maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // 受到伤害：扣血、刷新血条；血量归零时进入死亡流程（供敌人碰撞等外部调用）
    public void TakeDamage(float damage)
    {
        if (isDead) return; // 已经死了就不再扣血

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, minHealth, maxHealth);

        // 玩家受伤音效
        if (hurtAudio != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlaySound(hurtAudio);
        }

        if (HPBarControl.instance != null)
        {
            HPBarControl.instance.UpdateBar(currentHealth, maxHealth);
        }

        Debug.Log($"受到伤害，血量-{damage},当前生命值为{currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 死亡：停掉玩家控制、显示失败界面、延迟重开场景
    private void Die()
    {
        isDead = true;
        Debug.Log("当前生命值为0，游戏结束");

        PlayerControl player = GetComponent<PlayerControl>();
        if (player != null) player.enabled = false; // 不能再移动/射击

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetFloat("Move.X", 0f); // 停掉走路动画，回到待机
            anim.SetFloat("Move.Y", 0f);
        }

        if (failPanel != null) failPanel.SetActive(true);

        if (reloadDelay > 0f)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    private IEnumerator ReloadRoutine()
    {
        // 用真实时间计时，即使暂停菜单把 timeScale 设成 0 也能正常倒计时
        yield return new WaitForSecondsRealtime(reloadDelay);

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"触碰到物体了{collision.gameObject.name}");

        IHealthModifier ihm = collision.GetComponent<IHealthModifier>();

        if (ihm == null) return;
        
        if (ihm.IsHeal())
        {
            if(currentHealth < maxHealth && currentHealth > 0)
            {
                currentHealth += ihm.GetValue();

                currentHealth = Mathf.Clamp(currentHealth, minHealth, maxHealth);

                AudioClip clip = ihm.Audio();

                HPBarControl.instance.UpdateBar(currentHealth, maxHealth);

                Debug.Log($"拾取到加血物品，血量+{ihm.GetValue()},当前生命值为{currentHealth}");

                Destroy(collision.gameObject);
                if (clip != null)
                {
                    AudioManager.instance.PlaySound(clip);
                }
            }
            else
            {
                Debug.Log($"当前生命值已满，无法拾取物品");
            }
            //AudioManager.instance.PlaySound(collectClip);

        }
        else
        {
            AudioManager.instance.PlaySound(ihm.Audio());

            TakeDamage(ihm.GetValue());
        }
        
/*        if (collision.tag == "Add")
        {
            if (currentHealth < maxHealth)
            {
                currentHealth += ah.addValue;
            }
        }
        if (collision.tag == "Sub")
        {
            if (currentHealth > minHealth)
            {
                currentHealth -= sh.subValue;
            }
        }*/
    }
/*    public static float Clamp(float maxHealth, float currentHealth, float minHealth)
    {
        if (currentHealth < minHealth)
        {
            currentHealth = minHealth;
        }
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        return currentHealth;
    }*/
}
