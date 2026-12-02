using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Collections.Generic;

namespace TCA_ChineseMod
{
    [BepInPlugin("com.yourname.tca.chinesefix", "TCA 中文支持", "1.0.0")]
    public class FontFixer : BaseUnityPlugin
    {
        internal static Harmony harmony;
        internal static BepInEx.Logging.ManualLogSource LoggerInstance;
        
        // 缓存中文字体资产，方便全局调用
        internal static TMP_FontAsset ChineseFontAsset;

        // 你的翻译字典
        public static Dictionary<string, string> Translations = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "QUICK BATTLE", "快速战斗" },
            { "ARENA CAMPAIGNS", "竞技场战役" },
            { "DATABASE", "数据库" },
            { "MODDING", "模组" },
            { "SETTINGS", "设置" },
            { "EXIT GAME", "退出游戏" },
            { "FOLLOW DEVELOPMENT", "关注开发" },
            { "VIEW CHANGELOG", "查看更新日志" },
            { "JOIN DISCORD", "加入 Discord" },
            { "CHECK TRELLO", "查看 Trello" },
            { "BACK", "返回" },
            { "GRAPHICS", "画面" },
            { "AUDIO", "音频" },
            { "CONTROLS", "控制" },
            { "RESOLUTION", "分辨率" },
            { "EXIT", "退出" }, // 补充之前截图里的
            { "QUICKBATTLE", "快速战斗" }
        };

        // 记录扫描冷却时间
        private float scanTimer = 0f;

        void Awake()
        {
            LoggerInstance = Logger;
            LoggerInstance.LogInfo("====== 终极汉化加载器启动 ======");
            
            // 1. 加载中文字体
            string fontPath = Path.Combine(Paths.GameRootPath, "chinese.ttf");
            if (File.Exists(fontPath))
            {
                try
                {
                    // 生成动态 TMP 字体
                    ChineseFontAsset = TMP_FontAsset.CreateFontAsset(
                        fontPath, 0, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048
                    );
                    
                    if (ChineseFontAsset != null)
                    {
                        ChineseFontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                        TMP_Settings.defaultFontAsset = ChineseFontAsset;
                        
                        if (TMP_Settings.fallbackFontAssets == null) {
                            TMP_Settings.fallbackFontAssets = new List<TMP_FontAsset>();
                        }
                        TMP_Settings.fallbackFontAssets.Add(ChineseFontAsset);
                        
                        LoggerInstance.LogInfo("中文字体注入成功！");
                    }
                }
                catch (System.Exception e) { LoggerInstance.LogError("字体加载异常: " + e.Message); }
            }
            else
            {
                LoggerInstance.LogError("找不到字体文件，请确保 chinese.ttf 在游戏根目录！");
            }

            // 2. 启动 Harmony 拦截
            harmony = new Harmony("com.yourname.tca.chinesefix");
            harmony.PatchAll();
            LoggerInstance.LogInfo("Harmony 拦截器已启动！");
        }

        // ==========================================
        // 兜底方案：定时扫描场景内的所有 UI 文本
        // （用于对付那些死写在场景里、不触发 OnEnable 的文本）
        // ==========================================
        void Update()
        {
            scanTimer += Time.deltaTime;
            if (scanTimer >= 1.0f) // 每秒扫描一次
            {
                scanTimer = 0f;
                ScanAndTranslateAll();
            }
        }

        private void ScanAndTranslateAll()
        {
            // 扫描新版 TMP 组件
            var allTmpTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            foreach (var tmp in allTmpTexts)
            {
                if (tmp == null || string.IsNullOrEmpty(tmp.text)) continue;
                
                // 强制替换字体
                if (ChineseFontAsset != null && tmp.font != ChineseFontAsset)
                {
                    tmp.font = ChineseFontAsset;
                }

                // 翻译文本
                if (Translations.TryGetValue(tmp.text, out string translatedText))
                {
                    tmp.text = translatedText;
                }
            }
            
            // 如果你游戏里有旧版 Text，也可以顺便扫一下（可选）
            var allUiTexts = Resources.FindObjectsOfTypeAll<Text>();
            foreach (var txt in allUiTexts)
            {
                if (txt == null || string.IsNullOrEmpty(txt.text)) continue;
                if (Translations.TryGetValue(txt.text, out string translatedText))
                {
                    txt.text = translatedText;
                }
            }
        }
    }

    // ==========================================
    // 核心拦截 1：拦截 TMP 赋值 (set_text)
    // ==========================================
    [HarmonyPatch(typeof(TMP_Text), "set_text")]
    public class TMPTextPatch
    {
        static void Prefix(ref string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            
            if (FontFixer.Translations.TryGetValue(value, out string translatedText))
            {
                value = translatedText;
            }
        }
    }

    // ==========================================
    // 核心拦截 2：拦截旧版 UGUI Text 赋值
    // ==========================================
    [HarmonyPatch(typeof(Text), "set_text")]
    public class UITextPatch
    {
        static void Prefix(ref string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            
            if (FontFixer.Translations.TryGetValue(value, out string translatedText))
            {
                value = translatedText;
            }
        }
    }

    // ==========================================
    // 核心拦截 3：拦截 TMP 组件激活 (OnEnable)
    // （针对那些直接把文字存在场景文件里的 UI）
    // ==========================================
    [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    public class TMPTextOnEnablePatch
    {
        static void Postfix(TextMeshProUGUI __instance)
        {
            // 1. 确保中文字体已应用
            if (FontFixer.ChineseFontAsset != null && __instance.font != FontFixer.ChineseFontAsset)
            {
                __instance.font = FontFixer.ChineseFontAsset;
            }

            // 2. 尝试翻译
            string currentText = __instance.text;
            if (string.IsNullOrEmpty(currentText)) return;

            if (FontFixer.Translations.TryGetValue(currentText, out string translatedText))
            {
                __instance.text = translatedText;
            }
        }
    }
}