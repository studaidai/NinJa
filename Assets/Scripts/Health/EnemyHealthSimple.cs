using TMPro;
using UnityEngine;


public class EnemyHealthSimple : MonoBehaviour
{

    public float maxHealth = 40f;   
    public float currentHealth;     

    public RectTransform hpFill;    
    public TMP_Text hpValue;        

    private void Awake()
    {
        currentHealth = maxHealth; 

        RefreshHealthBar();
    }


    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0f) return; 

        currentHealth -= damage;

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
            return;
        }

        RefreshHealthBar();
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    // 按当前血量刷新填充条长度和百分比文字
    private void RefreshHealthBar()
    {
        float precentValue = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

        if (hpFill != null)
        {
            hpFill.anchorMax = new Vector2(precentValue, 1f);
        }

        if (hpValue != null)
        {
            hpValue.text = Mathf.CeilToInt(precentValue * 100f) + "%";
        }
    }
}
