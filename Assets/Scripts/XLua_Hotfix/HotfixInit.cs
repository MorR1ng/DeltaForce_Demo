using UnityEngine;
using XLua;

public class HotfixInit : MonoBehaviour
{
    private LuaEnv luaEnv;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        luaEnv = new LuaEnv();
    }

    private void Start()
    {
        // 注入热补丁
        //Hotfix.HotfixInject();

        // 模拟从服务器下载的 Lua 脚本
        string luaScript = @"
            xlua.hotfix(
                CS.HotfixTest,
                'AddScore',
                function(self, baseScore)
                    -- 修复后的逻辑：加 100
                    return baseScore + 100
                end
            )
        ";

        // 执行修复
        luaEnv.DoString(luaScript);
        Debug.Log("热修复脚本已执行");
    }

    private void OnDestroy()
    {
        luaEnv?.Dispose();
    }

}
