using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerControl : MonoBehaviour
{
    public float speed = 3f;
     
    //public Collider2D cd;
    public Rigidbody2D rb;

    public GameObject bulletPrefab;

    public Transform firePoint;
    public Vector2 fireOffset = new Vector2(0.4f, 0f); // 自动创建发射点时的偏移（相对玩家）

    public Camera mainCamera;

    public float moveX;

    public float moveY;

    private Animator anim;

    public SpriteRenderer[] allSprites;

    public GameObject ShuriKen;

    public BulletControl bc;

    public int maxBulletCount = 5;  

    private readonly List<GameObject> bulletPool = new List<GameObject>(); 

    public int AvailableBulletCount
    {
        get
        {
            int count = 0;
            foreach (GameObject bullet in bulletPool)
            {
                if (bullet != null && !bullet.activeSelf) count++;
            }
            return count;
        }
    }

    private Vector2 lookDirection = new Vector2(1, 0);
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (firePoint == null || !firePoint.IsChildOf(transform))
        {
            firePoint = transform.Find("FirePoint"); 
        }
        if (firePoint == null)
        {
            firePoint = new GameObject("FirePoint").transform;
            firePoint.SetParent(transform, false);
            firePoint.localPosition = fireOffset;
        }

        BuildBulletPool(); 
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        Vector2 moveVector = new Vector2(moveX, moveY);
        if( moveVector.x != 0 || moveVector.y != 0)
        {
            lookDirection = moveVector;
        }
        //===============================动画===========================
        anim.SetFloat("Move.X", moveX);
        anim.SetFloat("Move.Y", moveY);
        if (moveX < 0)
        {
            foreach (var spr in allSprites)
            {
                spr.flipX = true;
            }
        }
        else if (moveX > 0)
        {
            foreach (var spr in allSprites)
            {
                spr.flipX = false;
            }
        }
        //==================发射===========================
        if (Input.GetMouseButtonDown(0))
        {
/*            GameObject bullet = Instantiate(ShuriKen, rb.position, Quaternion.identity);
            BulletControl bc = bullet.GetComponent<BulletControl>();
            if (bc != null)
            {
                //bc.Fire(lookDirection, 300f);
                bc.Shoot();
            }*/
            Shoot();
        }

    }
    private void FixedUpdate()
    {
       //===============================移动===========================
        Vector2 yidongfangxiang = rb.position;
        yidongfangxiang.x += moveX * speed * Time.fixedDeltaTime;
        yidongfangxiang.y += moveY * speed * Time.fixedDeltaTime;
        rb.MovePosition(yidongfangxiang);
    }
    public void Shoot()
    {
        if (firePoint == null || mainCamera == null)
        {
            Debug.Log("未获取firePoint或mainCamera");
            return;
        }

        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f)
        );

        // 鼠标的方向向量
        Vector2 direction = (Vector2)(mouseWorldPos - firePoint.position);

        // 保证子弹速度一致
        direction.Normalize();

        if (direction == Vector2.zero)
        {
            Debug.Log("direction为0");
            return;
        }


        // 从对象池里取一发
        GetBullet(firePoint.position, direction * 7f);

    }

    private void BuildBulletPool()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("没有指定 bulletPrefab，子弹池创建失败");
            return;
        }

        GameObject root = new GameObject("BulletPool"); 
        for (int i = 0; i < maxBulletCount; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, root.transform);
            bullet.SetActive(false);
            bulletPool.Add(bullet);
        }
    }

    private GameObject GetBullet(Vector3 position, Vector2 velocity)
    {
        GameObject bullet = null;

        foreach (GameObject b in bulletPool)
        {
            if (!b.activeSelf) 
            {
                bullet = b;
                break;
            }
        }

        if (bullet == null) return null; 

        bullet.transform.position = position;
        bullet.transform.rotation = Quaternion.identity;
        bullet.SetActive(true); 

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.velocity = velocity;
            bulletRb.angularVelocity = 0f;
        }
        return bullet;
    }
}

