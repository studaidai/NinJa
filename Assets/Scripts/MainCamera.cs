using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public Transform PT;
    public Transform CT;
    public Vector2 distance;
    // Start is called before the first frame update
    void Start()
    {
        CT = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
