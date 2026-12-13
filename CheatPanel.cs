using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IceFairyCheatPanel
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class CheatPanelPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "local.icefairy.cheatpanel";
        public const string PluginName = "Ice Fairy Cheat Panel";
        public const string PluginVersion = "1.0.2";

        internal static ManualLogSource Log;
        internal static CheatPanelPlugin Instance;

        internal static bool GodMode;
        internal static bool InfiniteEnergy;
        internal static bool InfiniteSkills;
        internal static bool OneHitKill;
        internal static float DamageMultiplier = 1f;

        internal static bool IsPanelVisible
        {
            get { return Instance != null && Instance.visible; }
        }

        private Harmony harmony;
        private bool visible;
        private string status = "";
        private float statusUntil;

        private Rect windowRect = new Rect(24f, 24f, 470f, 748f);
        private Font uiFont;
        private GUIStyle windowStyle;
        private GUIStyle headerStyle;
        private GUIStyle subHeaderStyle;
        private GUIStyle labelStyle;
        private GUIStyle smallStyle;
        private GUIStyle sectionStyle;
        private GUIStyle buttonStyle;
        private GUIStyle onStyle;
        private GUIStyle offStyle;
        private GUIStyle closeStyle;
        private Texture2D panelTex;
        private Texture2D sectionTex;
        private Texture2D buttonTex;
        private Texture2D buttonHoverTex;
        private Texture2D onTex;
        private Texture2D onHoverTex;
        private Texture2D offTex;
        private Texture2D offHoverTex;

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            harmony = new Harmony(PluginGuid);
            try
            {
                harmony.PatchAll(typeof(CheatPanelPlugin).Assembly);
                Log.LogInfo("Cheat panel patches applied.");
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to apply patches: " + ex);
            }
            Log.LogInfo("Ice Fairy Cheat Panel loaded. Press F8 to toggle.");
        }

        private void OnDestroy()
        {
            if (harmony != null)
            {
                try { harmony.UnpatchSelf(); } catch { }
            }
            DestroyTexture(panelTex);
            DestroyTexture(sectionTex);
            DestroyTexture(buttonTex);
            DestroyTexture(buttonHoverTex);
            DestroyTexture(onTex);
            DestroyTexture(onHoverTex);
            DestroyTexture(offTex);
            DestroyTexture(offHoverTex);
        }

        private void Update()
        {
            try
            {
                if (Player.Instance == null) return;

                if (GodMode && Player.Instance.CurHP < 1f && Player.Instance.MaxHP > 0f)
                {
                    Player.Instance.CurHP = Player.Instance.MaxHP;
                }

                if (InfiniteEnergy && Player.Instance.MaxEnergy > 0f)
                {
                    Player.Instance.Energy = Player.Instance.MaxEnergy;
                }

                if (InfiniteSkills)
                {
                    Player.Instance.FreeSpellCardTimes = 999;
                    if (SpellChange.Instance != null)
                    {
                        if (SpellChange.Instance.QTimes < 99) SpellChange.Instance.QTimes = 99;
                        if (SpellChange.Instance.ETimes < 99) SpellChange.Instance.ETimes = 99;
                    }
                    if (Player.Instance.PlayerNormal != null && BattlePanel.Instance != null)
                    {
                        Player.Instance.PlayerNormal.FukaCdQ = -1f;
                        Player.Instance.PlayerNormal.FukaCdE = -1f;
                    }
                }
            }
            catch (Exception ex)
            {
                if (Log != null) Log.LogDebug("Update skipped: " + ex.Message);
            }
        }

        private void OnGUI()
        {
            try
            {
                EnsureStyles();
                GUI.depth = -1000;

                Event e = Event.current;
                if (e != null && e.type == EventType.KeyDown)
                {
                    if (e.keyCode == KeyCode.F8)
                    {
                        visible = !visible;
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F1)
                    {
                        GodMode = !GodMode;
                        SetStatus("无敌模式：" + (GodMode ? "开" : "关"));
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F2)
                    {
                        InfiniteEnergy = !InfiniteEnergy;
                        SetStatus("无限能量：" + (InfiniteEnergy ? "开" : "关"));
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F3)
                    {
                        InfiniteSkills = !InfiniteSkills;
                        SetStatus("无限符卡：" + (InfiniteSkills ? "开" : "关"));
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F4)
                    {
                        OneHitKill = !OneHitKill;
                        SetStatus("秒杀：" + (OneHitKill ? "开" : "关"));
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F5)
                    {
                        HealPlayer();
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F6)
                    {
                        AddCoins(1000);
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F7)
                    {
                        MaxLevel();
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.F9)
                    {
                        SaveProgress();
                        e.Use();
                        return;
                    }
                    if (e.keyCode == KeyCode.Home)
                    {
                        windowRect = new Rect(24f, 24f, 470f, 748f);
                        e.Use();
                        return;
                    }
                }

                if (!visible)
                {
                    if (GUI.Button(new Rect(10f, 10f, 96f, 26f), "作弊面板 F8", buttonStyle))
                    {
                        visible = true;
                    }
                    return;
                }

                windowRect = GUI.Window(0x1CEFA1, windowRect, DrawWindow, "", windowStyle);
            }
            catch (Exception ex)
            {
                if (Log != null) Log.LogError("OnGUI error: " + ex);
            }
        }

        private void DrawWindow(int id)
        {
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label("东方冰之勇者记", headerStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("×", closeStyle, GUILayout.Width(28f), GUILayout.Height(24f)))
            {
                visible = false;
            }
            GUILayout.EndHorizontal();

            GUILayout.Label("F8 开关  ·  F1 无敌  ·  F2 能量  ·  F3 符卡  ·  F4 秒杀  ·  F5 回血  ·  F9 保存", smallStyle);
            DrawStatusLine();
            GUILayout.Space(4f);

            GUILayout.BeginVertical(sectionStyle);
            GUILayout.Label("生存", subHeaderStyle);
            GodMode = Toggle("无敌模式（免疫伤害）", GodMode);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("回满血", buttonStyle, GUILayout.Height(30f))) HealPlayer();
            if (GUILayout.Button("补满能量", buttonStyle, GUILayout.Height(30f))) FillEnergy();
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.BeginVertical(sectionStyle);
            GUILayout.Label("资源与成长", subHeaderStyle);
            InfiniteEnergy = Toggle("无限能量（冲刺/飞行不耗）", InfiniteEnergy);
            InfiniteSkills = Toggle("无限符卡（无 CD / 不消耗）", InfiniteSkills);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("局内代币 +1000", buttonStyle, GUILayout.Height(30f))) AddCoins(1000);
            if (GUILayout.Button("局内代币 +10000", buttonStyle, GUILayout.Height(30f))) AddCoins(10000);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("局内代币补到 999999", buttonStyle, GUILayout.Height(30f))) SetCoins(999999);
            if (GUILayout.Button("等级拉满", buttonStyle, GUILayout.Height(30f))) MaxLevel();
            GUILayout.EndHorizontal();
            GUILayout.Label("注：这里是局内代币；局外永久代币是另一套数值。", smallStyle);
            GUILayout.EndVertical();

            GUILayout.BeginVertical(sectionStyle);
            GUILayout.Label("攻击", subHeaderStyle);
            OneHitKill = Toggle("秒杀（每次命中造成 9999 万伤害）", OneHitKill);
            GUILayout.Label("伤害倍率：x" + Mathf.RoundToInt(DamageMultiplier), labelStyle);
            float newMultiplier = GUILayout.HorizontalSlider(DamageMultiplier, 1f, 50f);
            DamageMultiplier = Mathf.Round(newMultiplier);
            if (OneHitKill)
            {
                GUILayout.Label("秒杀开启时，伤害倍率不再叠加。", smallStyle);
            }
            if (GUILayout.Button("击杀当前 Boss（无视常规血量）", buttonStyle, GUILayout.Height(32f))) KillBoss();
            GUILayout.EndVertical();

            GUILayout.BeginVertical(sectionStyle);
            GUILayout.Label("存档", subHeaderStyle);
            if (GUILayout.Button("保存当前进度（Save1/2/4）", buttonStyle, GUILayout.Height(32f))) SaveProgress();
            GUILayout.Label("修改局内代币后请点一次保存；切换场景/退出前也会自动存档。", smallStyle);
            GUILayout.EndVertical();

            GUILayout.FlexibleSpace();
            GUILayout.Label("仅用于单机娱乐。建议先备份存档。", smallStyle);
            GUILayout.EndVertical();

            GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 30f));
        }

        private void DrawStatusLine()
        {
            string text;
            try
            {
                if (Player.Instance == null)
                {
                    text = "状态：未进入战斗（主菜单 / 加载中）";
                }
                else
                {
                    int coins = 0;
                    SaveManager sm = BaseSingleTon<SaveManager>.Instance;
                    if (sm != null && sm.CurSave1Data != null && sm.CurSave1Data.Data != null)
                    {
                        coins = sm.CurSave1Data.Data.CoinInner;
                    }
                    text = string.Format("HP {0:0.#}/{1:0.#}   能量 {2:0}/{3:0}   等级 {4}/{5}   局内代币 {6}",
                        Player.Instance.CurHP, Player.Instance.MaxHP,
                        Player.Instance.Energy, Player.Instance.MaxEnergy,
                        Player.Instance.CurLevel, Player.Instance.MaxLevel,
                        coins);
                }
            }
            catch
            {
                text = "状态：读取失败";
            }
            GUILayout.Label(text, labelStyle);

            try
            {
                if (Boss.Instance != null && Boss.Instance.InCombat)
                {
                    GUILayout.Label(string.Format("Boss：{0}   HP {1:0}/{2:0}", Boss.Instance.name, Boss.Instance.CurHP, Boss.Instance.MaxHP), smallStyle);
                }
            }
            catch { }

            if (!string.IsNullOrEmpty(status) && Time.unscaledTime < statusUntil)
            {
                GUILayout.Label("提示：" + status, smallStyle);
            }
        }

        private bool Toggle(string text, bool value)
        {
            GUIStyle style = value ? onStyle : offStyle;
            string prefix = value ? "[开] " : "[关] ";
            if (GUILayout.Button(prefix + text, style, GUILayout.Height(30f)))
            {
                value = !value;
            }
            return value;
        }

        private void HealPlayer()
        {
            try
            {
                if (Player.Instance == null) { SetStatus("尚未进入战斗"); return; }
                Player.Instance.CurHP = Player.Instance.MaxHP;
                Player.Instance.SnowflakeFragment = 0;
                SetStatus("生命值已回满");
            }
            catch (Exception ex) { SetStatus("回血失败：" + ex.Message); }
        }

        private void FillEnergy()
        {
            try
            {
                if (Player.Instance == null) { SetStatus("尚未进入战斗"); return; }
                Player.Instance.Energy = Player.Instance.MaxEnergy;
                SetStatus("能量已补满");
            }
            catch (Exception ex) { SetStatus("补能量失败：" + ex.Message); }
        }

        private void AddCoins(int amount)
        {
            try
            {
                SaveManager sm = BaseSingleTon<SaveManager>.Instance;
                if (sm == null || sm.CurSave1Data == null || sm.CurSave1Data.Data == null)
                {
                    SetStatus("存档尚未加载");
                    return;
                }
                int before = sm.CurSave1Data.Data.CoinInner;
                sm.CurSave1Data.Data.CoinInner = before + amount;
                sm.CurSave1Data.Data.CoinInner1 = sm.CurSave1Data.Data.CoinInner;
                if (HoreModeSettings.Instance != null)
                {
                    HoreModeSettings.Instance.ShowCoin();
                }
                SetStatus("局内代币 +" + amount + "，当前 " + sm.CurSave1Data.Data.CoinInner);
            }
            catch (Exception ex) { SetStatus("加局内代币失败：" + ex.Message); }
        }

        private void SetCoins(int amount)
        {
            try
            {
                SaveManager sm = BaseSingleTon<SaveManager>.Instance;
                if (sm == null || sm.CurSave1Data == null || sm.CurSave1Data.Data == null)
                {
                    SetStatus("存档尚未加载");
                    return;
                }
                if (sm.CurSave1Data.Data.CoinInner < amount)
                {
                    sm.CurSave1Data.Data.CoinInner = amount;
                    sm.CurSave1Data.Data.CoinInner1 = amount;
                    if (HoreModeSettings.Instance != null)
                    {
                        HoreModeSettings.Instance.ShowCoin();
                    }
                    SetStatus("局内代币已补到 " + amount);
                }
                else
                {
                    SetStatus("当前局内代币为 " + sm.CurSave1Data.Data.CoinInner + "，已不低于 " + amount);
                }
            }
            catch (Exception ex) { SetStatus("设置局内代币失败：" + ex.Message); }
        }

        private void MaxLevel()
        {
            try
            {
                if (Player.Instance == null) { SetStatus("尚未进入战斗"); return; }
                Player.Instance.CurLevel = Player.Instance.MaxLevel;
                SetStatus("等级已拉满：" + Player.Instance.CurLevel);
            }
            catch (Exception ex) { SetStatus("升级失败：" + ex.Message); }
        }

        private void KillBoss()
        {
            try
            {
                if (Boss.Instance == null || !Boss.Instance.InCombat)
                {
                    SetStatus("当前没有可击杀的 Boss");
                    return;
                }
                Boss.Instance.Hit(99999999f, 0f, 999f, false, 0f, DamageType.None);
                if (Boss.Instance.CurHP <= 0f)
                    SetStatus("Boss 已击杀");
                else
                    SetStatus("Boss 处于无敌/阶段保护，未能击杀");
            }
            catch (Exception ex) { SetStatus("击杀失败：" + ex.Message); }
        }

        private void SaveProgress()
        {
            try
            {
                SaveManager sm = BaseSingleTon<SaveManager>.Instance;
                if (sm == null) { SetStatus("存档尚未加载"); return; }
                sm.SavePlayerData(true, true, true);
                SetStatus("进度已保存");
            }
            catch (Exception ex) { SetStatus("保存失败：" + ex.Message); }
        }

        private void SetStatus(string text)
        {
            status = text;
            statusUntil = Time.unscaledTime + 5f;
        }

        private void EnsureStyles()
        {
            if (windowStyle != null) return;

            try
            {
                uiFont = Font.CreateDynamicFontFromOSFont(new string[]
                {
                    "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Arial"
                }, 14);
            }
            catch { uiFont = null; }

            panelTex = MakeTexture(new Color(0.055f, 0.065f, 0.105f, 0.97f));
            sectionTex = MakeTexture(new Color(0.105f, 0.12f, 0.175f, 0.94f));
            buttonTex = MakeTexture(new Color(0.18f, 0.20f, 0.28f, 1f));
            buttonHoverTex = MakeTexture(new Color(0.27f, 0.30f, 0.42f, 1f));
            onTex = MakeTexture(new Color(0.10f, 0.46f, 0.31f, 1f));
            onHoverTex = MakeTexture(new Color(0.14f, 0.60f, 0.40f, 1f));
            offTex = MakeTexture(new Color(0.31f, 0.18f, 0.21f, 1f));
            offHoverTex = MakeTexture(new Color(0.44f, 0.24f, 0.28f, 1f));

            windowStyle = new GUIStyle(GUI.skin.window);
            windowStyle.normal.background = panelTex;
            windowStyle.hover.background = panelTex;
            windowStyle.active.background = panelTex;
            windowStyle.border = new RectOffset(0, 0, 0, 0);
            windowStyle.padding = new RectOffset(14, 14, 12, 12);
            windowStyle.normal.textColor = Color.white;
            if (uiFont != null) windowStyle.font = uiFont;

            headerStyle = new GUIStyle(GUI.skin.label);
            headerStyle.fontSize = 20;
            headerStyle.fontStyle = FontStyle.Bold;
            headerStyle.normal.textColor = new Color(1f, 0.86f, 0.94f);
            headerStyle.alignment = TextAnchor.MiddleLeft;
            if (uiFont != null) headerStyle.font = uiFont;

            subHeaderStyle = new GUIStyle(GUI.skin.label);
            subHeaderStyle.fontSize = 15;
            subHeaderStyle.fontStyle = FontStyle.Bold;
            subHeaderStyle.normal.textColor = new Color(0.72f, 0.88f, 1f);
            subHeaderStyle.margin = new RectOffset(0, 0, 4, 2);
            if (uiFont != null) subHeaderStyle.font = uiFont;

            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 13;
            labelStyle.normal.textColor = new Color(0.92f, 0.94f, 0.99f);
            labelStyle.wordWrap = false;
            if (uiFont != null) labelStyle.font = uiFont;

            smallStyle = new GUIStyle(GUI.skin.label);
            smallStyle.fontSize = 11;
            smallStyle.normal.textColor = new Color(0.65f, 0.70f, 0.82f);
            smallStyle.wordWrap = true;
            if (uiFont != null) smallStyle.font = uiFont;

            sectionStyle = new GUIStyle(GUI.skin.box);
            sectionStyle.normal.background = sectionTex;
            sectionStyle.border = new RectOffset(0, 0, 0, 0);
            sectionStyle.padding = new RectOffset(10, 10, 8, 10);
            sectionStyle.margin = new RectOffset(0, 0, 5, 5);

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.normal.background = buttonTex;
            buttonStyle.hover.background = buttonHoverTex;
            buttonStyle.active.background = buttonHoverTex;
            buttonStyle.border = new RectOffset(0, 0, 0, 0);
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.textColor = Color.white;
            buttonStyle.fontSize = 13;
            buttonStyle.padding = new RectOffset(8, 8, 5, 5);
            buttonStyle.margin = new RectOffset(2, 2, 3, 3);
            if (uiFont != null) buttonStyle.font = uiFont;

            onStyle = new GUIStyle(buttonStyle);
            onStyle.normal.background = onTex;
            onStyle.hover.background = onHoverTex;
            onStyle.active.background = onHoverTex;

            offStyle = new GUIStyle(buttonStyle);
            offStyle.normal.background = offTex;
            offStyle.hover.background = offHoverTex;
            offStyle.active.background = offHoverTex;

            closeStyle = new GUIStyle(buttonStyle);
            closeStyle.fontSize = 16;
            closeStyle.normal.textColor = new Color(1f, 0.75f, 0.80f);
        }

        private static Texture2D MakeTexture(Color color)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            tex.hideFlags = HideFlags.DontSave;
            return tex;
        }

        private static void DestroyTexture(Texture2D tex)
        {
            if (tex != null) UnityEngine.Object.Destroy(tex);
        }
    }

    [HarmonyPatch(typeof(InputMgr), "Event", new Type[] { typeof(InputAction.CallbackContext) })]
    internal static class InputBlockPatch
    {
        private static bool Prefix()
        {
            return !CheatPanelPlugin.IsPanelVisible;
        }
    }

    [HarmonyPatch(typeof(Player), "Hit")]
    internal static class PlayerHitPatch
    {
        private static bool Prefix()
        {
            return !CheatPanelPlugin.GodMode;
        }
    }

    [HarmonyPatch(typeof(Boss), "Hit")]
    internal static class BossHitPatch
    {
        private static void Prefix(ref float damage, DamageType type)
        {
            if (CheatPanelPlugin.OneHitKill)
            {
                damage = 99999999f;
            }
            else if (CheatPanelPlugin.DamageMultiplier > 1f && type != DamageType.None)
            {
                damage *= CheatPanelPlugin.DamageMultiplier;
            }
        }
    }

    [HarmonyPatch(typeof(SpellChange), "UpdateIcon")]
    internal static class SpellIconPatch
    {
        private static void Postfix()
        {
            if (!CheatPanelPlugin.InfiniteSkills) return;
            if (SpellChange.Instance == null) return;
            if (SpellChange.Instance.QTimes < 99) SpellChange.Instance.QTimes = 99;
            if (SpellChange.Instance.ETimes < 99) SpellChange.Instance.ETimes = 99;
        }
    }
}
