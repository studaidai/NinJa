using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletControl : MonoBehaviour
{
    public Rigidbody2D rb;

    public GameObject bulletPrefab;

    public Transform firePoint;

    public float bulletDamage = 10f;
    public float lifeTime = 2f; // 存活时间：从池子里取出后活多久自动回收

    private Camera mainCamera;

    public float fireInterval = 0.3f;

    private float lastFireTime;
    // Start is called before the first frame update
    void Awake()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    // 每次从对象池取出时重新计时：活够 lifeTime 就隐藏自己，不再 Destroy
    private void OnEnable()
    {
        StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        yield return new WaitForSeconds(lifeTime);
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time - lastFireTime >= fireInterval)
        {
            lastFireTime = Time.time;
        }
    }
    public void Fire(Vector2 moveDirection, float moveForece)
    {
        rb.AddForce(moveDirection * moveForece);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyHealth enemyScript = collision.gameObject.GetComponent<EnemyHealth>();
        if (enemyScript != null)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                enemyScript.TakeDamage(bulletDamage);
            }
        }
        else if (collision.gameObject.tag == "Enemy")
        {
            // 没有血条，改用简易版生命值组件扣血
            EnemyHealthSimple simpleHealth = collision.gameObject.GetComponent<EnemyHealthSimple>();
            if (simpleHealth != null) simpleHealth.TakeDamage(bulletDamage);
        }
        gameObject.SetActive(false);
    }
/*     public void Shoot()
    {
        if (firePoint == null || mainCamera == null) {
            Debug.Log("未获取firePoint或mainCamera");
            return;
        }
            
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f)
        );

        // 玩家指向鼠标的方向向量
        Vector2 direction = (Vector2)(mouseWorldPos - firePoint.position);

        // 归一化，保证子弹速度一致
        direction.Normalize();

        if (direction == Vector2.zero)
        {
            Debug.Log("direction为0");
            return;
        }
            

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // 子弹需要有 Rigidbody2D
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = direction * 0.3f;
        }
        else Debug.Log("rb未获取");

        // 可选：让子弹朝向飞行方向
        *//*float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);*//*
    }*/
}
