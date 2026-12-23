using UnityEngine;

public class MouseControlledOrbit : MonoBehaviour
{
    [Header("中心点")]
    public Transform centerPoint;   // 旋转中心（比如玩家）

    [Header("轨道设置")]
    public float orbitRadius = 1f;      // 武器距离中心点的半径
    public float rotationSmooth = 15f;  // 旋转平滑速度，越大越跟手
    public float angleOffset = 0f;      // 角度偏移，用于校准

    private Camera mainCamera;
    private float currentAngle;

    void Start()
    {
        mainCamera = Camera.main;
        if (centerPoint == null)
            centerPoint = transform.parent;
        currentAngle = 0f;
    }

    void Update()
    {
        if (centerPoint == null || mainCamera == null) return;

        // 1. 鼠标屏幕坐标转世界坐标
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        // 2. 计算鼠标相对中心点的方向
        Vector2 direction = (Vector2)(mouseWorld - centerPoint.position);

        // 3. 算出目标角度（弧度转角度）
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + angleOffset;

        // 4. 平滑插值当前角度
        currentAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSmooth * Time.deltaTime);

        // 5. 用角度 + 半径算出武器在圆周上的位置
        float rad = currentAngle * Mathf.Deg2Rad;
        float x = centerPoint.position.x + Mathf.Cos(rad) * orbitRadius;
        float y = centerPoint.position.y + Mathf.Sin(rad) * orbitRadius;
        transform.position = new Vector3(x, y, centerPoint.position.z);

        // 6. 武器朝向：枪口朝外（背离中心）
        transform.rotation = Quaternion.Euler(0f, 0f, currentAngle);
    }
}