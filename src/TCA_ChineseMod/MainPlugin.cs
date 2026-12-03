using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TCA_ChineseMod
{
    [BepInPlugin("com.yourname.tca.chinesefix", "TCA 中文支持", "1.0.0")]
    public class FontFixer : BaseUnityPlugin
    {
        internal static Harmony harmony;
        internal static BepInEx.Logging.ManualLogSource LoggerInstance;
        internal static TMP_FontAsset ChineseFontAsset;

        internal static Dictionary<string, Regex> CompiledRegexes = new Dictionary<string, Regex>();
        
        // 最终使用的翻译字典
        public static Dictionary<string, string> Translations = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);

        // 安全添加词条的方法
        private static void AddSafe(string key, string value)
        {
            if (!Translations.ContainsKey(key))
            {
                Translations[key] = value;
                string pattern = @"(?i)\b" + Regex.Escape(key) + @"\b";
                CompiledRegexes[key] = new Regex(pattern, RegexOptions.Compiled);
            }
        }

        void Awake()
        {
            LoggerInstance = Logger;
            
            // ==================== 1. 逐条加载字典 ====================
            // ==================== 加载/启动界面 ====================
            AddSafe("Loading...", "加载中...");
            AddSafe("Initializing <b>. . .</b>", "正在初始化 <b>. . .</b>");
            AddSafe("[ ITEM ]", "[ 物品 ]");

            // ==================== 主菜单/标题 ====================
            AddSafe("<b>Follow Development</b>\n<size=20>v1.2.3.4</size>", "<b>关注开发</b>\n<size=20>v1.2.3.4</size>");
            AddSafe("A Game by Why485", "由 Why485 制作");
            AddSafe("Audio provided by", "音频提供：");
            AddSafe("tiny combat arena", "微型战斗竞技场");
            AddSafe("<< Cheat ACtivated Text >>", "<< 作弊已激活 >>");
            AddSafe("QUICK BATTLE", "快速战斗"); AddSafe("ARENA CAMPAIGNS", "竞技场战役"); AddSafe("DATABASE", "数据库");
            AddSafe("MODDING", "模组"); AddSafe("SETTINGS", "设置"); AddSafe("EXIT GAME", "退出游戏");
            AddSafe("FOLLOW DEVELOPMENT", "关注开发"); AddSafe("VIEW CHANGELOG", "查看更新日志"); AddSafe("JOIN DISCORD", "加入 Discord"); AddSafe("CHECK TRELLO", "查看 Trello");
            AddSafe("EXIT", "退出"); AddSafe("RESUME", "继续"); AddSafe("PHOTO MODE", "拍照模式"); AddSafe("EDIT KEYBINDS", "编辑按键");
            AddSafe("END SORTIE", "结束出击"); AddSafe("PAUSE GAME", "暂停游戏"); AddSafe("ESCAPE MENU", "退出菜单");

            // ==================== 设置/选项界面 ====================
            AddSafe("SYSTEM", "系统"); AddSafe("GAMEPLAY", "玩法"); AddSafe("HUD", "界面"); AddSafe("CAMERA", "视角"); AddSafe("AUDIO", "音频"); AddSafe("CONTROLS", "控制");
            AddSafe("SETUP", "初始化"); AddSafe("RUN QUICK SETUP", "运行快速设置"); AddSafe("RUN", "运行"); AddSafe("SCREEN", "屏幕");
            AddSafe("RESOLUTION", "分辨率"); AddSafe("FULLSCREEN MODE", "全屏模式"); AddSafe("BORDERLESS", "无边框");
            AddSafe("APPLY NEW SCREEN SETTINGS", "应用新屏幕设置"); AddSafe("APPLY", "应用");
            AddSafe("QUALITY", "质量"); AddSafe("ANTI-ALIASING", "抗锯齿"); AddSafe("VSYNC", "垂直同步");
            AddSafe("DISABLED", "禁用"); AddSafe("ENABLED", "启用"); AddSafe("LIMIT FRAMERATE", "限制帧率"); AddSafe("FPS LIMIT", "帧率限制");
            AddSafe("HEAD TRACKING", "头部追踪"); AddSafe("TRACKIR", "头部追踪"); AddSafe("PERSISTENT DATA", "持久化数据");
            AddSafe("CLEAR ALL SAVE DATA", "清除所有存档数据"); AddSafe("CLEAR", "清除");
            AddSafe("SAVE LOCALLY", "本地保存"); AddSafe("STEAM SCREENSHOTS", "Steam 截图"); AddSafe("CLOSE", "关闭"); AddSafe("RESTORE DEFAULTS", "恢复默认");
            AddSafe("Realism", "真实度"); AddSafe("Damage", "损伤"); AddSafe("FUel consumption", "燃油消耗");
            AddSafe("Gun ammo", "机炮弹药"); AddSafe("Munition Count", "弹药数量"); AddSafe("Countermeasure Count", "干扰弹数量");
            AddSafe("Stores weight", "挂载重量"); AddSafe("G-Forces on Pilot", "飞行员 G 力"); AddSafe("Threat Warning Display", "威胁警告显示器");
            AddSafe("Show Allies", "显示友军"); AddSafe("Icon Scale", "图标缩放"); AddSafe("Radar Display", "雷达显示");
            AddSafe("Display", "显示"); AddSafe("Scale", "缩放"); AddSafe("Aspect Ratio", "宽高比"); AddSafe("Instrument Style", "仪表风格");
            AddSafe("Show in Chase", "追逐视角显示"); AddSafe("Hud Style", "HUD 风格"); AddSafe("Units", "单位"); AddSafe("Arena", "竞技场");
            AddSafe("Objectives Display", "目标显示"); AddSafe("Attrition Display", "消耗显示"); AddSafe("Show/Hide HUD Elements", "显示/隐藏 HUD 元素");
            AddSafe("Pitch Ladder", "俯仰梯"); AddSafe("Flight Path Marker", "飞行路径标记"); AddSafe("Waterline", "水线");
            AddSafe("Flight Inputs", "飞行输入"); AddSafe("Fuel Gauges", "燃油表"); AddSafe("HUD Colors", "HUD 颜色");
            AddSafe("Base", "基础"); AddSafe("Hue", "色相"); AddSafe("brt", "亮度"); AddSafe("Enemy", "敌军"); AddSafe("Friendly", "友军"); AddSafe("Important", "重要");
            AddSafe("Instrument colors", "仪表颜色"); AddSafe("Tracking", "追踪"); AddSafe("Locked", "已锁定");
            AddSafe("Selection", "选择");

            // ==================== 按键设置界面 ====================
            AddSafe("DONE", "完成"); AddSafe("CONTROLLER", "控制器"); AddSafe("REMOVE", "移除"); AddSafe("CALIBRATE", "校准"); AddSafe("ASSIGN CONTROLLER", "分配控制器");
            AddSafe("ASSIGNED CONTROLLERS:", "已分配控制器："); AddSafe("CATEGORIES:", "类别："); AddSafe("FLIGHT", "飞行"); AddSafe("WEAPONS", "武器");
            AddSafe("VIEW SELECT", "视角选择"); AddSafe("MAP UI", "地图 UI"); AddSafe("ACTIONS", "动作"); AddSafe("KEYBOARD", "键盘"); AddSafe("MOUSE", "鼠标");
            AddSafe("RELOAD", "重新装填"); AddSafe("TOGGLE STRATEGIC ICONS", "切换战略图标");
            AddSafe("Joystick and Key Bindings", "摇杆与按键绑定"); AddSafe("Customize control bindings", "自定义控制绑定"); AddSafe("Open", "打开");
            AddSafe("Joystick Curve", "摇杆曲线"); AddSafe("Rudder Curve", "方向舵曲线"); AddSafe("Auto Flaps w/Gear", "起落架自动襟翼");
            AddSafe("Throttle Shortcuts", "油门快捷键"); AddSafe("Throttle Sensitivity", "油门灵敏度"); AddSafe("Eject Trigger", "弹射触发器");
            AddSafe("mouse joystick", "鼠标摇杆"); AddSafe("Mouse joystick curve", "鼠标摇杆曲线"); AddSafe("Invert Pitch", "反转俯仰");
            AddSafe("Pause during Free Look", "自由视角时暂停"); AddSafe("Horizontal Mouse Movement", "水平鼠标移动"); AddSafe("Horizontal Sensitivity", "水平灵敏度");
            AddSafe("Horizontal Axis", "水平轴"); AddSafe("Movement Mode", "移动模式"); AddSafe("Vertical Mouse Movement", "垂直鼠标移动");
            AddSafe("Vertical Sensitivity", "垂直灵敏度"); AddSafe("General", "常规"); AddSafe("Camera Shake", "镜头抖动"); AddSafe("Field of View", "视场角");
            AddSafe("Cockpit FOV", "座舱视场角"); AddSafe("External FOV", "外部视场角"); AddSafe("Quick Zoom Mode", "快速缩放模式");
            AddSafe("Quick Zoom FOV", "快速缩放视场角"); AddSafe("Free Look", "自由视角"); AddSafe("Joystick Look Speed", "摇杆视角速度");
            AddSafe("Mouse Look Mode", "鼠标视角模式"); AddSafe("Mouse Sensitivity", "鼠标灵敏度"); AddSafe("Look Smoothing\n", "视角平滑");
            AddSafe("Smooth Speed", "平滑速度"); AddSafe("Cockpit Cameras", "座舱镜头"); AddSafe("Auto Center", "自动居中");
            AddSafe("External Cameras", "外部镜头"); AddSafe("Auto Center Chase", "追逐视角自动居中"); AddSafe("Chase Roll Style", "追逐翻滚风格");
            AddSafe("Block input on Freecam", "自由视角时屏蔽输入"); AddSafe("Camera Motion", "镜头运动"); AddSafe("Cockpit Filtering", "座舱滤镜");

            // ==================== 音频设置界面 ====================
            AddSafe("Audio Mix", "音频混合"); AddSafe("Master volume", "主音量"); AddSafe("UI Audio Levels", "UI 音频音量"); AddSafe("Music", "音乐");
            AddSafe("User Interface", "用户界面"); AddSafe("Interior audio levels", "内部音频音量"); AddSafe("IR Missile Growl", "红外导弹警告音");
            AddSafe("Interior Engine", "内部引擎"); AddSafe("Caution/Warning Tones", "注意/警告音"); AddSafe("Cockpit Effects", "座舱音效");
            AddSafe("Exterior audio levels", "外部音频音量"); AddSafe("Explosions", "爆炸"); AddSafe("Sound Effects", "音效");
            AddSafe("Aircraft Engines", "飞机引擎"); AddSafe("Vehicle Engines", "载具引擎");

            // ==================== 游戏内 HUD/仪表盘 ====================
            AddSafe("RADAR", "雷达"); AddSafe("NOZ", "喷口"); AddSafe("FUEL", "燃油"); AddSafe("INFRD", "红外"); AddSafe("THR", "油门");
            AddSafe("THREAT WARNING DISPLAY", "威胁警告显示器"); AddSafe("auto", "自动"); AddSafe("ias", "指示空速"); AddSafe("gun", "机炮");
            AddSafe("FT", "英尺"); AddSafe("Flaps", "襟翼"); AddSafe("EXT", "外部"); AddSafe("Gear", "起落架"); AddSafe("KT", "节");
            AddSafe("fpm", "英尺/分"); AddSafe("ALT", "高度"); AddSafe("REARM", "重新装弹"); AddSafe("Brake", "刹车"); AddSafe("rad", "雷达");
            AddSafe("int", "内部"); AddSafe("MISSILE", "导弹"); AddSafe("Attrition", "消耗"); AddSafe("IN RNG", "在射程内"); AddSafe("SHOOT", "发射");
            AddSafe("CRUISE", "巡航"); AddSafe("airspeed (indic):", "指示空速："); AddSafe("airspeed (true):", "真空速：");
            AddSafe("ground speed:", "地速："); AddSafe("altitude:", "高度："); AddSafe("heading:", "航向："); AddSafe("FUEL:", "燃油：");
            AddSafe("ENDURANCE:", "续航："); AddSafe("RANGE:", "航程："); AddSafe("STOVL", "短距/垂直起降"); AddSafe("GS", "地速");
            AddSafe("VS", "垂直速度"); AddSafe("RAlt", "雷达高度"); AddSafe("twr:", "推重比："); AddSafe("Nozzle", "喷口"); AddSafe("up", "向上"); AddSafe("Angle", "角度");
            AddSafe("Label", "标签");

            // ==================== 快速任务/任务简报 ====================
            AddSafe("Loadout:", "挂载："); AddSafe("Mission:", "任务："); AddSafe("Map:", "地图："); AddSafe("Takeoff From:", "起飞地点：");
            AddSafe("Start At:", "开始于："); AddSafe("Time of Day:", "时间："); AddSafe("Free Flight", "自由飞行");
            AddSafe("Freely explore the selected map from an airfield of your choice.", "从你选择的机场自由探索所选地图。");
            AddSafe("select loadout", "选择挂载"); AddSafe("continue", "继续"); AddSafe("select gun ammo", "选择机炮弹药"); AddSafe("Cancel", "取消");
            AddSafe("Loadout", "挂载"); AddSafe("Aircraft >", "飞机 >"); AddSafe("Loadout >", "挂载 >"); AddSafe("Gun >", "机炮 >");
            AddSafe("Stores >", "外挂 >"); AddSafe("Fuel >", "燃油 >"); AddSafe("Weights >", "重量 >"); AddSafe("Thrust/Weight >", "推重比 >");
            AddSafe("Empty:", "空重："); AddSafe("Total:", "总计："); AddSafe("Clean", "干净");
            AddSafe("QUICK MISSION BUILDER", "快速任务构建器"); AddSafe("MORNING", "早晨"); AddSafe("FREEFLIGHT", "自由飞行");
            AddSafe("AIR", "空中"); AddSafe("SELECT MAP", "选择地图"); AddSafe("MAIN MENU", "主菜单"); AddSafe("START SORTIE", "开始出击");

            // ==================== 结算界面 ====================
            AddSafe("Results - Free Flight", "战绩 - 自由飞行"); AddSafe("Flight Time >", "飞行时间 >"); AddSafe("Pilot Status >", "飞行员状态 >");
            AddSafe("Aircraft Status >", "飞机状态 >"); AddSafe("Killed in Action", "阵亡"); AddSafe("Destroyed", "被摧毁"); AddSafe("Something Happened", "发生了一些事情");
            AddSafe("mission summary", "任务简报"); AddSafe("homebase >", "基地 >"); AddSafe("pilots >", "飞行员 >"); AddSafe("aircraft >", "飞机 >"); AddSafe("loadout >", "挂载 >");
            AddSafe(">[ mission complete ]<", ">[ 任务完成 ]<"); AddSafe(">[ mission failed ]<", ">[ 任务失败 ]<"); AddSafe("tutorial", "教程");
            AddSafe("Finish objectives", "完成目标"); AddSafe("Mechanized units", "机械化单位"); AddSafe("capture", "占领"); AddSafe("armored units", "装甲单位");
            AddSafe("hunt", "猎杀"); AddSafe("destroy structures", "摧毁建筑"); AddSafe("disable", "瘫痪"); AddSafe("capturing", "占领"); AddSafe("repairs them", "修复它们");
            AddSafe("strategic targets", "战略目标"); AddSafe("FIGHTERS", "战斗机"); AddSafe("ATTACKERS", "攻击机"); AddSafe("BOMBERS", "轰炸机"); AddSafe("ROTARY", "旋翼机");
            AddSafe("SAM", "防空导弹"); AddSafe("AAA", "高射炮"); AddSafe("RADARS", "雷达"); AddSafe("ARMOR", "装甲"); AddSafe("STRUCTURES", "建筑"); AddSafe("SHIPS", "舰船");
            AddSafe("TOTAL", "总计"); AddSafe("PLAYER KILLS", "玩家击杀");
            AddSafe("RESULTS -", "战绩 -"); AddSafe("FLIGHT TIME >", "飞行时间 >"); AddSafe("PILOT STATUS >", "飞行员状态 >"); AddSafe("KILLED IN ACTION", "阵亡");
            AddSafe("AIRCRAFT STATUS >", "飞机状态 >"); AddSafe("DESTROYED", "被摧毁"); AddSafe("DESTROYED >", "击毁记录 >");

            // ==================== 杂项/其它 ====================
            AddSafe("Assign Controller", "分配控制器"); AddSafe("Map UI", "地图 UI"); AddSafe("Toggle Engine", "切换引擎");
            AddSafe("Pitch View", "俯仰视角"); AddSafe("View Speed", "视角速度"); AddSafe("Yaw View", "偏航视角"); AddSafe("Center View", "居中视角");
            AddSafe("Mouse Free Look", "鼠标自由视角"); AddSafe("Photo Mode: Zoom In", "拍照模式：放大"); AddSafe("Photo Mode: Zoom Out", "拍照模式：缩小");
            AddSafe("Photo Mode: Hide UI", "拍照模式：隐藏 UI"); AddSafe("Photo Mode: Take Photo", "拍照模式：拍照");
            AddSafe("Vehicle (Previous)", "载具 (上一个)"); AddSafe("World Position", "世界坐标"); AddSafe("Field of view:", "视场角：");
            AddSafe("camera Speed:", "镜头速度："); AddSafe("Altitude:", "高度："); AddSafe("Heading:", "航向："); AddSafe("Controls", "控制");
            AddSafe("Hide UI: RMB", "隐藏 UI：右键"); AddSafe("Screenshot: RMB+LMB", "截图：右键+左键"); AddSafe("Controls MKB", "键鼠控制"); AddSafe("Controls GAMEPAD", "手柄控制");
            AddSafe("NONE", "无");
            AddSafe("yes", "是"); AddSafe("no", "否");

            // ==================== 数据库/统计 ====================
            AddSafe("Statistics", "统计数据"); AddSafe("Weight:", "重量："); AddSafe("Length:", "长度："); AddSafe("Diameter:", "直径："); AddSafe("Drag:", "阻力：");
            AddSafe("Warhead", "战斗部"); AddSafe("Arm Time:", "解除保险时间："); AddSafe("Blash radius:", "爆炸半径："); AddSafe("Impact Damage:", "撞击伤害：");
            AddSafe("Splash Damage:", "溅射伤害："); AddSafe("Fuze:", "引信："); AddSafe("Motor", "发动机"); AddSafe("Duration:", "持续时间：");
            AddSafe("Delay:", "延迟："); AddSafe("Thrust:", "推力："); AddSafe("Guidance", "制导"); AddSafe("Max G:", "最大 G 力："); AddSafe("FOV:", "视场角：");
            AddSafe("Turn Rate:", "转向速率："); AddSafe("Stall Speed:", "失速速度："); AddSafe("Show UI", "显示 UI");
            AddSafe("Surface to Air <sub>MSL", "地对空 <sub>导弹"); AddSafe("Anti-tank guided <sub>MSL", "反坦克制导 <sub>导弹");
            AddSafe("All", "全部"); AddSafe("Bomb", "炸弹"); AddSafe("Air to aIr <sub>MSL", "空对空 <sub>导弹"); AddSafe("Air to Ground <sub>MSL", "空对地 <sub>导弹");
            AddSafe("Rocket", "火箭弹"); AddSafe("Utility", "通用"); AddSafe("Munitions", "弹药"); AddSafe("Vehicles", "载具"); AddSafe("Air Defense", "防空");
            AddSafe("Rotary Wing", "旋翼机"); AddSafe("Sea", "海面"); AddSafe("Transport", "运输机"); AddSafe("Attacker", "攻击机"); AddSafe("Support", "支援");
            AddSafe("Bomber", "轰炸机"); AddSafe("Fighter", "战斗机"); AddSafe("Fixed-Wing", "固定翼");
            AddSafe("A simple unguided 500lb high explosive bomb.", "一种简单的无制导 500 磅高爆航空炸弹。");
            AddSafe("Unguided bombs can be unreliable against vehicles due to their moderate splash damage and radius. However, they excel against structures due enormous impact damage.", "无制导炸弹由于溅射伤害和范围适中，对付载具可能不太可靠。然而，由于巨大的撞击伤害，它们在对建筑目标时表现出色。");

            // ==================== Mod/创意工坊 ====================
            AddSafe("(Disabled) The Other DUCK", "(已禁用) 另一只鸭子"); AddSafe("No Image", "无图片"); AddSafe("THE DUCK", "鸭子");
            AddSafe("Warning", "警告"); AddSafe("Databases modified by mod", "数据库已被模组修改");
            AddSafe("Steam \nWorkshop", "Steam\n创意工坊"); AddSafe("Save >>>", "保存 >>>");
            AddSafe("Are you sure you want to upload the mod to the steam workshop?", "你确定要将此模组上传到 Steam 创意工坊吗？");
            AddSafe("Confirm >>>", "确认 >>>");

            // ==================== 2. 加载中文字体 ====================
            string fontPath = Path.Combine(Paths.GameRootPath, "chinese.ttf");
            if (File.Exists(fontPath))
            {
                try
                {
                    ChineseFontAsset = TMP_FontAsset.CreateFontAsset(fontPath, 0, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048);
                    if (ChineseFontAsset != null)
                    {
                        ChineseFontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                        TMP_Settings.defaultFontAsset = ChineseFontAsset;
                        if (TMP_Settings.fallbackFontAssets == null) TMP_Settings.fallbackFontAssets = new List<TMP_FontAsset>();
                        TMP_Settings.fallbackFontAssets.Add(ChineseFontAsset);
                        LoggerInstance.LogInfo("✅ 中文字体注入成功！");
                    }
                }
                catch (System.Exception e) { LoggerInstance.LogError("❌ 字体加载异常: " + e.Message); }
            }
            else
            {
                LoggerInstance.LogError("❌ 找不到字体文件，请确保 chinese.ttf 在游戏根目录！");
            }

            // ==================== 3. 启动 Harmony ====================
            harmony = new Harmony("com.yourname.tca.chinesefix");
            harmony.PatchAll();
            LoggerInstance.LogInfo("✅ Harmony 拦截器已启动！");
        }

        public static void ProcessText(TMP_Text tmpComponent)
        {
            if (tmpComponent == null) return;

            // 强制替换字体
            if (ChineseFontAsset != null && tmpComponent.font != ChineseFontAsset)
                tmpComponent.font = ChineseFontAsset;

            string originalText = tmpComponent.text;
            if (string.IsNullOrEmpty(originalText)) return;

            string processedText = originalText;
            bool changed = false;

            // 执行字典替换
            foreach (var kvp in Translations)
            {
                if (CompiledRegexes.TryGetValue(kvp.Key, out Regex regex))
                {
                    string newText = regex.Replace(processedText, kvp.Value);
                    if (newText != processedText)
                    {
                        processedText = newText;
                        changed = true;
                    }
                }
            }

            // 漏网之鱼抓取
            if (changed && Regex.IsMatch(processedText, "[a-zA-Z]{2,}"))
            {
                LoggerInstance.LogWarning($"[发现漏网英文] 原文: {originalText} | 所在对象: {tmpComponent.gameObject.name}");
            }

            if (changed)
            {
                tmpComponent.text = processedText;
            }
        }
    }

    [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    public class TMPTextOnEnablePatch
    {
        static void Postfix(TextMeshProUGUI __instance)
        {
            FontFixer.ProcessText(__instance);
        }
    }

    [HarmonyPatch(typeof(TMP_Text), "set_text")]
    public class TMPTextPatch
    {
        static void Prefix(TMP_Text __instance, ref string value)
        {
            if (string.IsNullOrEmpty(value)) return;

            string processedValue = value;
            
            foreach (var kvp in FontFixer.Translations)
            {
                if (FontFixer.CompiledRegexes.TryGetValue(kvp.Key, out Regex regex))
                {
                    processedValue = regex.Replace(processedValue, kvp.Value);
                }
            }

            value = processedValue;
        }
    }
}