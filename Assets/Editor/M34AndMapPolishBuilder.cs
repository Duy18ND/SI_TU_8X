using System.IO;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Player;
using SiTu8X.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// Idempotent Unity Editor builder for:
    /// 1) M3.4 (T25): MenuCanvas (Sorting Order 80 — Main Menu + Pause Menu per UNITY_UI_DESIGN.md §4.2 & §5.6)
    ///    plus DemoEndingCanvas ("Về màn hình chính") and InGameHudController bindings.
    /// 2) Spacious Ngõ 199 (60m with 2 Hanoi alley bends) + widened Sân Xóm Trọ (18.6m x 14m) + de-cluttered NPCs
    ///    + Night Streetlamp & Cameraman staging for "Hải! Quay xe!" during Đêm đầu tiên.
    /// </summary>
    public static class M34AndMapPolishBuilder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string FontBoldPath = "Assets/Fonts/TMP/BeVietnamPro-Bold SDF.asset";
        private const string FontSemiBoldPath = "Assets/Fonts/TMP/BeVietnamPro-SemiBold SDF.asset";
        private const string FontRegularPath = "Assets/Fonts/TMP/BeVietnamPro-Regular SDF.asset";
        private const string FontMediumPath = "Assets/Fonts/TMP/BeVietnamPro-Medium SDF.asset";

        private static readonly Color32 HudBackplate = new Color32(0x14, 0x16, 0x1C, 0xEB);
        private static readonly Color32 HudBorderOuter = new Color32(0x0B, 0x0C, 0x0F, 0xFF);
        private static readonly Color32 HudBorderInner = new Color32(0xC7, 0x9B, 0x4B, 0xFF);
        private static readonly Color32 HudTextPrimary = new Color32(0xFA, 0xF5, 0xEB, 0xFF);
        private static readonly Color32 HudTextMuted = new Color32(0xB8, 0xAF, 0xA2, 0xFF);
        private static readonly Color32 AccentMoneyGold = new Color32(0xF2, 0xC1, 0x4E, 0xFF);
        private static readonly Color32 PaperBase = new Color32(0xF4, 0xEB, 0xD9, 0xFF);
        private static readonly Color32 PaperTabInactive = new Color32(0xDF, 0xD1, 0xB8, 0xFF);
        private static readonly Color32 PaperHover = new Color32(0xFF, 0xF9, 0xEC, 0xFF);
        private static readonly Color32 InkPrimary = new Color32(0x1E, 0x2B, 0x3A, 0xFF);
        private static readonly Color32 InkSecondary = new Color32(0x5C, 0x66, 0x70, 0xFF);
        private static readonly Color32 StampRed = new Color32(0xC8, 0x37, 0x2D, 0xFF);
        private static readonly Color32 BackdropDim = new Color32(0x12, 0x0E, 0x0A, 0xA6);

        [MenuItem("SiTu8X/Build M3.4 MenuCanvas + Expanded Ngo199 Map")]
        public static void ApplyAll()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            MainAndPauseMenuController menuController = BuildOrRebuildMenuCanvas();
            WireHudAndDemoEnding(menuController);
            ExpandAndDeclutterMap();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            VerifyMenuAndScene(menuController);
            Debug.Log("[M34AndMapPolishBuilder] Built MenuCanvas (Order 80), wired HUD/DemoEnding, expanded Ngõ 199 layout, and passed all M3.4 assertions.");
        }

        private static void VerifyMenuAndScene(MainAndPauseMenuController menu)
        {
            if (menu == null) throw new System.Exception("MenuCanvas controller is null!");

            // Verify Sorting Order 80 per UNITY_UI_DESIGN.md §4.2
            Canvas c = menu.GetComponent<Canvas>();
            if (c == null || c.sortingOrder != 80)
                throw new System.Exception($"Expected MenuCanvas sortingOrder=80, got {(c != null ? c.sortingOrder.ToString() : "null")}");

            // Verify Pause / Resume Time.timeScale + Esc arbitration state machine cleanly on a temporary instance
            var tmpGo = new GameObject("__TempMenuVerify");
            try
            {
                var tmp = tmpGo.AddComponent<MainAndPauseMenuController>();
                tmp.ShowMainMenuOnStart = false;
                Time.timeScale = 1f;

                if (!tmp.CanOpenPauseNow()) throw new System.Exception("Expected CanOpenPauseNow() == true");

                tmp.OpenPause();
                if (!tmp.IsPaused || !Mathf.Approximately(Time.timeScale, 0f))
                    throw new System.Exception($"OpenPause failed: IsPaused={tmp.IsPaused}, timeScale={Time.timeScale}");

                tmp.HandleEscapeKey();
                if (tmp.IsPaused || !Mathf.Approximately(Time.timeScale, 1f))
                    throw new System.Exception($"HandleEscapeKey resume failed: IsPaused={tmp.IsPaused}, timeScale={Time.timeScale}");

                MainAndPauseMenuController.ConsumeEscapeThisFrame();
                if (tmp.CanOpenPauseNow())
                    throw new System.Exception("ConsumeEscapeThisFrame guard failed: Pause must be blocked on same frame");
                tmp.HandleEscapeKey();
                if (tmp.IsPaused)
                    throw new System.Exception("Pause opened despite ConsumeEscapeThisFrame!");

                tmp.ShowMainMenu(resetWorld: false);
                if (!tmp.IsMainMenuOpen || tmp.CanOpenPauseNow())
                    throw new System.Exception("MainMenu failed to block Pause!");
            }
            finally
            {
                Object.DestroyImmediate(tmpGo);
                Time.timeScale = 1f;
            }

            // Verify expanded map coordinates
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            Transform baBa = world != null ? world.transform.Find("Zone1_Ngo199/NPC_BaBa_TraDa") : null;
            Transform coTu = world != null ? world.transform.Find("Zone1_Ngo199/NPC_CoTu_QuanCom") : null;
            Transform hai = world != null ? world.transform.Find("Zone1_Ngo199/Prop_Drama_HaiQuayXe") : null;
            if (baBa == null || coTu == null || hai == null)
                throw new System.Exception("Missing key Ngo199 landmarks after map expansion!");
            if (Vector3.Distance(baBa.position, coTu.position) < 15f)
                throw new System.Exception($"Bà Ba and Cô Tư still too close: {Vector3.Distance(baBa.position, coTu.position):F1}m");
            if (hai.position.z < 48f)
                throw new System.Exception($"Hải! Quay xe! must be moved to night streetlamp near gate (z>=48), got z={hai.position.z:F1}");

            Debug.Log($"[M34Verify] PASS — MenuCanvas Order=80, Pause timeScale 0/1 & Esc guard OK, BaBa↔CoTu={Vector3.Distance(baBa.position, coTu.position):F1}m, HaiQuayXeNight z={hai.position.z:F1}m.");
        }

        private static MainAndPauseMenuController BuildOrRebuildMenuCanvas()
        {
            var existing = GameObject.Find("MenuCanvas");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            TMP_FontAsset fontBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldPath);
            TMP_FontAsset fontSemi = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSemiBoldPath);
            TMP_FontAsset fontMed = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontMediumPath);
            TMP_FontAsset fontReg = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontRegularPath);

            var canvasGo = new GameObject("MenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 80; // UNITY_UI_DESIGN.md §4.2

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // ---------------- MAIN MENU ROOT (Left-aligned, margin-left 110px) ----------------
            GameObject mainMenuRoot = CreatePanel("MainMenuRoot", canvasGo.transform, stretchFull: true);
            var mainCg = mainMenuRoot.AddComponent<CanvasGroup>();

            // Subtle left-side scrim so title stays readable without hiding sunlit Ngõ 199 on the right
            GameObject mainCardOuter = CreatePanel("MainMenuCard_Outer", mainMenuRoot.transform, stretchFull: false);
            var outerRt = mainCardOuter.GetComponent<RectTransform>();
            outerRt.anchorMin = new Vector2(0f, 0.5f);
            outerRt.anchorMax = new Vector2(0f, 0.5f);
            outerRt.pivot = new Vector2(0f, 0.5f);
            outerRt.anchoredPosition = new Vector2(110f, 0f);
            outerRt.sizeDelta = new Vector2(540f, 500f);
            SetImage(mainCardOuter, HudBorderOuter, raycastTarget: false);

            GameObject mainCardBorder = CreateInsetPanel("MainMenuCard_GoldTrim", mainCardOuter.transform, 3f, HudBorderInner);
            GameObject mainCardInner = CreateInsetPanel("MainMenuCard_Bg", mainCardBorder.transform, 2f, HudBackplate);

            // Red stamp tag: HÀ NỘI · THÁNG 6 / 2004
            GameObject badge = CreateRect("YearBadge", mainCardInner.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -38f), new Vector2(270f, 34f));
            SetImage(badge, StampRed, raycastTarget: false);
            CreateText("YearBadgeText", badge.transform, "HÀ NỘI  ·  THÁNG 6 / 2004", fontBold, 16, HudTextPrimary, TextAlignmentOptions.Center, stretchFull: true);

            // Game Title: SĨ TỬ 8X
            GameObject titleGo = CreateRect("GameTitle", mainCardInner.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -86f), new Vector2(-80f, 76f));
            CreateText("TitleLabel", titleGo.transform, "SĨ TỬ 8X", fontBold, 54, HudTextPrimary, TextAlignmentOptions.Left, stretchFull: true);

            // Subtitle: AMERICA ĐÌNH · HÈ 2004
            GameObject subGo = CreateRect("GameSubtitle", mainCardInner.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -154f), new Vector2(-80f, 38f));
            CreateText("SubtitleLabel", subGo.transform, "AMERICA ĐÌNH  ·  HÈ 2004", fontSemi, 23, AccentMoneyGold, TextAlignmentOptions.Left, stretchFull: true);

            // Divider line
            GameObject divider = CreateRect("Divider", mainCardInner.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -206f), new Vector2(-80f, 2f));
            SetImage(divider, new Color32(0xC7, 0x9B, 0x4B, 0x80), raycastTarget: false);

            // Primary Button: Chơi mới
            Button newGameBtn = CreateMenuButton(
                "Btn_NewGame", mainCardInner.transform,
                new Vector2(0f, -238f), new Vector2(-80f, 64f),
                "Chơi mới", fontBold, 24,
                PaperBase, PaperHover, PaperTabInactive, InkPrimary,
                leftAccentColor: StampRed);

            // Secondary Button: Thoát
            Button mainQuitBtn = CreateMenuButton(
                "Btn_MainQuit", mainCardInner.transform,
                new Vector2(0f, -318f), new Vector2(-80f, 56f),
                "Thoát", fontSemi, 21,
                new Color32(0x22, 0x26, 0x30, 0xFF), new Color32(0x32, 0x37, 0x45, 0xFF), new Color32(0x1A, 0x1D, 0x24, 0xFF), HudTextPrimary,
                leftAccentColor: HudBorderInner);

            // Footer controls hint
            GameObject footerGo = CreateRect("FooterHint", mainCardInner.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 24f), new Vector2(-80f, 44f));
            TMP_Text footerTmp = CreateText("FooterText", footerGo.transform,
                "Bản chơi thử v0.1  ·  WASD đi  ·  E/F tương tác  ·  Tab Sổ Tay",
                fontReg, 15, HudTextMuted, TextAlignmentOptions.Left, stretchFull: true);
            footerTmp.textWrappingMode = TextWrappingModes.Normal;

            // ---------------- PAUSE MENU ROOT (Centered 440x370 notebook card on Backdrop_Dim) ----------------
            GameObject pauseMenuRoot = CreatePanel("PauseMenuRoot", canvasGo.transform, stretchFull: true);
            var pauseCg = pauseMenuRoot.AddComponent<CanvasGroup>();
            SetImage(pauseMenuRoot, BackdropDim, raycastTarget: true); // Blocks world clicks when paused

            GameObject pauseOuter = CreatePanel("PauseCard_Outer", pauseMenuRoot.transform, stretchFull: false);
            var pauseCardRt = pauseOuter.GetComponent<RectTransform>();
            pauseCardRt.anchorMin = new Vector2(0.5f, 0.5f);
            pauseCardRt.anchorMax = new Vector2(0.5f, 0.5f);
            pauseCardRt.pivot = new Vector2(0.5f, 0.5f);
            pauseCardRt.anchoredPosition = Vector2.zero;
            pauseCardRt.sizeDelta = new Vector2(440f, 380f);
            SetImage(pauseOuter, HudBorderOuter, raycastTarget: false);

            GameObject pausePaper = CreateInsetPanel("PauseCard_Paper", pauseOuter.transform, 3f, PaperBase);

            // Top red notebook header stripe
            GameObject pauseTopStripe = CreateRect("TopStripe", pausePaper.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                Vector2.zero, new Vector2(0f, 8f));
            SetImage(pauseTopStripe, StampRed, raycastTarget: false);

            // Title: TẠM DỪNG
            GameObject pauseTitleGo = CreateRect("PauseTitle", pausePaper.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -26f), new Vector2(-64f, 48f));
            CreateText("PauseTitleLabel", pauseTitleGo.transform, "TẠM DỪNG", fontBold, 32, InkPrimary, TextAlignmentOptions.Center, stretchFull: true);

            GameObject pauseUnderline = CreateRect("PauseUnderline", pausePaper.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -78f), new Vector2(140f, 3f));
            SetImage(pauseUnderline, StampRed, raycastTarget: false);

            // 3 Pause Buttons: Tiếp tục · Chơi lại từ đầu · Thoát game
            Button resumeBtn = CreateMenuButton(
                "Btn_Resume", pausePaper.transform,
                new Vector2(0f, -104f), new Vector2(-72f, 56f),
                "Tiếp tục", fontBold, 22,
                InkPrimary, new Color32(0x2C, 0x3E, 0x52, 0xFF), new Color32(0x14, 0x1E, 0x28, 0xFF), HudTextPrimary,
                leftAccentColor: AccentMoneyGold);

            Button restartBtn = CreateMenuButton(
                "Btn_Restart", pausePaper.transform,
                new Vector2(0f, -174f), new Vector2(-72f, 54f),
                "Chơi lại từ đầu", fontSemi, 21,
                PaperTabInactive, PaperHover, new Color32(0xCF, 0xBE, 0xA0, 0xFF), InkPrimary,
                leftAccentColor: InkSecondary);

            Button pauseQuitBtn = CreateMenuButton(
                "Btn_PauseQuit", pausePaper.transform,
                new Vector2(0f, -244f), new Vector2(-72f, 54f),
                "Thoát game", fontSemi, 21,
                new Color32(0xF0, 0xDC, 0xD8, 0xFF), new Color32(0xFA, 0xE8, 0xE5, 0xFF), new Color32(0xE2, 0xC6, 0xC0, 0xFF), StampRed,
                leftAccentColor: StampRed);

            GameObject pauseHintGo = CreateRect("PauseHint", pausePaper.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 18f), new Vector2(-64f, 28f));
            CreateText("PauseHintLabel", pauseHintGo.transform, "[Esc] Tiếp tục trò chơi", fontMed, 16, InkSecondary, TextAlignmentOptions.Center, stretchFull: true);

            pauseMenuRoot.SetActive(false);

            // Attach & wire MainAndPauseMenuController
            var controller = canvasGo.AddComponent<MainAndPauseMenuController>();
            var so = new SerializedObject(controller);
            so.FindProperty("showMainMenuOnStart").boolValue = true;
            so.FindProperty("gameStateHost").objectReferenceValue = Object.FindAnyObjectByType<GameStateHost>();
            so.FindProperty("playerController").objectReferenceValue = Object.FindAnyObjectByType<FirstPersonController>();
            so.FindProperty("interactionRaycaster").objectReferenceValue = Object.FindAnyObjectByType<InteractionRaycaster>();
            so.FindProperty("hudController").objectReferenceValue = Object.FindAnyObjectByType<InGameHudController>();
            so.FindProperty("notebookController").objectReferenceValue = Object.FindAnyObjectByType<NotebookUIController>();
            so.FindProperty("inspectController").objectReferenceValue = Object.FindAnyObjectByType<InspectCanvasController>();
            so.FindProperty("openingController").objectReferenceValue = Object.FindAnyObjectByType<OpeningCanvasController>();
            so.FindProperty("demoEndingController").objectReferenceValue = Object.FindAnyObjectByType<DemoEndingUIController>();

            so.FindProperty("mainMenuRoot").objectReferenceValue = mainMenuRoot;
            so.FindProperty("mainMenuCanvasGroup").objectReferenceValue = mainCg;
            so.FindProperty("newGameButton").objectReferenceValue = newGameBtn;
            so.FindProperty("mainQuitButton").objectReferenceValue = mainQuitBtn;

            so.FindProperty("pauseMenuRoot").objectReferenceValue = pauseMenuRoot;
            so.FindProperty("pauseCanvasGroup").objectReferenceValue = pauseCg;
            so.FindProperty("pauseCardRect").objectReferenceValue = pauseCardRt;
            so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("restartButton").objectReferenceValue = restartBtn;
            so.FindProperty("pauseQuitButton").objectReferenceValue = pauseQuitBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            return controller;
        }

        private static void WireHudAndDemoEnding(MainAndPauseMenuController menuController)
        {
            // 1. Wire HUD canvases to hide cleanly while Main Menu is shown
            var hud = Object.FindAnyObjectByType<InGameHudController>();
            if (hud != null)
            {
                var staticHud = GameObject.Find("HUD_StaticCanvas");
                var dynamicHud = GameObject.Find("HUD_DynamicCanvas");
                var hudSo = new SerializedObject(hud);
                var arrProp = hudSo.FindProperty("hudCanvasesToHideOnMenu");
                if (arrProp != null)
                {
                    arrProp.ClearArray();
                    int idx = 0;
                    if (staticHud != null)
                    {
                        arrProp.InsertArrayElementAtIndex(idx);
                        arrProp.GetArrayElementAtIndex(idx++).objectReferenceValue = staticHud;
                    }
                    if (dynamicHud != null)
                    {
                        arrProp.InsertArrayElementAtIndex(idx);
                        arrProp.GetArrayElementAtIndex(idx++).objectReferenceValue = dynamicHud;
                    }
                    hudSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // 2. Wire DemoEndingUIController button 2 -> "Về màn hình chính" per UNITY_UI_DESIGN.md §5.6
            var demoEnding = Object.FindAnyObjectByType<DemoEndingUIController>();
            if (demoEnding != null)
            {
                var endSo = new SerializedObject(demoEnding);
                var menuProp = endSo.FindProperty("menuController");
                if (menuProp != null)
                {
                    menuProp.objectReferenceValue = menuController;
                    endSo.ApplyModifiedPropertiesWithoutUndo();
                }

                var btn2Obj = endSo.FindProperty("replaySkipOpeningButton")?.objectReferenceValue as Button;
                if (btn2Obj != null)
                {
                    TMP_Text lbl = btn2Obj.GetComponentInChildren<TMP_Text>(includeInactive: true);
                    if (lbl != null) lbl.text = "Về màn hình chính";
                }
            }

            // 3. Ensure FirstPersonController lets MenuCanvas own Escape key
            var fpc = Object.FindAnyObjectByType<FirstPersonController>();
            if (fpc != null)
            {
                var fpcSo = new SerializedObject(fpc);
                var escProp = fpcSo.FindProperty("toggleCursorOnEscape");
                if (escProp != null)
                {
                    escProp.boolValue = false;
                    fpcSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void ExpandAndDeclutterMap()
        {
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null)
            {
                Debug.LogWarning("[M34AndMapPolishBuilder] World_Ngo199_Greybox not found; skipped map expansion.");
                return;
            }

            Transform zone1 = world.transform.Find("Zone1_Ngo199");
            Transform zone2 = world.transform.Find("Zone2_SanXomTro");
            Transform zone3 = world.transform.Find("Zone3_Room405_Inspect");
            Transform zone4 = world.transform.Find("Zone4_Room404_CleanAndNight");
            Transform encRoot = world.transform.Find("DynamicEncounters_Root");

            // ---------------- ZONE 1: Spacious 60m Ngõ 199 with 2 sightline-breaking alley bends ----------------
            if (zone1 != null)
            {
                SetTransform(zone1, "Ground_Ngo199", new Vector3(0f, -0.25f, 26.0f), new Vector3(11.2f, 0.5f, 60.0f));
                SetTransform(zone1, "Wall_AlleyEntrance", new Vector3(0f, 2.2f, -4.25f), new Vector3(11.5f, 4.4f, 0.5f));
                SetTransform(zone1, "Wall_AlleyLeft", new Vector3(-5.6f, 2.2f, 26.0f), new Vector3(0.5f, 4.4f, 60.5f));
                SetTransform(zone1, "Wall_AlleyRight", new Vector3(5.6f, 2.2f, 26.0f), new Vector3(0.5f, 4.4f, 60.5f));

                // Reuse wall material for 2 staggered Hanoi house projections (breaks straight-tube sightline)
                Material wallMat = GetSharedMaterial(zone1.Find("Wall_AlleyLeft"));
                CreateOrUpdateCube(zone1, "Alley_HouseWing_Left", new Vector3(-3.8f, 2.2f, 20.0f), new Vector3(3.2f, 4.4f, 4.0f), wallMat);
                CreateOrUpdateCube(zone1, "Alley_HouseWing_Right", new Vector3(3.8f, 2.2f, 36.5f), new Vector3(3.2f, 4.4f, 4.0f), wallMat);

                // Evenly distributed landmarks across 60m alley
                SetPosition(zone1, "Zone_Intro_Ngo199", new Vector3(0f, 1.2f, 2.8f));
                SetPosition(zone1, "Prop_Balo_Tung", new Vector3(0.7f, 0.25f, 2.6f));
                SetPosition(zone1, "NPC_BaBa_TraDa", new Vector3(-3.2f, 0.9f, 9.0f));
                SetPosition(zone1, "Prop_CotDien_ToRoi", new Vector3(-4.2f, 1.5f, 15.5f));
                SetPosition(zone1, "Prop_ToRoi_Lo99", new Vector3(-3.8f, 1.4f, 15.5f));
                SetPosition(zone1, "NPC_CoTu_QuanCom", new Vector3(3.6f, 0.8f, 27.5f));
                SetPosition(zone1, "Prop_Booth_VNET", new Vector3(4.1f, 1.25f, 43.0f));
                SetPosition(zone1, "Prop_Shop_ChuTam", new Vector3(-4.2f, 1.3f, 47.0f));

                // Gate moved cleanly to z = 55.2 (+26.0m)
                SetPosition(zone1, "Gate_PillarL", new Vector3(-3.0f, 1.8f, 55.2f));
                SetPosition(zone1, "Gate_PillarR", new Vector3(3.0f, 1.8f, 55.2f));
                SetPosition(zone1, "Gate_SignRed", new Vector3(0f, 3.4f, 55.2f));
                SetPosition(zone1, "Prop_BangNoiQuy_Cong", new Vector3(-2.4f, 1.4f, 54.9f));
                SetPosition(zone1, "Zone_Gate_XomTro", new Vector3(0f, 1.4f, 55.2f));
                SetPosition(zone1, "Blocker_XomTroGate", new Vector3(0f, 1.5f, 55.7f));

                // Move "Hải! Quay xe!" to Night Streetlamp right outside Xóm Trọ gate (z = 51.6)
                Transform haiDrama = zone1.Find("Prop_Drama_HaiQuayXe");
                if (haiDrama != null)
                {
                    haiDrama.localPosition = new Vector3(-2.4f, 0.9f, 51.6f);

                    // Add greybox 2004 cameraman bystander recording the night argument (child of Prop_Drama_HaiQuayXe so it hides/shows together)
                    Material dramaMat = GetSharedMaterial(haiDrama);
                    CreateOrUpdateCube(haiDrama, "Bystander_Cameraman2004", new Vector3(2.2f, 0.0f, -0.9f), new Vector3(0.45f, 0.95f, 0.45f), dramaMat);
                    CreateOrUpdateCube(haiDrama, "Camcorder_2004", new Vector3(1.9f, 0.32f, -0.65f), new Vector3(0.18f, 0.14f, 0.28f), wallMat);

                    // Ensure WorldTriggerInteractable prompt reflects Night setting
                    var wti = haiDrama.GetComponent<WorldTriggerInteractable>();
                    if (wti != null)
                    {
                        var wtiSo = new SerializedObject(wti);
                        wtiSo.FindProperty("displayName").stringValue = "Cặp đôi cãi nhau dưới đèn đường (Hải! Quay xe!)";
                        wtiSo.FindProperty("interactPromptE").stringValue = "Xem cãi nhau";
                        wtiSo.ApplyModifiedPropertiesWithoutUndo();
                    }
                }

                // Dedicated Night Streetlamp Pole + Amber Point Light right over "Hải! Quay xe!"
                CreateOrUpdateCube(zone1, "Prop_StreetLampPole_Night", new Vector3(-4.6f, 2.2f, 51.6f), new Vector3(0.22f, 4.4f, 0.22f), wallMat);
                GameObject lampLightObj = EnsureNightStreetLampLight(zone1, new Vector3(-3.6f, 4.1f, 51.6f));

                // Wire DynamicEncounterDirector night drama + sun + streetlamp
                var director = Object.FindAnyObjectByType<DynamicEncounterDirector>();
                if (director != null)
                {
                    var dirSo = new SerializedObject(director);
                    if (haiDrama != null)
                    {
                        dirSo.FindProperty("haiQuayXeNightRoot").objectReferenceValue = haiDrama.gameObject;
                    }
                    var sunGo = GameObject.Find("Sun_HaNoi2004");
                    if (sunGo != null)
                    {
                        dirSo.FindProperty("sunLight").objectReferenceValue = sunGo.GetComponentInChildren<Light>();
                    }
                    dirSo.FindProperty("nightStreetLampLight").objectReferenceValue = lampLightObj;
                    dirSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // ---------------- ZONE 2, 3, 4: Widened Courtyard (18.6m x 14m) at z = 56..70 ----------------
            if (zone2 != null)
            {
                zone2.localPosition = Vector3.zero;
                SetTransform(zone2, "Ground_Courtyard", new Vector3(0f, -0.25f, 63.0f), new Vector3(18.6f, 0.5f, 14.0f));
                SetTransform(zone2, "Wall_CourtFrontL", new Vector3(-6.2f, 2.2f, 56.0f), new Vector3(6.4f, 4.4f, 0.5f));
                SetTransform(zone2, "Wall_CourtFrontR", new Vector3(6.2f, 2.2f, 56.0f), new Vector3(6.4f, 4.4f, 0.5f));
                SetTransform(zone2, "Wall_CourtLeft_A", new Vector3(-9.0f, 2.2f, 58.9f), new Vector3(0.5f, 4.4f, 5.8f));
                SetTransform(zone2, "Wall_CourtLeft_B", new Vector3(-9.0f, 2.2f, 67.1f), new Vector3(0.5f, 4.4f, 5.8f));
                SetTransform(zone2, "Wall_CourtLeft_Lintel", new Vector3(-9.0f, 3.6f, 63.0f), new Vector3(0.5f, 1.6f, 2.4f));
                SetTransform(zone2, "Wall_CourtRight_A", new Vector3(9.0f, 2.2f, 58.9f), new Vector3(0.5f, 4.4f, 5.8f));
                SetTransform(zone2, "Wall_CourtRight_B", new Vector3(9.0f, 2.2f, 67.1f), new Vector3(0.5f, 4.4f, 5.8f));
                SetTransform(zone2, "Wall_CourtRight_Lintel", new Vector3(9.0f, 3.6f, 63.0f), new Vector3(0.5f, 1.6f, 2.4f));
                SetTransform(zone2, "Wall_CourtBack", new Vector3(0f, 2.2f, 70.2f), new Vector3(19.0f, 4.4f, 0.5f));

                SetPosition(zone2, "Blocker_Door404", new Vector3(9.0f, 1.4f, 63.0f));
                SetPosition(zone2, "NPC_BaSau", new Vector3(-4.2f, 0.9f, 60.5f));
                SetPosition(zone2, "Prop_Thermos_BinhMinh", new Vector3(5.2f, 0.7f, 68.2f));
            }

            if (zone3 != null)
            {
                zone3.localPosition = new Vector3(-1.8f, 0f, 26.0f);
            }

            if (zone4 != null)
            {
                zone4.localPosition = new Vector3(1.8f, 0f, 26.0f);
            }

            // ---------------- DYNAMIC MEME ENCOUNTERS: De-cluttered, non-overlapping positions ----------------
            if (encRoot != null)
            {
                SetPosition(encRoot, "Enc_2_Reviewer_BaBa", new Vector3(0.4f, 0f, 11.2f));
                SetPosition(encRoot, "Enc_1_GiangHo_CoTu", new Vector3(0.6f, 0f, 29.8f));
                SetPosition(encRoot, "Enc_3_Livestream_SanXomTro", new Vector3(2.8f, 0f, 61.5f));
                SetPosition(encRoot, "Enc_4_DaCap_Cua404", new Vector3(8.2f, 0f, 63.0f));
                SetPosition(encRoot, "Enc_5_Wibu_SanDem", new Vector3(-3.8f, 0f, 67.8f));

                // Refresh display names on meme interactables to match 2004-accurate labels
                UpdateTriggerDisplayName(encRoot.Find("Enc_2_Reviewer_BaBa"), "Chuyên Gia Diễn Đàn");
                UpdateTriggerDisplayName(encRoot.Find("Enc_1_GiangHo_CoTu"), "Anh Cả Đạo Lý & Đàn Em");
                UpdateTriggerDisplayName(encRoot.Find("Enc_3_Livestream_SanXomTro"), "Dân Chơi Đài Cassette Múa Quạt");
                UpdateTriggerDisplayName(encRoot.Find("Enc_4_DaCap_Cua404"), "Chủ Tịch Đa Cấp 2004");
                UpdateTriggerDisplayName(encRoot.Find("Enc_5_Wibu_SanDem"), "Anh Phòng 402 Quấn Chăn Kết Ấn");
            }
        }

        private static GameObject EnsureNightStreetLampLight(Transform parent, Vector3 localPos)
        {
            Transform existing = parent.Find("NightStreetLamp_Light");
            GameObject go = existing != null ? existing.gameObject : new GameObject("NightStreetLamp_Light");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            Light pt = go.GetComponent<Light>();
            if (pt == null) pt = go.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = new Color(1.0f, 0.78f, 0.36f, 1f); // Warm 2004 Hanoi sodium streetlamp
            pt.intensity = 18f;
            pt.range = 16f;
            pt.shadows = LightShadows.None;
            go.SetActive(false); // Activated by DynamicEncounterDirector at Đêm đầu tiên
            return go;
        }

        private static void UpdateTriggerDisplayName(Transform root, string newName)
        {
            if (root == null) return;
            var wti = root.GetComponentInChildren<WorldTriggerInteractable>(includeInactive: true);
            if (wti == null) return;
            var so = new SerializedObject(wti);
            so.FindProperty("displayName").stringValue = newName;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetPosition(Transform parent, string childName, Vector3 localPos)
        {
            Transform t = parent.Find(childName);
            if (t != null) t.localPosition = localPos;
        }

        private static void SetTransform(Transform parent, string childName, Vector3 localPos, Vector3 localScale)
        {
            Transform t = parent.Find(childName);
            if (t != null)
            {
                t.localPosition = localPos;
                t.localScale = localScale;
            }
        }

        private static Material GetSharedMaterial(Transform t)
        {
            if (t == null) return null;
            var r = t.GetComponent<Renderer>();
            return r != null ? r.sharedMaterial : null;
        }

        private static void CreateOrUpdateCube(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            Transform existing = parent.Find(name);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(parent, false);
            }

            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = localScale;

            if (mat != null)
            {
                var rend = go.GetComponent<Renderer>();
                if (rend != null) rend.sharedMaterial = mat;
            }
        }

        // ---------------- uGUI Helpers ----------------

        private static GameObject CreatePanel(string name, Transform parent, bool stretchFull)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            if (stretchFull)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            return go;
        }

        private static GameObject CreateInsetPanel(string name, Transform parent, float inset, Color32 color)
        {
            GameObject go = CreatePanel(name, parent, stretchFull: true);
            var rt = go.GetComponent<RectTransform>();
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            SetImage(go, color, raycastTarget: false);
            return go;
        }

        private static GameObject CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return go;
        }

        private static Image SetImage(GameObject go, Color32 color, bool raycastTarget)
        {
            var img = go.GetComponent<Image>();
            if (img == null) img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, TMP_FontAsset font, float size, Color32 color, TextAlignmentOptions align, bool stretchFull)
        {
            GameObject go = CreatePanel(name, parent, stretchFull);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            if (font != null) tmp.font = font;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static Button CreateMenuButton(
            string name,
            Transform parent,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            string label,
            TMP_FontAsset font,
            float fontSize,
            Color32 normalColor,
            Color32 hoverColor,
            Color32 pressedColor,
            Color32 textColor,
            Color32 leftAccentColor)
        {
            GameObject btnGo = CreateRect(name, parent,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                anchoredPos, sizeDelta);
            Image bg = SetImage(btnGo, normalColor, raycastTarget: true);

            // Left accent strip (6px per UNITY_UI_DESIGN.md §5.2)
            GameObject accent = CreateRect("LeftAccent", btnGo.transform,
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f),
                Vector2.zero, new Vector2(6f, 0f));
            SetImage(accent, leftAccentColor, raycastTarget: false);

            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = bg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(
                hoverColor.r / (float)Mathf.Max(1, (int)normalColor.r),
                hoverColor.g / (float)Mathf.Max(1, (int)normalColor.g),
                hoverColor.b / (float)Mathf.Max(1, (int)normalColor.b),
                1f);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            cb.selectedColor = cb.highlightedColor;
            cb.fadeDuration = 0.09f;
            btn.colors = cb;

            TMP_Text txt = CreateText("Label", btnGo.transform, label, font, fontSize, textColor, TextAlignmentOptions.Center, stretchFull: true);
            txt.margin = new Vector4(12f, 0f, 12f, 0f);
            return btn;
        }
    }
}
