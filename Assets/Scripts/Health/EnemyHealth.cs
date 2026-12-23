using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealth : MonoBehaviour
{
    public Slider sd;
    public Text lifeValue;
    public float maxHealth = 100f;
    private float currentHealth;
    public Transform EnemyPosition;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;// 初始化血量

        sd = GetComponentInChildren<Slider>();
        //EnemyPosition = GetComponent<Transform>();
    }
    void Update()
    {
       
    }

    // Update is called once per frame

    public void TakeDamage(float damage)
    {
        // 更新血条显示
        if (sd != null)
        {
            if (sd.value > 0)
            {
                Debug.Log("受到伤害");
                currentHealth -= damage;
                currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

                sd.value = currentHealth / maxHealth;

                lifeValue.text = currentHealth.ToString();
            }
            if (currentHealth <= 0 || sd.value <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
