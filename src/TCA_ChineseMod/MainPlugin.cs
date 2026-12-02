using BepInEx;
using UnityEngine;
using TMPro;
using System.IO;

namespace TCA_ChineseMod
{
    [BepInPlugin("com.yourname.tca.chinesefix", "TCA 中文支持", "1.0.0")]
    public class FontFixer : BaseUnityPlugin
    {
        void Awake()
        {
            Logger.LogInfo("====== TCA 中文字体加载器启动 ======");

            // 找游戏根目录下的 chinese.ttf
            string fontPath = Path.Combine(Paths.GameRootPath, "chinese.ttf");

            if (!File.Exists(fontPath))
            {
                Logger.LogError("找不到字体文件！请确保 chinese.ttf 放在游戏根目录下。");
                return;
            }

            try
            {
                // 直接通过文件路径生成 TMP 动态字体资产，跳过 Font 类
                TMP_FontAsset dynamicFontAsset = TMP_FontAsset.CreateFontAsset(
                    fontPath, 
                    0, 
                    90, 
                    9, 
                    UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 
                    1024, 
                    1024
                );

                if (dynamicFontAsset != null)
                {
                    // 替换全局默认字体
                    TMP_Settings.defaultFontAsset = dynamicFontAsset;
                    
                    // 加入后备字体列表
                    if (TMP_Settings.fallbackFontAssets != null)
                    {
                        TMP_Settings.fallbackFontAssets.Add(dynamicFontAsset);
                    }
                    
                    Logger.LogInfo("中文字体注入成功！");
                }
                else
                {
                    Logger.LogError("生成 TMP_FontAsset 失败！");
                }
            }
            catch (System.Exception e)
            {
                Logger.LogError("字体加载异常: " + e.Message);
            }
        }
    }
}