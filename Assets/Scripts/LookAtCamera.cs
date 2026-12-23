using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    void LateUpdate()
    {
        // 让 Canvas 始终面向主摄像机
        transform.forward = Camera.main.transform.forward;
    }
}
