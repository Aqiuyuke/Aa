using UnityEngine;

/// <summary>
/// 简单的玩家生命脚本，用于被鬼攻击时减血与触发 GameOver
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth I;
    public int maxHP = 3;
    public int hp;

    void Awake()
    {
        if (I == null) I = this;
        hp = maxHP;
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0)
        {
            hp = 0;
            GameManager.I?.GameOver();
        }
        FearSystem.I?.AddFear(0.4f * amount);
#if UNITY_ANDROID && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
    }
}
