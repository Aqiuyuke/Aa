using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 更详细的 UIDebugger：打印 results.Count，并列出每个 RaycastResult 的 GameObject 名称与完整层级路径
/// 挂在包含 GraphicRaycaster 的 Canvas 上
/// </summary>
public class UIDebugger : MonoBehaviour
{
    public GraphicRaycaster raycaster; // 可留空（会自动尝试获取）
    public EventSystem eventSystem; // 可留空（会使用 EventSystem.current）

    void Start()
    {
        Debug.Log("[UIDebugger] Start()");
        if (raycaster == null)
        {
            raycaster = GetComponent<GraphicRaycaster>();
            Debug.Log("[UIDebugger] auto-get raycaster: " + (raycaster != null));
        }
        if (eventSystem == null)
        {
            eventSystem = EventSystem.current;
            Debug.Log("[UIDebugger] auto-get eventSystem: " + (eventSystem != null));
        }
    }

    void Update()
    {
        if (!Application.isPlaying) return;

        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[UIDebugger] MouseButtonDown at " + Input.mousePosition);
            DebugUIAtPosition(Input.mousePosition);
        }

        if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
        {
            Debug.Log("[UIDebugger] Touch Began at " + Input.touches[0].position);
            DebugUIAtPosition(Input.touches[0].position);
        }
    }

    void DebugUIAtPosition(Vector2 screenPos)
    {
        if (eventSystem == null)
        {
            Debug.LogWarning("[UIDebugger] eventSystem is null");
            return;
        }
        if (raycaster == null)
        {
            Debug.LogWarning("[UIDebugger] raycaster is null");
            return;
        }

        PointerEventData ped = new PointerEventData(eventSystem);
        ped.position = screenPos;

        List<RaycastResult> results = new List<RaycastResult>();
        raycaster.Raycast(ped, results);

        Debug.Log($"[UIDebugger] 指针位置 {screenPos} 下的 UI 元素 数量 = {results.Count}");

        if (results.Count == 0)
        {
            Debug.Log("[UIDebugger] 没有 UI 被检测到在该位置");
            return;
        }

        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            string path = GetGameObjectPath(r.gameObject);
            Debug.Log($"[{i}] name='{r.gameObject.name}' path='{path}' depth={r.depth} module={r.module} screenPos={r.screenPosition}");
        }
    }

    string GetGameObjectPath(GameObject go)
    {
        if (go == null) return "(null)";
        string path = go.name;
        Transform t = go.transform.parent;
        while (t != null)
        {
            path = t.name + "/" + path;
            t = t.parent;
        }
        return path;
    }
}