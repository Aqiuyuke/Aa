using UnityEngine;
using System;

/// <summary>
/// 玩家发出噪声事件：例如跑步、跳跃、交互时调用 PlayerNoiseEmitter.EmitNoise(pos, intensity)
/// Ghost 的 AdvancedGhostAI 订阅 OnNoiseEmitted
/// </summary>
public class PlayerNoiseEmitter : MonoBehaviour
{
    public static event Action<Vector3, float> OnNoiseEmitted;

    public static void EmitNoise(Vector3 position, float intensity = 1f)
    {
        OnNoiseEmitted?.Invoke(position, Mathf.Clamp01(intensity));
    }
}
