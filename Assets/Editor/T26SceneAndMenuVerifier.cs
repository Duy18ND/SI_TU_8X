using System;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// M4a (T26) Scene & Runtime Wiring Verifier:
    /// Runs in Unity batchmode against Assets/Scenes/Ngo199.unity to prove:
    /// 1) Case 5 Gate wiring (Zone_Gate_XomTro trigger sits in front of physical Blocker_XomTroGate on flag:reached_xomtro).
    /// 2) Night Trilight atmosphere transition (DynamicEncounterDirector darkens sky/equator/ground + activates NightStreetLamp_Light,
    ///    and cleanly restores exact daytime Trilight colors).
    /// 3) MainAndPauseMenuController full state machine & DemoEndingCanvas "Về màn hình chính" binding.
    /// </summary>
    public static class T26SceneAndMenuVerifier
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";

        [MenuItem("SiTu8X/Verify T26 (Scene Gate, Night Trilight, MenuCanvas)")]
        public static void Run()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            VerifyGateAndDoorBlockers();
            VerifyNightTrilightAtmosphere();
            VerifyMainAndPauseMenuLifecycle();

            Debug.Log("[T26Verify] ALL CHECKS PASSED — Gate Ca 5 wiring, Night Trilight atmosphere, and MenuCanvas Esc/TimeScale/DemoEnding verified cleanly.");
        }

        private static void VerifyGateAndDoorBlockers()
        {
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) throw new Exception("World_Ngo199_Greybox missing!");

            Transform gateZone = world.transform.Find("Zone1_Ngo199/Zone_Gate_XomTro");
            Transform gateBlocker = world.transform.Find("Zone1_Ngo199/Blocker_XomTroGate");
            Transform door404Blocker = world.transform.Find("Zone2_SanXomTro/Blocker_Door404");

            if (gateZone == null) throw new Exception("Zone_Gate_XomTro missing!");
            if (gateBlocker == null) throw new Exception("Blocker_XomTroGate missing!");
            if (door404Blocker == null) throw new Exception("Blocker_Door404 missing!");

            // Verify Zone_Gate_XomTro trigger collider & triggerId
            var zt = gateZone.GetComponent<WorldZoneTrigger>();
            var zCol = gateZone.GetComponent<Collider>();
            if (zt == null || zCol == null || !zCol.isTrigger)
                throw new Exception("Zone_Gate_XomTro must have WorldZoneTrigger + isTrigger Collider!");
            var zSo = new SerializedObject(zt);
            string trgId = zSo.FindProperty("triggerId").stringValue;
            if (trgId != "TRG_GATE")
                throw new Exception($"Expected Zone_Gate_XomTro triggerId='TRG_GATE', got '{trgId}'");
            if (zSo.FindProperty("gameStateHost").objectReferenceValue == null)
                throw new Exception("Zone_Gate_XomTro gameStateHost is null!");

            // Verify Blocker_XomTroGate physical collider & openCondition
            var cbGate = gateBlocker.GetComponent<ConditionalBlocker>();
            var bCol = gateBlocker.GetComponent<Collider>();
            if (cbGate == null || bCol == null || bCol.isTrigger)
                throw new Exception("Blocker_XomTroGate must have ConditionalBlocker + solid (non-trigger) Collider!");
            var bSo = new SerializedObject(cbGate);
            string gateCond = bSo.FindProperty("openCondition").stringValue;
            if (gateCond != "flag:reached_xomtro")
                throw new Exception($"Expected Blocker_XomTroGate openCondition='flag:reached_xomtro', got '{gateCond}'");
            if (bSo.FindProperty("gameStateHost").objectReferenceValue == null)
                throw new Exception("Blocker_XomTroGate gameStateHost is null!");

            // Zone trigger must sit slightly IN FRONT of solid blocker so player gets reminder line when bumping gate
            if (gateZone.position.z >= gateBlocker.position.z)
                throw new Exception($"Zone_Gate_XomTro (z={gateZone.position.z:F2}) must be in front of Blocker_XomTroGate (z={gateBlocker.position.z:F2})!");

            // Verify Room 404 door blocker
            var cbDoor = door404Blocker.GetComponent<ConditionalBlocker>();
            var dCol = door404Blocker.GetComponent<Collider>();
            if (cbDoor == null || dCol == null || dCol.isTrigger)
                throw new Exception("Blocker_Door404 must have ConditionalBlocker + solid Collider!");
            var dSo = new SerializedObject(cbDoor);
            if (dSo.FindProperty("openCondition").stringValue != "flag:rented_404")
                throw new Exception("Blocker_Door404 openCondition must be 'flag:rented_404'!");

            Debug.Log($"[T26Verify] Gate Ca 5 OK — Zone_Gate_XomTro(z={gateZone.position.z:F1}, TRG_GATE) sits in front of solid Blocker_XomTroGate(z={gateBlocker.position.z:F1}, flag:reached_xomtro) + Blocker_Door404(flag:rented_404).");
        }

        private static void VerifyNightTrilightAtmosphere()
        {
            var director = UnityEngine.Object.FindAnyObjectByType<DynamicEncounterDirector>();
            if (director == null) throw new Exception("DynamicEncounterDirector missing in Ngo199.unity!");

            var dirSo = new SerializedObject(director);
            var sun = dirSo.FindProperty("sunLight").objectReferenceValue as Light;
            var lamp = dirSo.FindProperty("nightStreetLampLight").objectReferenceValue as GameObject;
            var haiRoot = dirSo.FindProperty("haiQuayXeNightRoot").objectReferenceValue as GameObject;
            if (sun == null) throw new Exception("DynamicEncounterDirector.sunLight is null!");
            if (lamp == null) throw new Exception("DynamicEncounterDirector.nightStreetLampLight is null!");
            if (haiRoot == null) throw new Exception("DynamicEncounterDirector.haiQuayXeNightRoot is null!");

            Color origSky = RenderSettings.ambientSkyColor;
            Color origEquator = RenderSettings.ambientEquatorColor;
            Color origGround = RenderSettings.ambientGroundColor;
            float origSunIntensity = sun.intensity;
            AmbientMode mode = RenderSettings.ambientMode;

            try
            {
                director.CaptureDayAtmosphereIfNeeded();

                // Transition to Night (Đêm đầu tiên)
                director.ApplyAtmosphere(isNight: true);
                if (!director.IsNightAtmosphereApplied)
                    throw new Exception("IsNightAtmosphereApplied should be true!");
                if (sun.intensity >= 0.3f)
                    throw new Exception($"Night sun intensity too bright: {sun.intensity}");
                if (RenderSettings.ambientSkyColor.r > 0.2f || RenderSettings.ambientEquatorColor.r > 0.2f || RenderSettings.ambientGroundColor.r > 0.2f)
                    throw new Exception($"Night Trilight ambient colors not darkened! sky={RenderSettings.ambientSkyColor}, eq={RenderSettings.ambientEquatorColor}, gnd={RenderSettings.ambientGroundColor}");
                if (!lamp.activeSelf)
                    throw new Exception("NightStreetLamp_Light did not activate at night!");

                // Restore Daytime cleanly
                director.ApplyAtmosphere(isNight: false);
                if (director.IsNightAtmosphereApplied)
                    throw new Exception("IsNightAtmosphereApplied should be false after day restore!");
                if (!Mathf.Approximately(sun.intensity, origSunIntensity))
                    throw new Exception($"Day sun intensity not restored: expected {origSunIntensity}, got {sun.intensity}");
                if (RenderSettings.ambientSkyColor != origSky || RenderSettings.ambientEquatorColor != origEquator || RenderSettings.ambientGroundColor != origGround)
                    throw new Exception("Day Trilight ambient colors not restored identically!");
                if (lamp.activeSelf)
                    throw new Exception("NightStreetLamp_Light remained active in daytime!");
            }
            finally
            {
                director.ApplyAtmosphere(isNight: false);
            }

            Debug.Log($"[T26Verify] Night Trilight OK — AmbientMode={mode}, Night darkened sky/equator/ground & activated streetlamp, Daytime restored identically.");
        }

        private static void VerifyMainAndPauseMenuLifecycle()
        {
            var menu = UnityEngine.Object.FindAnyObjectByType<MainAndPauseMenuController>();
            if (menu == null) throw new Exception("MainAndPauseMenuController missing in Ngo199.unity!");

            var canvas = menu.GetComponent<Canvas>();
            if (canvas == null || canvas.sortingOrder != 80)
                throw new Exception($"Expected MenuCanvas sortingOrder=80, got {(canvas != null ? canvas.sortingOrder.ToString() : "null")}");

            var mSo = new SerializedObject(menu);
            string[] requiredProps =
            {
                "gameStateHost", "playerController", "interactionRaycaster", "hudController",
                "notebookController", "inspectController", "openingController", "demoEndingController",
                "mainMenuRoot", "mainMenuCanvasGroup", "newGameButton", "mainQuitButton",
                "pauseMenuRoot", "pauseCanvasGroup", "pauseCardRect", "resumeButton", "restartButton", "pauseQuitButton"
            };
            foreach (string prop in requiredProps)
            {
                if (mSo.FindProperty(prop)?.objectReferenceValue == null)
                    throw new Exception($"MenuCanvas binding '{prop}' is null!");
            }

            // Verify DemoEndingUIController -> Main Menu button wiring
            var ending = UnityEngine.Object.FindAnyObjectByType<DemoEndingUIController>();
            if (ending == null) throw new Exception("DemoEndingUIController missing!");
            var eSo = new SerializedObject(ending);
            if (eSo.FindProperty("menuController")?.objectReferenceValue != menu)
                throw new Exception("DemoEndingUIController.menuController is not wired to MainAndPauseMenuController!");
            var btn2 = eSo.FindProperty("replaySkipOpeningButton")?.objectReferenceValue as Button;
            TMP_Text btn2Lbl = btn2 != null ? btn2.GetComponentInChildren<TMP_Text>(includeInactive: true) : null;
            if (btn2Lbl == null || btn2Lbl.text != "Về màn hình chính")
                throw new Exception($"Expected DemoEnding button 2 label 'Về màn hình chính', got '{btn2Lbl?.text}'");

            // Exercise Pause / Resume / Esc guard / Restart / MainMenu state machine on an isolated instance
            var tmpGo = new GameObject("__T26MenuLifecycleTest");
            try
            {
                var tmp = tmpGo.AddComponent<MainAndPauseMenuController>();
                tmp.ShowMainMenuOnStart = false;
                Time.timeScale = 1f;

                tmp.ShowMainMenu(resetWorld: false);
                if (!tmp.IsMainMenuOpen || tmp.IsPaused || !MainAndPauseMenuController.IsAnyMenuOpen || tmp.CanOpenPauseNow())
                    throw new Exception("MainMenu state assertions failed!");

                tmp.StartNewGame();
                if (tmp.IsMainMenuOpen || tmp.IsPaused || MainAndPauseMenuController.IsAnyMenuOpen || !Mathf.Approximately(Time.timeScale, 1f))
                    throw new Exception("StartNewGame state assertions failed!");

                tmp.OpenPause();
                if (!tmp.IsPaused || !MainAndPauseMenuController.IsAnyMenuOpen || !Mathf.Approximately(Time.timeScale, 0f))
                    throw new Exception("OpenPause failed to freeze Time.timeScale=0!");

                tmp.ResumeGame();
                if (tmp.IsPaused || MainAndPauseMenuController.IsAnyMenuOpen || !Mathf.Approximately(Time.timeScale, 1f))
                    throw new Exception("ResumeGame failed to restore Time.timeScale=1!");

                // Esc consumption guard (simulates Inspect/Notebook/Opening closing on same frame)
                MainAndPauseMenuController.ConsumeEscapeThisFrame();
                tmp.HandleEscapeKey();
                if (tmp.IsPaused || !Mathf.Approximately(Time.timeScale, 1f))
                    throw new Exception("Esc consumption guard failed!");

                // Restart from Pause must restore timeScale = 1 and close Pause
                tmp.OpenPause();
                tmp.RestartFromBeginning();
                if (tmp.IsPaused || !Mathf.Approximately(Time.timeScale, 1f))
                    throw new Exception("RestartFromBeginning failed to unpause & restore timeScale=1!");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(tmpGo);
                Time.timeScale = 1f;
            }

            Debug.Log("[T26Verify] MenuCanvas Lifecycle OK — All 18 bindings, DemoEnding 'Về màn hình chính', Pause/Resume/Esc/Restart verified.");
        }
    }
}
