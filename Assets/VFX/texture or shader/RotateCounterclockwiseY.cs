using UnityEngine;

/// <summary>
/// 控制物体以指定点为中心，绕Y轴进行逆时针公转
/// </summary>
public class RotateCounterclockwiseY : MonoBehaviour
{
    [Header("公转设置")]
    [Tooltip("公转中心（默认为世界原点）")]
    public Transform orbitCenter; // 公转中心点

    [Tooltip("公转半径模式")]
    public RadiusMode radiusMode = RadiusMode.UseInitialDistance;

    [Tooltip("固定公转半径（仅在FixedRadius模式下生效）")]
    [Range(0f, 100f)]
    public float fixedRadius = 5f;

    [Tooltip("公转速度（度/秒）")]
    [Range(10f, 360f)]
    public float orbitSpeed = 60f;

    [Tooltip("是否启用自转（可选）")]
    public bool enableSelfRotation = false;

    [Tooltip("自转速度（度/秒）")]
    [Range(10f, 360f)]
    public float selfRotationSpeed = 30f;

    // 存储初始距离（仅在UseInitialDistance模式下使用）
    private float initialRadius = 0f;
    // 当前角度（用于精确控制位置）
    private float currentAngle = 0f;

    // 半径模式枚举
    public enum RadiusMode
    {
        UseInitialDistance,  // 使用物体初始位置到中心点的距离
        FixedRadius          // 使用固定半径值
    }

    void Start()
    {
        // 如果未指定公转中心，默认使用世界原点
        if (orbitCenter == null)
        {
            Debug.LogWarning("未指定公转中心，将使用世界原点", this);
        }

        // 计算并存储初始半径
        Vector3 centerPos = orbitCenter != null ? orbitCenter.position : Vector3.zero;
        initialRadius = Vector3.Distance(transform.position, centerPos);
    }

    void Update()
    {
        // 计算公转中心位置
        Vector3 centerPos = orbitCenter != null ? orbitCenter.position : Vector3.zero;

        // 根据模式确定当前半径
        float currentRadius = radiusMode == RadiusMode.FixedRadius ? fixedRadius : initialRadius;

        // 更新角度（逆时针旋转）
        currentAngle -= orbitSpeed * Time.deltaTime;
        if (currentAngle < 0) currentAngle += 360f;

        // 使用三角函数计算新位置（保持高度不变）
        float radian = currentAngle * Mathf.Deg2Rad;
        float x = centerPos.x + currentRadius * Mathf.Cos(radian);
        float z = centerPos.z + currentRadius * Mathf.Sin(radian);
        float y = transform.position.y; // 保持当前高度不变

        // 设置新位置
        transform.position = new Vector3(x, y, z);

        // 使物体朝向公转方向（可选，取消注释启用）
        // transform.LookAt(centerPos + Vector3.up * transform.position.y);

        // 可选：自转功能
        if (enableSelfRotation)
        {
            transform.Rotate(0, selfRotationSpeed * Time.deltaTime, 0, Space.Self);
        }
    }
}