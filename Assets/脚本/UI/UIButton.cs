using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 简单虚拟按键脚本，带日志便于调试
/// </summary>
public class UIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsPressed { get; private set; }
    public bool WasPressedThisFrame { get; private set; }

    void LateUpdate()
    {
        WasPressedThisFrame = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
        WasPressedThisFrame = true;
        Debug.Log($"[UIButton] OnPointerDown: {gameObject.name} frame={Time.frameCount}");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsPressed = false;
        Debug.Log($"[UIButton] OnPointerUp: {gameObject.name} frame={Time.frameCount}");
    }
}