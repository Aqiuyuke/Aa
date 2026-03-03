using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 极简对象池：通过 Get/Return 管理实例化开销。
/// </summary>
public class SimplePool : MonoBehaviour
{
    public GameObject prefab;
    Queue<GameObject> pool = new Queue<GameObject>();

    public GameObject Get(Vector3 pos, Quaternion rot)
    {
        GameObject go;
        if (pool.Count == 0) go = Instantiate(prefab, pos, rot);
        else { go = pool.Dequeue(); go.transform.position = pos; go.transform.rotation = rot; go.SetActive(true); }
        return go;
    }

    public void Return(GameObject go)
    {
        go.SetActive(false);
        pool.Enqueue(go);
    }
}