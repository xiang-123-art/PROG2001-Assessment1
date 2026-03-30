using UnityEngine;

// 【重要！！！】脚本文件名必须叫：PlayerFullController.cs
// 文件名必须和类名完全一致，直接替换你之前的旧脚本即可
public class PlayerFullController : MonoBehaviour
{
    [Header("移动设置")]
    [Tooltip("点击一次按钮移动的距离")]
    public float singleMoveDistance = 0.5f;

    [Header("旋转设置")]
    [Tooltip("点击一次按钮旋转的角度")]
    public float singleRotateAngle = 45f;

    [Header("缩放设置")]
    [Tooltip("点击一次按钮缩放的幅度")]
    public float scaleStep = 0.2f;
    [Tooltip("模型最小缩放尺寸")]
    public float minScale = 0.5f;
    [Tooltip("模型最大缩放尺寸")]
    public float maxScale = 3f;

    // 记录模型初始状态（位置+旋转+大小），用于一键重置
    private Vector3 originalPos;
    private Quaternion originalRot;
    private Vector3 originalScale;

    void Start()
    {
        // 游戏启动时，自动记录模型的初始状态
        originalPos = transform.position;
        originalRot = transform.rotation;
        originalScale = transform.localScale;
    }

    // ====================== 移动功能（点一下动一下）======================
    public void MoveForward()
    {
        transform.Translate(Vector3.forward * singleMoveDistance);
    }

    public void MoveBack()
    {
        transform.Translate(Vector3.back * singleMoveDistance);
    }

    public void MoveLeft()
    {
        transform.Translate(Vector3.left * singleMoveDistance);
    }

    public void MoveRight()
    {
        transform.Translate(Vector3.right * singleMoveDistance);
    }

    // ====================== 旋转功能（点一下转一下）======================
    public void RotateLeft()
    {
        transform.Rotate(Vector3.up, singleRotateAngle);
    }

    public void RotateRight()
    {
        transform.Rotate(Vector3.up, -singleRotateAngle);
    }

    // ====================== 缩放功能（点一下变一下）======================
    public void ScaleUp()
    {
        if (transform.localScale.x < maxScale)
        {
            transform.localScale += Vector3.one * scaleStep;
        }
    }

    public void ScaleDown()
    {
        if (transform.localScale.x > minScale)
        {
            transform.localScale -= Vector3.one * scaleStep;
        }
    }

    // ====================== 一键重置功能（回到初始状态）======================
    public void ResetPlayer()
    {
        transform.position = originalPos;    // 重置位置
        transform.rotation = originalRot;    // 重置旋转
        transform.localScale = originalScale;// 重置大小
    }
}