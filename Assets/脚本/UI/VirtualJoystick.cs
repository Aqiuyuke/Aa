using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 简单的虚拟摇杆。需要一个背景 Image 和 handle Image。
/// 把这个脚本挂在摇杆根对象上，并把 background/handle 指定。
/// </summary>
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public Image background;
    public Image handle;
    [Range(0.1f, 1f)]
    public float handleRange = 0.6f;

    Vector2 input = Vector2.zero;
    public Vector2 Direction => input;

    void Start()
    {
        if (background == null || handle == null) Debug.LogError("VirtualJoystick: 请绑定 background 和 handle Image。");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(background.rectTransform, eventData.position, eventData.pressEventCamera, out pos)) return;
        pos.x = pos.x / background.rectTransform.sizeDelta.x;
        pos.y = pos.y / background.rectTransform.sizeDelta.y;

        input = new Vector2(pos.x * 2f, pos.y * 2f);
        input = (input.magnitude > 1.0f) ? input.normalized : input;

        handle.rectTransform.anchoredPosition = new Vector2(input.x * background.rectTransform.sizeDelta.x * handleRange,
                                                            input.y * background.rectTransform.sizeDelta.y * handleRange);
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        handle.rectTransform.anchoredPosition = Vector2.zero;
    }
}