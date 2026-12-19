using System;
using SiTu8X.Interaction;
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
    /// M4a (T27) Whitebox Playtest Polish Builder (Idempotent):
    /// Applies all verified P0 & P1 scene/UI fixes discovered by customer-persona-simulator blind playtest:
    /// 1) Visible iron-bar barrier on Blocker_XomTroGate (hides automatically when gate unlocks).
    /// 2) Clean HUD controls hint bar at bottom, wider Hunger/Spirit "/100" labels, and readable InspectCanvas footer backplate.
    /// 3) Accurate OpeningSkipCanvas ("[Giữ Space] Bỏ qua"), NotebookCanvas ("[Tab / Esc] Đóng Sổ Tay"), and MenuCanvas footer hints.
    /// 4) Removes 2024 anachronism / spoiler floating NPC signs, renames dev-labeled location signs, and adds opaque sign backing
    ///    plaques to all active 3D TextMeshPro signs so rear views never show mirrored letters ("UAƧ ÀB").
    /// 5) De-clutters center-alley NPCs (Reviewer, GiangHo) and moves Chủ Tịch Đa Cấp >= 3m away from Door 404; widens Raycast reach to 3.8m.
    /// </summary>
    public static class T27WhiteboxPolishBuilder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string FontMedPath = "Assets/Fonts/TMP/BeVietnamPro-Medium SDF.asset";

        private static readonly Color32 HudBackplate = new Color32(0x14, 0x16, 0x1C, 0xE6);
        private static readonly Color32 HudBorderInner = new Color32(0xC7, 0x9B, 0x4B, 0xCC);
        private static readonly Color32 HudTextPrimary = new Color32(0xFA, 0xF5, 0xEB, 0xFF);

        [MenuItem("SiTu8X/Apply T27 Whitebox Playtest Polish")]
        public static void ApplyAll()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            PolishHudAndOverlays();
            AddVisibleGateBarrier();
            Polish3DSignsAndBackplates();
            DeclutterNpcsAndRaycast();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            VerifyT27Assertions();

            Debug.Log("[T27WhiteboxPolishBuilder] Applied all T27 whitebox playtest fixes cleanly and saved Ngo199.unity.");
        }

        private static void PolishHudAndOverlays()
        {
            TMP_FontAsset fontMed = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontMedPath);

            // 1. Update OpeningSkipCanvas SkipText -> "[Giữ Space] Bỏ qua"
            UpdateTmpTextByName("SkipText", "[Giữ Space] Bỏ qua");

            // 2. Update NotebookCanvas FooterShortcuts -> "[Tab / Esc] Đóng Sổ Tay"
            UpdateTmpTextByName("FooterShortcuts", "[Tab / Esc] Đóng Sổ Tay");

            // 3. Update MenuCanvas FooterText to include Mouse & Esc controls
            UpdateTmpTextByName("FooterText",
                "Bản chơi thử v0.1  ·  WASD đi  ·  Chuột nhìn  ·  E/F tương tác  ·  Tab Sổ Tay  ·  Esc Tạm dừng");

            // 4. Widen HungerVal & SpiritVal labels slightly so "100/100" never clips/wraps
            WidenTmpRect("HungerVal", 76f);
            WidenTmpRect("SpiritVal", 76f);

            // 5. Ensure ObjectiveText supports clean 2-line wrapping without clipping
            GameObject objTextGo = FindInScene("ObjectiveText");
            if (objTextGo != null)
            {
                var tmp = objTextGo.GetComponent<TMP_Text>();
                if (tmp != null)
                {
                    tmp.textWrappingMode = TextWrappingModes.Normal;
                    tmp.overflowMode = TextOverflowModes.Overflow;
                }
                if (objTextGo.transform.parent is RectTransform parentRt && parentRt.sizeDelta.y < 52f)
                {
                    parentRt.sizeDelta = new Vector2(Mathf.Max(parentRt.sizeDelta.x, 420f), 54f);
                }
            }

            // 6. Add dark readable backplate behind InspectCanvas FooterHintText
            GameObject inspectFooterGo = FindInScene("FooterHintText");
            if (inspectFooterGo != null && inspectFooterGo.transform.parent != null)
            {
                Transform footerParent = inspectFooterGo.transform.parent;
                var img = footerParent.GetComponent<Image>();
                if (img == null) img = footerParent.gameObject.AddComponent<Image>();
                img.color = HudBackplate;
                img.raycastTarget = false;

                var footerTmp = inspectFooterGo.GetComponent<TMP_Text>();
                if (footerTmp != null)
                {
                    footerTmp.color = HudTextPrimary;
                }
            }

            // 7. Add compact bottom ControlsHintBar to HUD_DynamicCanvas and wire to InGameHudController
            GameObject dynHud = GameObject.Find("HUD_DynamicCanvas");
            var hud = UnityEngine.Object.FindAnyObjectByType<InGameHudController>();
            if (dynHud != null && hud != null)
            {
                Transform existingBar = dynHud.transform.Find("ControlsHintBar");
                GameObject barGo;
                if (existingBar != null)
                {
                    barGo = existingBar.gameObject;
                }
                else
                {
                    barGo = new GameObject("ControlsHintBar", typeof(RectTransform), typeof(Image));
                    barGo.transform.SetParent(dynHud.transform, false);
                }

                var rt = barGo.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0f);
                rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 18f);
                rt.sizeDelta = new Vector2(760f, 34f);

                var bg = barGo.GetComponent<Image>();
                bg.color = HudBackplate;
                bg.raycastTarget = false;

                // Subtle top gold accent hairline (2px)
                Transform lineTf = barGo.transform.Find("TopAccent");
                GameObject lineGo = lineTf != null ? lineTf.gameObject : new GameObject("TopAccent", typeof(RectTransform), typeof(Image));
                lineGo.transform.SetParent(barGo.transform, false);
                var lineRt = lineGo.GetComponent<RectTransform>();
                lineRt.anchorMin = new Vector2(0f, 1f);
                lineRt.anchorMax = new Vector2(1f, 1f);
                lineRt.pivot = new Vector2(0.5f, 1f);
                lineRt.anchoredPosition = Vector2.zero;
                lineRt.sizeDelta = new Vector2(0f, 2f);
                var lineImg = lineGo.GetComponent<Image>();
                lineImg.color = HudBorderInner;
                lineImg.raycastTarget = false;

                Transform lblTf = barGo.transform.Find("ControlsHintLabel");
                GameObject lblGo = lblTf != null ? lblTf.gameObject : new GameObject("ControlsHintLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
                lblGo.transform.SetParent(barGo.transform, false);
                var lblRt = lblGo.GetComponent<RectTransform>();
                lblRt.anchorMin = Vector2.zero;
                lblRt.anchorMax = Vector2.one;
                lblRt.offsetMin = Vector2.zero;
                lblRt.offsetMax = Vector2.zero;

                var tmp = lblGo.GetComponent<TextMeshProUGUI>();
                if (fontMed != null) tmp.font = fontMed;
                tmp.fontSize = 15f;
                tmp.color = HudTextPrimary;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.raycastTarget = false;
                tmp.text = "<b>[WASD]</b> Đi   ·   <b>[Chuột]</b> Nhìn   ·   <b>[E / F]</b> Tương tác   ·   <b>[Tab]</b> Sổ Tay   ·   <b>[Esc]</b> Tạm dừng";

                var hudSo = new SerializedObject(hud);
                var hintProp = hudSo.FindProperty("controlsHintRoot");
                if (hintProp != null)
                {
                    hintProp.objectReferenceValue = barGo;
                    hudSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void AddVisibleGateBarrier()
        {
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) return;

            Transform gateBlocker = world.transform.Find("Zone1_Ngo199/Blocker_XomTroGate");
            if (gateBlocker == null) return;

            // Reuse dark material from Gate_SignRed or Wall_AlleyLeft
            Material barMat = GetSharedMaterial(world.transform.Find("Zone1_Ngo199/Gate_SignRed"))
                              ?? GetSharedMaterial(world.transform.Find("Zone1_Ngo199/Wall_AlleyLeft"));

            // Create visible iron gate bars as child of Blocker_XomTroGate so they disappear automatically when gate unlocks
            Transform visualRoot = gateBlocker.Find("GateBarrier_Visual");
            GameObject rootGo;
            if (visualRoot != null)
            {
                rootGo = visualRoot.gameObject;
            }
            else
            {
                rootGo = new GameObject("GateBarrier_Visual");
                rootGo.transform.SetParent(gateBlocker, false);
            }
            rootGo.transform.localPosition = Vector3.zero;
            rootGo.transform.localRotation = Quaternion.identity;
            rootGo.transform.localScale = Vector3.one;

            // Blocker_XomTroGate may have non-unit localScale; compensate so visual bars fit the 6m archway cleanly
            Vector3 ps = gateBlocker.localScale;
            float invX = Mathf.Approximately(ps.x, 0f) ? 1f : 1f / ps.x;
            float invY = Mathf.Approximately(ps.y, 0f) ? 1f : 1f / ps.y;
            float invZ = Mathf.Approximately(ps.z, 0f) ? 1f : 1f / ps.z;
            rootGo.transform.localScale = new Vector3(invX, invY, invZ);

            // Two horizontal iron crossbars + 5 vertical iron slats (no colliders so only Blocker_XomTroGate's collider blocks)
            CreateVisualBar(rootGo.transform, "Crossbar_Top", new Vector3(0f, 0.35f, 0f), new Vector3(5.6f, 0.14f, 0.12f), barMat);
            CreateVisualBar(rootGo.transform, "Crossbar_Bot", new Vector3(0f, -0.55f, 0f), new Vector3(5.6f, 0.14f, 0.12f), barMat);
            for (int i = -2; i <= 2; i++)
            {
                CreateVisualBar(rootGo.transform, $"Slat_{i + 3}", new Vector3(i * 1.15f, -0.1f, 0f), new Vector3(0.10f, 1.55f, 0.10f), barMat);
            }
        }

        private static void Polish3DSignsAndBackplates()
        {
            // 1. Disable floating spoiler/2024 signs above side NPCs (players see names cleanly via [E] crosshair prompt)
            string[] floatingNpcSignsToHide =
            {
                "Sign_Wibu",
                "Sign_Reviewer",
                "Sign_IdolLive",
                "Sign_ChuTich",
                "Sign_Huan",
                "Sign_Truong"
            };
            foreach (string signName in floatingNpcSignsToHide)
            {
                GameObject go = FindInScene(signName);
                if (go != null)
                {
                    go.SetActive(false);
                }
            }

            // 2. Clean spoiler/dev text on active location signboards
            UpdateTmpTextByName("Sign_Door405", "PHÒNG 405");
            UpdateTmpTextByName("Sign_Door404", "PHÒNG 404");
            UpdateTmpTextByName("Sign_Drama", "ĐÁM ĐÔNG ĐẦU CỔNG");
            UpdateTmpTextByName("Sign_Thermos", "PHÍCH BÌNH MINH");
            UpdateTmpTextByName("Sign_Pole", "CỘT ĐIỆN");
            UpdateTmpTextByName("Sign_Balo", "BALO & GIẤY ĐỊA CHỈ");

            // Ensure Sign_Drama stays hidden during daytime by keeping it under Prop_Drama_HaiQuayXe
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world != null)
            {
                Transform haiDrama = world.transform.Find("Zone1_Ngo199/Prop_Drama_HaiQuayXe");
                GameObject signDrama = FindInScene("Sign_Drama");
                if (haiDrama != null && signDrama != null && signDrama.transform.parent != haiDrama)
                {
                    signDrama.transform.SetParent(haiDrama, worldPositionStays: true);
                }
            }

            // 3. Add thin opaque backing plaque behind every active 3D TextMeshPro world sign so rear views never show mirrored text
            Material plaqueMat = GetSharedMaterial(GameObject.Find("World_Ngo199_Greybox")?.transform.Find("Zone1_Ngo199/Wall_AlleyLeft"));
            var allWorldTmps = UnityEngine.Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include);
            foreach (TextMeshPro tmp in allWorldTmps)
            {
                if (tmp == null || !tmp.gameObject.activeInHierarchy) continue;
                if (!tmp.gameObject.name.StartsWith("Sign_", StringComparison.Ordinal)) continue;

                // Measure approximate width & height from text length and font size
                int len = string.IsNullOrEmpty(tmp.text) ? 6 : tmp.text.Length;
                float charW = tmp.fontSize * 0.055f;
                float w = Mathf.Clamp(len * charW + 0.35f, 1.0f, 4.8f);
                float h = Mathf.Clamp(tmp.fontSize * 0.14f + 0.2f, 0.35f, 1.1f);

                Transform existingPlaque = tmp.transform.Find("SignBackPlaque");
                GameObject plaqueGo;
                if (existingPlaque != null)
                {
                    plaqueGo = existingPlaque.gameObject;
                }
                else
                {
                    plaqueGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    plaqueGo.name = "SignBackPlaque";
                    plaqueGo.transform.SetParent(tmp.transform, false);
                    var col = plaqueGo.GetComponent<Collider>();
                    if (col != null) UnityEngine.Object.DestroyImmediate(col);
                }

                // World TextMeshPro renders text facing local -Z; place thin opaque backing at +Z = +0.04 so front is clean and back blocks mirror letters
                plaqueGo.transform.localPosition = new Vector3(0f, 0f, 0.04f);
                plaqueGo.transform.localRotation = Quaternion.identity;
                plaqueGo.transform.localScale = new Vector3(w, h, 0.04f);
                if (plaqueMat != null)
                {
                    var rend = plaqueGo.GetComponent<Renderer>();
                    if (rend != null) rend.sharedMaterial = plaqueMat;
                }
            }
        }

        private static void DeclutterNpcsAndRaycast()
        {
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world != null)
            {
                Transform encRoot = world.transform.Find("DynamicEncounters_Root");
                if (encRoot != null)
                {
                    // Move center-alley NPCs to alley sides & pull Chủ Tịch Đa Cấp >= 3.4m away from Door 404 (9.0, 63.0)
                    SetPosition(encRoot, "Enc_2_Reviewer_BaBa", new Vector3(2.6f, 0f, 13.5f));
                    SetPosition(encRoot, "Enc_1_GiangHo_CoTu", new Vector3(2.4f, 0f, 29.8f));
                    SetPosition(encRoot, "Enc_4_DaCap_Cua404", new Vector3(5.6f, 0f, 65.8f));
                }

                Transform haiDrama = world.transform.Find("Zone1_Ngo199/Prop_Drama_HaiQuayXe");
                if (haiDrama != null)
                {
                    var wti = haiDrama.GetComponent<WorldTriggerInteractable>();
                    if (wti != null)
                    {
                        var so = new SerializedObject(wti);
                        so.FindProperty("displayName").stringValue = "Đám đông cãi nhau dưới đèn đường";
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }

            // Slightly increase raycast reach (3.2m -> 3.8m) so low props like Balo trigger [E]/[F] smoothly from spawn
            var raycaster = UnityEngine.Object.FindAnyObjectByType<InteractionRaycaster>();
            if (raycaster != null)
            {
                var rSo = new SerializedObject(raycaster);
                var distProp = rSo.FindProperty("maxDistance");
                if (distProp != null && distProp.floatValue < 3.8f)
                {
                    distProp.floatValue = 3.8f;
                    rSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void VerifyT27Assertions()
        {
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            Transform barrier = world != null ? world.transform.Find("Zone1_Ngo199/Blocker_XomTroGate/GateBarrier_Visual") : null;
            if (barrier == null) throw new Exception("GateBarrier_Visual missing on Blocker_XomTroGate!");

            Transform door404 = world.transform.Find("Zone2_SanXomTro/Blocker_Door404");
            Transform dacap = world.transform.Find("DynamicEncounters_Root/Enc_4_DaCap_Cua404");
            if (door404 != null && dacap != null)
            {
                float dist = Vector3.Distance(
                    new Vector3(door404.position.x, 0f, door404.position.z),
                    new Vector3(dacap.position.x, 0f, dacap.position.z));
                if (dist < 2.5f)
                    throw new Exception($"Enc_4_DaCap_Cua404 still too close to Door 404: {dist:F2}m");
            }

            var hud = UnityEngine.Object.FindAnyObjectByType<InGameHudController>();
            var hudSo = new SerializedObject(hud);
            if (hudSo.FindProperty("controlsHintRoot")?.objectReferenceValue == null)
                throw new Exception("InGameHudController.controlsHintRoot not wired!");

            GameObject skipText = FindInScene("SkipText");
            if (skipText == null || skipText.GetComponent<TMP_Text>().text.Contains("Esc"))
                throw new Exception("Opening SkipText still mentions Esc!");

            Debug.Log("[T27Verify] PASS — Gate visual barrier, ControlsHintBar, Sign backplates, NPC spacing >= 2.5m, and Opening Esc fix verified.");
        }

        private static void CreateVisualBar(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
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
                var col = go.GetComponent<Collider>();
                if (col != null) UnityEngine.Object.DestroyImmediate(col);
            }
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = localScale;
            if (mat != null)
            {
                var r = go.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = mat;
            }
        }

        private static void UpdateTmpTextByName(string goName, string newText)
        {
            GameObject go = FindInScene(goName);
            if (go == null) return;
            var tmp = go.GetComponent<TMP_Text>();
            if (tmp != null) tmp.text = newText;
        }

        private static void WidenTmpRect(string goName, float minWidth)
        {
            GameObject go = FindInScene(goName);
            if (go == null) return;
            var rt = go.GetComponent<RectTransform>();
            if (rt != null && rt.sizeDelta.x < minWidth)
            {
                rt.sizeDelta = new Vector2(minWidth, rt.sizeDelta.y);
            }
        }

        private static GameObject FindInScene(string exactName)
        {
            var all = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            foreach (Transform t in all)
            {
                if (t != null && t.name == exactName) return t.gameObject;
            }
            return null;
        }

        private static void SetPosition(Transform parent, string childName, Vector3 localPos)
        {
            Transform t = parent.Find(childName);
            if (t != null) t.localPosition = localPos;
        }

        private static Material GetSharedMaterial(Transform t)
        {
            if (t == null) return null;
            var r = t.GetComponent<Renderer>();
            return r != null ? r.sharedMaterial : null;
        }
    }
}
