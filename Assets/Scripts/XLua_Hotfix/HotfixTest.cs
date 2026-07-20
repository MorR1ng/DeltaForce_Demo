using UnityEngine;
using XLua;

// 标记为需要热补丁的类
[Hotfix]
public class HotfixTest : MonoBehaviour
{
    // 标记为需要热补丁的方法
    [Hotfix]
    public int AddScore(int baseScore)
    {
        return baseScore + 1;
    }

    private void Start()
    {
        Debug.Log("初试分数：" + AddScore(10));
    }
}
