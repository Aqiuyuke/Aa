using UnityEngine;

/// <summary>
/// 简单的门：当调用 Interact() 时打开或关闭（旋转）。
/// 把此脚本挂在门对象上，并实现 IInteractable。
/// </summary>
public class Door : MonoBehaviour, IInteractable
{
    public float openAngle = 90f;
    public float speed = 3f;
    bool open = false;
    Quaternion closedRot, openRot;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        transform.localRotation = Quaternion.Slerp(transform.localRotation, open ? openRot : closedRot, Time.deltaTime * speed);
    }

    public void Interact()
    {
        open = !open;
    }
}
