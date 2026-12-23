using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab;  
    public int count = 3;           
    public float radius = 6f;       
    public float minRadius = 1f;    


    public GameObject door;        
    public bool doorStartsClosed = false; 
    public float closeDelay = 0.6f;       

    private readonly List<GameObject> aliveEnemies = new List<GameObject>(); 
    private bool doorOpened = false;

    public GameObject winText;
    public GameObject nextStepText;

    private void Start()
    {
        if (door != null) door.SetActive(doorStartsClosed);
    }


    public void SpawnEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner：" + name + " 没有指定 enemyPrefab！", this);
            return;
        }

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f); 

            float dist = Mathf.Sqrt(Mathf.Lerp(minRadius * minRadius, radius * radius, Random.value));
            Vector3 pos = transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * dist;

            aliveEnemies.Add(Instantiate(enemyPrefab, pos, Quaternion.identity));
        }

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!aliveEnemies.Contains(enemy)) aliveEnemies.Add(enemy);
        }

        if (door != null && !doorOpened) StartCoroutine(CloseDoorLater());
    }

    private IEnumerator CloseDoorLater()
    {
        yield return new WaitForSeconds(closeDelay);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        while (player != null && door != null &&
               Vector2.Distance(player.transform.position, door.transform.position) < 1.5f)
        {
            yield return null;
        }

        if (door != null && !doorOpened) door.SetActive(true);
    }

    private void Update()
    {
        if (doorOpened || door == null) return; 
        if (aliveEnemies.Count == 0) return;    

        aliveEnemies.RemoveAll(enemy => enemy == null); 
        if (aliveEnemies.Count == 0) OpenDoor();        
    }

    private void OpenDoor()
    {
        doorOpened = true;
        door.SetActive(false);
        Debug.Log("怪物已全部消灭，门已打开！");
        StartCoroutine(ShowWinSequence());
    }

    private IEnumerator ShowWinSequence()
    {
        winText.SetActive(true);           

        yield return null;                 

        Animator anim = winText.GetComponent<Animator>();
        if (anim != null)
        {
            float length = anim.GetCurrentAnimatorStateInfo(0).length; 
            yield return new WaitForSeconds(length);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }

        if (nextStepText != null) nextStepText.SetActive(true); // 动画播完再显示nextstep
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minRadius);
    }
}
