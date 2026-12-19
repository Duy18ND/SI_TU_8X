using System;
using System.Collections.Generic;
using System.IO;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.LivingWorld;
using SiTu8X.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// Phase 1 Living Hanoi 2004 Neighborhood Overhaul Builder (Idempotent):
    /// Transforms Ngo199.unity into a 130m x 120m living 2004 Hanoi micro-district while preserving 100% of existing
    /// triggers, quests, T28/T29 textures, and T26/T27 verifiers:
    /// - Zone A (z = -12..16, x = -65..65): Phố Mỹ Đình 2-lane avenue, zebra crosswalk, bus-stop shelter, 2-4 story Hanoi
    ///   tube houses, trees, overhead cables, and continuous 2-way buses, taxis, trucks & Honda Dream motorbikes.
    /// - Zone B (z = 16..85.2): Widened 13.6m Ngõ 199 with raised sidewalks, Banyan Tree Tea Plaza (Bà Ba), Recessed Rice
    ///   Canteen with glass cabinet & dining tables (Cô Tư), Side-Alley Ngách 199/12, V-NÉT booth, Chú Tám pawnshop,
    ///   sidewalk obstacles (drain repair barrier, parked bicycles), slow yielding alley motorbikes, 3 interactive street
    ///   dogs, and the dynamic "Trộm chó!" motorbike commotion event.
    /// - Zone C (z = 86..112): Spacious 24m x 26m red-brick Xóm Trọ Bà Sáu courtyard with 2-story boarding wings, shared
    ///   water tank, clotheslines, starfruit tree, sweeping Bà Sáu, and millimeter-aligned Rooms 405 & 404.
    /// - Replaces bare rectangular NPC cubes with articulated multi-part 2004 characters driven by ArticulatedCharacterRig.
    /// </summary>
    public static class Ngo199LivingCityBuilder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string MatFolder = "Assets/Materials/LivingCity2004";

        private static readonly Dictionary<string, Material> MatCache = new Dictionary<string, Material>();

        [MenuItem("SiTu8X/Build Living Hanoi 2004 Neighborhood v2 (130m x 120m)")]
        public static void ApplyAll()
        {
            MatCache.Clear();
            EnsureMaterialFolder();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) throw new Exception("World_Ngo199_Greybox not found in Ngo199.unity!");

            var host = UnityEngine.Object.FindAnyObjectByType<GameStateHost>();
            var hud = UnityEngine.Object.FindAnyObjectByType<InGameHudController>();
            var encDirector = UnityEngine.Object.FindAnyObjectByType<DynamicEncounterDirector>();
            GameObject playerGo = GameObject.Find("Player");

            // 1. Reset Player cleanly to Bus-Stop Sidewalk Spawn (0, 0.05, 0) looking straight across Phố Mỹ Đình into Ngõ 199
            if (playerGo != null)
            {
                var cc = playerGo.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                playerGo.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, 0f), Quaternion.identity);
                if (cc != null) cc.enabled = true;
            }

            // Clear previous LivingCity_Root so rebuilds are 100% clean & idempotent
            Transform oldCity = world.transform.Find("LivingCity2004_Root");
            if (oldCity != null)
            {
                UnityEngine.Object.DestroyImmediate(oldCity.gameObject);
            }
            GameObject cityRoot = new GameObject("LivingCity2004_Root");
            cityRoot.transform.SetParent(world.transform, false);

            // 2. Relocate & upgrade core zones, landmarks, signs, and articulated Story NPCs
            LayoutCoreZonesAndStoryNpcs(world.transform, cityRoot.transform, host, playerGo != null ? playerGo.transform : null, encDirector);

            // 3. Build Phố Mỹ Đình Boulevard, Multi-Story Hanoi Tube Houses, Shops, Courtyard Architecture & Sidewalk Obstacles
            BuildHanoiArchitectureAndProps(cityRoot.transform);

            // 4. Spawn 10 Living Ambient Citizens walking sidewalks, visiting tea stall & canteen
            BuildAmbientCitizens(cityRoot.transform, host, playerGo != null ? playerGo.transform : null);

            // 5. Build Pooled 2-Way Boulevard Traffic (Buses, Taxis, Trucks, Motorbikes) + Yielding Ngõ 199 Motorbikes
            BuildStreetTraffic(cityRoot.transform, host, encDirector, playerGo != null ? playerGo.transform : null);

            // 6. Build 3 Interactive Roaming Street Dogs ("Chó cỏ") + Dynamic "Trộm Chó!" Motorbike Event
            BuildStreetDogsAndSnatcherEvent(cityRoot.transform, host, hud, playerGo != null ? playerGo.transform : null);

            // 7. Polish HUD "/100" stat text fit inside Top-Left HUD card & frame SceneView nicely
            FitHudStatValueLabels();

            var sv = SceneView.lastActiveSceneView;
            if (sv != null)
            {
                sv.LookAt(new Vector3(0f, 2.2f, 12f), Quaternion.Euler(16f, 0f, 0f), 22f);
                sv.Repaint();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[Ngo199LivingCityBuilder] Built 130m x 120m Living Hanoi 2004 District (Phố Mỹ Đình + Ngõ 199 + Sân Xóm Trọ), Articulated NPCs, 2-Way Traffic, Street Dogs & Dog-Snatcher Event.");
        }

        // ========================================================================================================
        // 1. CORE ZONES, STORY NPCS, SIGNS & ROOMS 404/405
        // ========================================================================================================

        private static void LayoutCoreZonesAndStoryNpcs(
            Transform world,
            Transform cityRoot,
            GameStateHost host,
            Transform playerTf,
            DynamicEncounterDirector encDirector)
        {
            Transform zone1 = world.Find("Zone1_Ngo199");
            Transform zone2 = world.Find("Zone2_SanXomTro");
            Transform zone3 = world.Find("Zone3_Room405_Inspect");
            Transform zone4 = world.Find("Zone4_Room404_CleanAndNight");
            Transform encRoot = world.Find("DynamicEncounters_Root");

            Material matAlleyRoad = GetMat("AlleyAsphalt", new Color32(0x58, 0x56, 0x52, 0xFF));
            Material matWallWarm = GetMat("HanoiWallOchre", new Color32(0xDF, 0xC4, 0x88, 0xFF));
            Material matCourtyardBrick = GetMat("CourtyardRedTile", new Color32(0xA6, 0x56, 0x3E, 0xFF));
            Material matArchRed = GetMat("GateRedPaint", new Color32(0xB8, 0x32, 0x28, 0xFF));

            // ---------------- ZONE 1: Bus-Stop Spawn -> Phố Mỹ Đình Crosswalk -> Wide 70m Ngõ 199 ----------------
            if (zone1 != null)
            {
                // Continuous walkable ground under Spawn + Boulevard + Ngõ 199 (z = -12..86, width 16m; boulevard extends wider in cityRoot)
                SetTransform(zone1, "Ground_Ngo199", new Vector3(0f, -0.25f, 38.0f), new Vector3(16.0f, 0.5f, 100.0f), matAlleyRoad);

                // Back boundary behind player bus-stop sidewalk (z = -8.5m) so player can walk around bus stop freely
                SetTransform(zone1, "Wall_AlleyEntrance", new Vector3(0f, 2.2f, -8.5f), new Vector3(130.0f, 4.4f, 0.6f), matWallWarm);

                // Widen Ngõ 199 outer boundary walls (x = +-6.8m = 13.6m wide!) starting AFTER Phố Mỹ Đình (z = 16.5..85.5),
                // leaving a gap at z = 53..60 for Ngách 199/12 side-alley vista (blocked gently at x = +-22m)
                SetTransform(zone1, "Wall_AlleyLeft", new Vector3(-6.8f, 2.5f, 34.5f), new Vector3(0.6f, 5.0f, 36.0f), matWallWarm);
                SetTransform(zone1, "Wall_AlleyRight", new Vector3(6.8f, 2.5f, 34.5f), new Vector3(0.6f, 5.0f, 36.0f), matWallWarm);

                // North segments of Ngõ 199 walls after side-alley (z = 60.5..85.5), with recessed cutout on right for Cô Tư is handled cleanly
                CreateSolidBox(cityRoot, "Wall_AlleyLeft_North", new Vector3(-6.8f, 2.5f, 73.0f), new Vector3(0.6f, 5.0f, 25.0f), matWallWarm);
                CreateSolidBox(cityRoot, "Wall_AlleyRight_North", new Vector3(6.8f, 2.5f, 73.0f), new Vector3(0.6f, 5.0f, 25.0f), matWallWarm);

                // Reposition stagger wings as subtle architectural porches along sidewalk edges (never blocking roadway!)
                SetTransform(zone1, "Alley_HouseWing_Left", new Vector3(-5.9f, 2.4f, 38.0f), new Vector3(1.6f, 4.8f, 4.5f), matWallWarm);
                SetTransform(zone1, "Alley_HouseWing_Right", new Vector3(5.9f, 2.4f, 67.5f), new Vector3(1.6f, 4.8f, 4.2f), matWallWarm);

                // Spawn Backpack & Intro Trigger (tucked neatly right of crosswalk so Main Menu vista is 100% unobstructed)
                SetPosition(zone1, "Prop_Balo_Tung", new Vector3(2.15f, 0.28f, 2.35f));
                PositionSign(zone1, "Prop_Balo_Tung/Sign_Balo", new Vector3(0f, 0.72f, 0f), local: true);
                Transform signBaloTf = zone1.Find("Prop_Balo_Tung/Sign_Balo");
                if (signBaloTf != null) signBaloTf.localScale = new Vector3(0.52f, 0.52f, 0.52f);
                SetPosition(zone1, "Zone_Intro_Ngo199", new Vector3(0f, 1.2f, 17.2f)); // Fires right as Tùng enters Ngõ 199!

                // 1) Bà Ba Trà Đá under giant Banyan Tree Plaza (z = 21.5m, left shaded corner)
                Transform baBa = zone1.Find("NPC_BaBa_TraDa");
                if (baBa != null)
                {
                    PrepareNpcInteractableRoot(baBa, new Vector3(-4.3f, 0f, 21.5f), new Vector3(1.3f, 1.9f, 1.3f));
                    // Reposition T28 ledger quad cleanly onto Bà Ba's wooden tea table nearby
                    Transform ledger = baBa.Find("Prop_SoNoBaBa");
                    if (ledger != null)
                    {
                        ledger.localPosition = new Vector3(0.95f, 0.56f, 0.25f);
                        ledger.localEulerAngles = new Vector3(82f, -20f, 0f);
                        ledger.localScale = new Vector3(0.42f, 0.52f, 1f);
                    }

                    ArticulatedCharacterRig rig = BuildArticulatedHuman(
                        baBa, "Visual_BaBa",
                        shirtColor: new Color32(0xDF, 0xD8, 0xC4, 0xFF),
                        pantsColor: new Color32(0x42, 0x32, 0x28, 0xFF),
                        hairColor: new Color32(0x9E, 0x9E, 0xA2, 0xFF),
                        hasApron: false, apronColor: default,
                        hasConicalHat: false, hasHairBun: true);

                    AttachRoutine(baBa.gameObject, host, playerTf, rig,
                        new[]
                        {
                            new Vector3(-4.3f, 0f, 21.5f),
                            new Vector3(-3.6f, 0f, 22.8f),
                            new Vector3(-4.3f, 0f, 21.5f)
                        },
                        new[]
                        {
                            DailyActivityPose.SittingTea,
                            DailyActivityPose.ServingCounter,
                            DailyActivityPose.SittingTea
                        },
                        new[] { 7.5f, 3.5f, 6.0f },
                        new[] { 75f, 110f, 75f },
                        speed: 0.95f);
                }
                PositionSign(world, "Zone1_Ngo199/Sign_BaBa", new Vector3(-3.6f, 2.75f, 21.5f), yaw: 55f);

                // 2) Electric Pole with 3 layered 2004 flyers (z = 31.0m)
                SetPosition(zone1, "Prop_CotDien_ToRoi", new Vector3(-4.5f, 1.5f, 31.0f));
                SetPosition(zone1, "Prop_ToRoi_Lo99", new Vector3(-4.15f, 1.4f, 31.0f));
                PositionSign(world, "Zone1_Ngo199/Sign_Pole", new Vector3(-4.3f, 3.35f, 31.0f), yaw: 35f);

                // 3) Quán Cơm Bình Dân Cô Tư (Recessed right-side canteen porch at z = 45.5m)
                Transform coTu = zone1.Find("NPC_CoTu_QuanCom");
                if (coTu != null)
                {
                    PrepareNpcInteractableRoot(coTu, new Vector3(5.2f, 0f, 45.5f), new Vector3(2.2f, 2.0f, 2.2f));
                    ArticulatedCharacterRig rig = BuildArticulatedHuman(
                        coTu, "Visual_CoTu",
                        shirtColor: new Color32(0xA8, 0xBE, 0xA2, 0xFF),
                        pantsColor: new Color32(0x25, 0x30, 0x42, 0xFF),
                        hairColor: new Color32(0x22, 0x20, 0x22, 0xFF),
                        hasApron: true, apronColor: new Color32(0xB8, 0x52, 0x42, 0xFF),
                        hasConicalHat: false, hasHairBun: true);

                    AttachRoutine(coTu.gameObject, host, playerTf, rig,
                        new[]
                        {
                            new Vector3(5.2f, 0f, 44.2f),
                            new Vector3(5.2f, 0f, 46.8f),
                            new Vector3(4.8f, 0f, 45.5f)
                        },
                        new[]
                        {
                            DailyActivityPose.ServingCounter,
                            DailyActivityPose.ServingCounter,
                            DailyActivityPose.IdleBreathing
                        },
                        new[] { 4.2f, 4.0f, 3.0f },
                        new[] { -90f, -90f, -100f },
                        speed: 1.15f);
                }
                PositionSign(world, "Zone1_Ngo199/Sign_CoTu", new Vector3(3.9f, 3.05f, 45.5f), yaw: -45f);

                // 4) Bốt Điện Thoại V-NÉT (z = 64.5m, right sidewalk)
                SetPosition(zone1, "Prop_Booth_VNET", new Vector3(4.8f, 1.25f, 64.5f));
                PositionSign(world, "Zone1_Ngo199/Sign_VNet", new Vector3(4.6f, 2.95f, 64.5f), yaw: -35f);

                // 5) Tiệm Cầm Đồ Chú Tám (z = 72.0m, left storefront)
                SetPosition(zone1, "Prop_Shop_ChuTam", new Vector3(-5.3f, 1.3f, 72.0f));
                PositionSign(world, "Zone1_Ngo199/Sign_ChuTam", new Vector3(-4.4f, 3.15f, 72.0f), yaw: 40f);

                // 6) Night Streetlamp & "Hải! Quay xe!" full 3D motorbike + characters staging (z = 79.5m)
                SetPosition(zone1, "Prop_StreetLampPole_Night", new Vector3(-5.2f, 2.2f, 79.5f));
                Transform lampLight = zone1.Find("NightStreetLamp_Light");
                if (lampLight != null) lampLight.localPosition = new Vector3(-3.9f, 4.2f, 79.5f);

                Transform haiDrama = zone1.Find("Prop_Drama_HaiQuayXe");
                if (haiDrama != null)
                {
                    PrepareNpcInteractableRoot(haiDrama, new Vector3(-2.3f, 0f, 79.5f), new Vector3(2.8f, 2.1f, 2.8f));
                    StageHaiQuayXeVignette(haiDrama, host, playerTf);
                }

                // 7) Cổng Xóm Trọ Bà Sáu (z = 85.2m — Zone_Gate_XomTro strictly in front of Blocker_XomTroGate z = 85.7m!)
                SetTransform(zone1, "Gate_PillarL", new Vector3(-3.2f, 1.9f, 85.2f), new Vector3(0.7f, 3.8f, 0.7f), matArchRed);
                SetTransform(zone1, "Gate_PillarR", new Vector3(3.2f, 1.9f, 85.2f), new Vector3(0.7f, 3.8f, 0.7f), matArchRed);
                SetTransform(zone1, "Gate_SignRed", new Vector3(0f, 3.55f, 85.2f), new Vector3(7.1f, 0.75f, 0.55f), matArchRed);
                PositionSign(world, "Zone1_Ngo199/Sign_XomTro", new Vector3(0f, 3.55f, 84.82f), yaw: 0f);
                SetPosition(zone1, "Prop_BangNoiQuy_Cong", new Vector3(-2.45f, 1.45f, 84.85f));
                SetPosition(zone1, "Zone_Gate_XomTro", new Vector3(0f, 1.4f, 85.2f));
                SetPosition(zone1, "Blocker_XomTroGate", new Vector3(0f, 1.5f, 85.7f));
            }

            // ---------------- ZONE 2: Spacious 24m x 26m Red-Brick Courtyard (z = 86..112) ----------------
            if (zone2 != null)
            {
                zone2.localPosition = Vector3.zero;
                SetTransform(zone2, "Ground_Courtyard", new Vector3(0f, -0.25f, 99.0f), new Vector3(24.4f, 0.5f, 26.5f), matCourtyardBrick);
                SetTransform(zone2, "Wall_CourtFrontL", new Vector3(-7.8f, 2.4f, 86.0f), new Vector3(8.8f, 4.8f, 0.5f), matWallWarm);
                SetTransform(zone2, "Wall_CourtFrontR", new Vector3(7.8f, 2.4f, 86.0f), new Vector3(8.8f, 4.8f, 0.5f), matWallWarm);

                // West wall at x = -12.0 with doorway centered at z = 99.0 (gap z = 97.8..100.2 = 2.4m wide!)
                SetTransform(zone2, "Wall_CourtLeft_A", new Vector3(-12.0f, 2.4f, 91.9f), new Vector3(0.5f, 4.8f, 11.8f), matWallWarm);
                SetTransform(zone2, "Wall_CourtLeft_B", new Vector3(-12.0f, 2.4f, 106.1f), new Vector3(0.5f, 4.8f, 11.8f), matWallWarm);
                SetTransform(zone2, "Wall_CourtLeft_Lintel", new Vector3(-12.0f, 3.8f, 99.0f), new Vector3(0.5f, 2.0f, 2.4f), matWallWarm);

                // East wall at x = +12.0 with doorway centered at z = 99.0
                SetTransform(zone2, "Wall_CourtRight_A", new Vector3(12.0f, 2.4f, 91.9f), new Vector3(0.5f, 4.8f, 11.8f), matWallWarm);
                SetTransform(zone2, "Wall_CourtRight_B", new Vector3(12.0f, 2.4f, 106.1f), new Vector3(0.5f, 4.8f, 11.8f), matWallWarm);
                SetTransform(zone2, "Wall_CourtRight_Lintel", new Vector3(12.0f, 3.8f, 99.0f), new Vector3(0.5f, 2.0f, 2.4f), matWallWarm);

                SetTransform(zone2, "Wall_CourtBack", new Vector3(0f, 2.4f, 112.0f), new Vector3(24.6f, 4.8f, 0.5f), matWallWarm);

                SetPosition(zone2, "Blocker_Door404", new Vector3(12.0f, 1.4f, 99.0f));
                PositionSign(world, "Zone2_SanXomTro/Sign_Door405", new Vector3(-11.65f, 3.25f, 99.0f), yaw: -90f);
                PositionSign(world, "Zone2_SanXomTro/Sign_Door404", new Vector3(11.65f, 3.25f, 99.0f), yaw: 90f);

                // Bà Sáu sweeping & patrolling courtyard + Sign_BaSau parented cleanly above her so it never floats orphaned
                Transform baSau = zone2.Find("NPC_BaSau");
                if (baSau != null)
                {
                    PrepareNpcInteractableRoot(baSau, new Vector3(-4.6f, 0f, 92.5f), new Vector3(1.2f, 1.9f, 1.2f));
                    ArticulatedCharacterRig rig = BuildArticulatedHuman(
                        baSau, "Visual_BaSau",
                        shirtColor: new Color32(0x8D, 0x46, 0x54, 0xFF),
                        pantsColor: new Color32(0x7A, 0x3B, 0x48, 0xFF),
                        hairColor: new Color32(0x3A, 0x38, 0x3C, 0xFF),
                        hasApron: false, apronColor: default,
                        hasConicalHat: false, hasHairBun: false, attachBroom: true);

                    AttachRoutine(baSau.gameObject, host, playerTf, rig,
                        new[]
                        {
                            new Vector3(-4.6f, 0f, 92.5f),
                            new Vector3(-2.4f, 0f, 97.5f),
                            new Vector3(-6.2f, 0f, 102.0f)
                        },
                        new[]
                        {
                            DailyActivityPose.SweepingYard,
                            DailyActivityPose.IdleBreathing,
                            DailyActivityPose.SweepingYard
                        },
                        new[] { 5.5f, 3.5f, 5.0f },
                        new[] { 150f, 180f, 120f },
                        speed: 1.15f);

                    Transform signBaSau = zone2.Find("Sign_BaSau") ?? baSau.Find("Sign_BaSau");
                    if (signBaSau != null)
                    {
                        signBaSau.SetParent(baSau, false);
                        signBaSau.localPosition = new Vector3(0f, 2.15f, 0f);
                        signBaSau.localRotation = Quaternion.identity;
                    }
                }

                // Phích Bình Minh on shared tea stand beside courtyard water tank
                SetPosition(zone2, "Prop_Thermos_BinhMinh", new Vector3(5.8f, 0.7f, 106.8f));
                PositionSign(world, "Zone2_SanXomTro/Sign_Thermos", new Vector3(5.8f, 1.95f, 106.8f), yaw: 20f);
            }

            // ---------------- ZONE 3 & ZONE 4: Millimeter-aligned Room 405 (West) & Room 404 (East) ----------------
            if (zone3 != null)
            {
                zone3.localPosition = new Vector3(-4.8f, 0f, 62.0f); // Centers Floor_405 at (-16.1, -0.3, 99.0), doorway at x=-12.0, z=99.0!
            }
            if (zone4 != null)
            {
                zone4.localPosition = new Vector3(4.8f, 0f, 62.0f);  // Centers Floor_404 at (+16.1, -0.3, 99.0), doorway at x=+12.0, z=99.0!
            }

            // ---------------- DYNAMIC MEME ENCOUNTERS: Articulated models & natural locations ----------------
            if (encRoot != null)
            {
                SetPosition(encRoot, "Enc_2_Reviewer_BaBa", new Vector3(-2.5f, 0f, 24.8f));
                SetPosition(encRoot, "Enc_1_GiangHo_CoTu", new Vector3(3.1f, 0f, 48.2f));
                SetPosition(encRoot, "Enc_3_Livestream_SanXomTro", new Vector3(4.4f, 0f, 95.5f));
                SetPosition(encRoot, "Enc_4_DaCap_Cua404", new Vector3(7.6f, 0f, 103.5f)); // > 6m from Door 404!
                SetPosition(encRoot, "Enc_5_Wibu_SanDem", new Vector3(-5.2f, 0f, 106.0f));

                UpgradeEncounterNpcVisual(encRoot.Find("Enc_2_Reviewer_BaBa/NPC_IdolTopTop"),
                    new Color32(0xD8, 0x98, 0x3C, 0xFF), new Color32(0x2D, 0x38, 0x4A, 0xFF), DailyActivityPose.TalkingGesture, host, playerTf);
                UpgradeEncounterNpcVisual(encRoot.Find("Enc_1_GiangHo_CoTu/NPC_ThayHuan"),
                    new Color32(0x22, 0x22, 0x26, 0xFF), new Color32(0x2C, 0x2C, 0x32, 0xFF), DailyActivityPose.TalkingGesture, host, playerTf);
                UpgradeEncounterNpcVisual(encRoot.Find("Enc_1_GiangHo_CoTu/NPC_TruongCon"),
                    new Color32(0x9E, 0x36, 0x2E, 0xFF), new Color32(0x30, 0x38, 0x46, 0xFF), DailyActivityPose.IdleBreathing, host, playerTf);
                UpgradeEncounterNpcVisual(encRoot.Find("Enc_3_Livestream_SanXomTro/NPC_IdolMuaQuat"),
                    new Color32(0x3B, 0x7A, 0x9E, 0xFF), new Color32(0x28, 0x2C, 0x34, 0xFF), DailyActivityPose.TalkingGesture, host, playerTf);
                UpgradeEncounterNpcVisual(encRoot.Find("Enc_4_DaCap_Cua404/NPC_ChuTichAo"),
                    new Color32(0x28, 0x2E, 0x3E, 0xFF), new Color32(0x24, 0x28, 0x36, 0xFF), DailyActivityPose.TalkingGesture, host, playerTf);
                UpgradeEncounterNpcVisual(encRoot.Find("Enc_5_Wibu_SanDem/NPC_PhapSuWibu"),
                    new Color32(0xC8, 0x42, 0x38, 0xFF), new Color32(0x2A, 0x30, 0x40, 0xFF), DailyActivityPose.TalkingGesture, host, playerTf);
            }
        }

        // ========================================================================================================
        // 2. HANOI 2004 ARCHITECTURE: PHỐ MỸ ĐÌNH, TUBE HOUSES, SHOPS, SIDE-ALLEY & COURTYARD PROPS
        // ========================================================================================================

        private static void BuildHanoiArchitectureAndProps(Transform cityRoot)
        {
            Transform archRoot = new GameObject("Architecture_Hanoi2004").transform;
            archRoot.SetParent(cityRoot, false);

            Material matRoad = GetMat("BoulevardAsphalt", new Color32(0x2E, 0x31, 0x36, 0xFF));
            Material matSidewalk = GetMat("HanoiSidewalkTile", new Color32(0x9C, 0x93, 0x86, 0xFF));
            Material matWhiteStripe = GetMat("RoadStripeWhite", new Color32(0xEC, 0xE8, 0xDE, 0xFF));
            Material matTinRed = GetMat("CorrugatedTinRed", new Color32(0x9E, 0x3B, 0x30, 0xFF));
            Material matTinBlue = GetMat("CorrugatedTinBlue", new Color32(0x2C, 0x5B, 0x84, 0xFF));
            Material matTinGreen = GetMat("CorrugatedTinGreen", new Color32(0x36, 0x68, 0x48, 0xFF));
            Material matWoodDark = GetMat("HanoiWoodDark", new Color32(0x4E, 0x36, 0x24, 0xFF));
            Material matShutterGreen = GetMat("ColonialShutterGreen", new Color32(0x2E, 0x5E, 0x42, 0xFF));
            Material matPlasticRed = GetMat("PlasticStoolRed", new Color32(0xC8, 0x32, 0x2B, 0xFF));
            Material matPlasticBlue = GetMat("PlasticStoolBlue", new Color32(0x28, 0x62, 0xA4, 0xFF));
            Material matSteel = GetMat("StainlessSteel", new Color32(0xB8, 0xBE, 0xC4, 0xFF));
            Material matGlass = GetMat("CabinetGlass", new Color32(0xA4, 0xC8, 0xD4, 0xFF));
            Material matTreeTrunk = GetMat("BanyanTrunk", new Color32(0x58, 0x44, 0x32, 0xFF));
            Material matFoliage = GetMat("SummerFoliage", new Color32(0x3B, 0x6E, 0x36, 0xFF));
            Material matCable = GetMat("PowerCableBlack", new Color32(0x1A, 0x1A, 0x1E, 0xFF));
            Material matConcrete = GetMat("OldConcrete", new Color32(0x7E, 0x7B, 0x74, 0xFF));

            Color32[] facadeColors =
            {
                new Color32(0xE5, 0xC9, 0x86, 0xFF), // Classic Hanoi mustard ochre
                new Color32(0xEC, 0xE2, 0xCC, 0xFF), // Faded lime cream
                new Color32(0xC9, 0xD8, 0xC5, 0xFF), // 1990s mint green wash
                new Color32(0xDF, 0xB6, 0x9C, 0xFF), // Dusty peach plaster
                new Color32(0xD4, 0xC8, 0xB4, 0xFF)  // Weathered sand grey
            };

            // -------- A. PHỐ NGHĨA TÂN BOULEVARD (z = -8..16, x = -65..65) --------
            CreateSolidBox(archRoot, "PhoNghiaTan_Asphalt", new Vector3(0f, -0.22f, 9.0f), new Vector3(132f, 0.48f, 11.6f), matRoad);
            CreateVisualBox(archRoot, "PhoNghiaTan_SouthSidewalk", new Vector3(0f, -0.20f, -2.5f), new Vector3(132f, 0.46f, 11.4f), matSidewalk);
            CreateVisualBox(archRoot, "PhoNghiaTan_NorthSidewalk_W", new Vector3(-36.5f, -0.20f, 15.8f), new Vector3(59f, 0.46f, 2.2f), matSidewalk);
            CreateVisualBox(archRoot, "PhoNghiaTan_NorthSidewalk_E", new Vector3(36.5f, -0.20f, 15.8f), new Vector3(59f, 0.46f, 2.2f), matSidewalk);

            // Dashed center lane markings + Zebra Crosswalk into Ngõ 199
            for (float x = -58f; x <= 58f; x += 6.5f)
            {
                if (Mathf.Abs(x) < 5f) continue;
                CreateVisualBox(archRoot, $"LaneDash_{x:F0}", new Vector3(x, 0.025f, 9.0f), new Vector3(3.2f, 0.01f, 0.18f), matWhiteStripe);
            }
            for (float z = 4.2f; z <= 13.8f; z += 1.2f)
            {
                CreateVisualBox(archRoot, $"Zebra_{z:F1}", new Vector3(0f, 0.026f, z), new Vector3(4.6f, 0.01f, 0.55f), matWhiteStripe);
            }

            // Bus-Stop Shelter beside Player Spawn (-3.2, 0, 1.2)
            BuildBusStopShelter(archRoot, new Vector3(-3.4f, 0f, 1.5f), matTinBlue, matSteel, matWoodDark);

            // Street Signpost at Ngõ 199 Entrance (x = -5.6, z = 16.0)
            CreateSolidBox(archRoot, "Ngo199_EntrancePost", new Vector3(-5.6f, 1.5f, 16.0f), new Vector3(0.14f, 3.0f, 0.14f), matSteel);
            CreateVisualBox(archRoot, "Ngo199_BlueStreetPlaque", new Vector3(-4.9f, 2.7f, 16.0f), new Vector3(1.4f, 0.48f, 0.08f), matTinBlue);

            // Multi-story Hanoi Tube Houses lining Phố Mỹ Đình (North side left/right of Ngõ 199 + South side behind spawn)
            int seed = 0;
            for (float x = -54f; x <= -12f; x += 7.2f)
            {
                BuildTubeHouse(archRoot, $"PhoHouse_NW_{seed}", new Vector3(x, 0f, 20.5f), 6.8f, 7.5f, 2 + (seed % 3), 180f,
                    GetMat($"Facade_{seed % 5}", facadeColors[seed % 5]), matShutterGreen, seed % 2 == 0 ? matTinRed : matTinBlue, matSteel);
                seed++;
            }
            for (float x = 12f; x <= 54f; x += 7.2f)
            {
                BuildTubeHouse(archRoot, $"PhoHouse_NE_{seed}", new Vector3(x, 0f, 20.5f), 6.8f, 7.5f, 2 + (seed % 3), 180f,
                    GetMat($"Facade_{seed % 5}", facadeColors[seed % 5]), matShutterGreen, seed % 2 == 0 ? matTinGreen : matTinRed, matSteel);
                seed++;
            }
            for (float x = -48f; x <= 48f; x += 8.5f)
            {
                BuildTubeHouse(archRoot, $"PhoHouse_S_{seed}", new Vector3(x, 0f, -12.5f), 8.0f, 7.5f, 2 + ((seed + 1) % 3), 0f,
                    GetMat($"Facade_{seed % 5}", facadeColors[seed % 5]), matShutterGreen, matTinRed, matSteel);
                seed++;
            }

            // Boulevard Street Trees
            float[] boulevardTreesX = { -42f, -28f, -15f, 15f, 28f, 42f };
            foreach (float tx in boulevardTreesX)
            {
                BuildStreetTree(archRoot, $"PhoTree_{tx:F0}", new Vector3(tx, 0f, 2.4f), 1.0f, matTreeTrunk, matFoliage);
                BuildStreetTree(archRoot, $"PhoTreeN_{tx:F0}", new Vector3(tx, 0f, 15.6f), 0.95f, matTreeTrunk, matFoliage);
            }

            // -------- B. NGÕ 199 SIDEWALKS, TUBE HOUSES, SIDE-ALLEY, SHOPS & OBSTACLES (z = 16.5..85) --------
            // Raised visual sidewalk strips on left & right of Ngõ 199 (flush 4cm visual curb so walking is effortless)
            CreateVisualBox(archRoot, "Ngo_Sidewalk_L1", new Vector3(-5.5f, 0.02f, 34.5f), new Vector3(2.4f, 0.04f, 35.5f), matSidewalk);
            CreateVisualBox(archRoot, "Ngo_Sidewalk_R1", new Vector3(5.5f, 0.02f, 34.5f), new Vector3(2.4f, 0.04f, 35.5f), matSidewalk);
            CreateVisualBox(archRoot, "Ngo_Sidewalk_L2", new Vector3(-5.5f, 0.02f, 72.5f), new Vector3(2.4f, 0.04f, 24.5f), matSidewalk);
            CreateVisualBox(archRoot, "Ngo_Sidewalk_R2", new Vector3(5.5f, 0.02f, 72.5f), new Vector3(2.4f, 0.04f, 24.5f), matSidewalk);

            // Side-Alley Ngách 199/12 at z = 53..60 branching West & East (x = -26..+26)
            CreateSolidBox(archRoot, "SideAlley_Ground", new Vector3(0f, -0.24f, 56.5f), new Vector3(52f, 0.48f, 7.2f), matRoad);
            CreateSolidBox(archRoot, "SideAlley_BlockWest", new Vector3(-18.5f, 2.0f, 56.5f), new Vector3(0.6f, 4.0f, 7.6f), matConcrete);
            CreateSolidBox(archRoot, "SideAlley_BlockEast", new Vector3(18.5f, 2.0f, 56.5f), new Vector3(0.6f, 4.0f, 7.6f), matConcrete);

            // Multi-story Hanoi Tube Houses flanking Ngõ 199 (outside x = +-6.8m walls so alley feels deep & authentic!)
            float[] alleyHouseZ = { 24f, 32f, 40f, 48f, 64f, 72f, 80f };
            foreach (float hz in alleyHouseZ)
            {
                BuildTubeHouse(archRoot, $"AlleyHouse_L_{hz:F0}", new Vector3(-10.6f, 0f, hz), 7.2f, 6.8f, 2 + (seed % 2), 90f,
                    GetMat($"Facade_{seed % 5}", facadeColors[seed % 5]), matShutterGreen, seed % 2 == 0 ? matTinRed : matTinGreen, matSteel);
                seed++;

                BuildTubeHouse(archRoot, $"AlleyHouse_R_{hz:F0}", new Vector3(10.6f, 0f, hz), 7.2f, 6.8f, 2 + (seed % 3), -90f,
                    GetMat($"Facade_{seed % 5}", facadeColors[seed % 5]), matShutterGreen, seed % 2 == 0 ? matTinBlue : matTinRed, matSteel);
                seed++;
            }

            // Overhead Hanoi tangled electric poles & power lines along Ngõ 199
            float[] poleZ = { 17f, 31f, 49f, 66f, 82f };
            for (int i = 0; i < poleZ.Length; i++)
            {
                if (Mathf.Abs(poleZ[i] - 31f) > 1f) // z=31 already has Prop_CotDien_ToRoi
                {
                    CreateSolidBox(archRoot, $"AlleyUtilityPole_{i}", new Vector3(-4.5f, 2.3f, poleZ[i]), new Vector3(0.24f, 4.6f, 0.24f), matConcrete);
                }
                if (i > 0)
                {
                    float midZ = (poleZ[i - 1] + poleZ[i]) * 0.5f;
                    float len = poleZ[i] - poleZ[i - 1];
                    CreateVisualBox(archRoot, $"OverheadCable_A_{i}", new Vector3(-4.45f, 4.25f, midZ), new Vector3(0.03f, 0.03f, len), matCable);
                    CreateVisualBox(archRoot, $"OverheadCable_B_{i}", new Vector3(-4.35f, 4.08f, midZ), new Vector3(0.03f, 0.03f, len), matCable);
                }
            }

            // 1) Bà Ba's Banyan Tree & Tea Stall Set (z = 21.5m)
            BuildStreetTree(archRoot, "BaBa_GiantBanyanTree", new Vector3(-5.3f, 0f, 20.0f), 1.45f, matTreeTrunk, matFoliage);
            CreateVisualBox(archRoot, "BaBa_TarpAwning", new Vector3(-4.2f, 2.45f, 21.8f), new Vector3(3.4f, 0.08f, 3.8f), matTinBlue);
            CreateSolidBox(archRoot, "BaBa_TeaTable", new Vector3(-3.35f, 0.28f, 21.7f), new Vector3(0.85f, 0.56f, 1.15f), matWoodDark);
            Vector3[] stoolPositions =
            {
                new Vector3(-2.6f, 0.16f, 21.2f),
                new Vector3(-2.55f, 0.16f, 22.2f),
                new Vector3(-3.35f, 0.16f, 22.85f),
                new Vector3(-4.3f, 0.16f, 21.5f)
            };
            for (int s = 0; s < stoolPositions.Length; s++)
            {
                CreateVisualBox(archRoot, $"BaBa_Stool_{s}", stoolPositions[s], new Vector3(0.32f, 0.32f, 0.32f), s % 2 == 0 ? matPlasticRed : matPlasticBlue);
            }

            // 2) Cô Tư's Canteen Awning, Glass Food Counter & Student Dining Tables (z = 45.5m)
            CreateVisualBox(archRoot, "CoTu_TinAwning", new Vector3(4.8f, 2.85f, 45.5f), new Vector3(3.6f, 0.10f, 7.6f), matTinRed);
            CreateSolidBox(archRoot, "CoTu_CounterBase", new Vector3(4.4f, 0.45f, 45.5f), new Vector3(0.85f, 0.90f, 3.4f), matSteel);
            CreateVisualBox(archRoot, "CoTu_GlassCabinet", new Vector3(4.4f, 1.20f, 45.5f), new Vector3(0.75f, 0.65f, 3.2f), matGlass);
            for (int tbl = 0; tbl < 2; tbl++)
            {
                float tz = 43.2f + tbl * 4.6f;
                CreateSolidBox(archRoot, $"CoTu_DiningTable_{tbl}", new Vector3(3.5f, 0.36f, tz), new Vector3(0.9f, 0.72f, 1.25f), matSteel);
                CreateVisualBox(archRoot, $"CoTu_StoolA_{tbl}", new Vector3(3.5f, 0.20f, tz - 0.85f), new Vector3(0.32f, 0.40f, 0.32f), matPlasticBlue);
                CreateVisualBox(archRoot, $"CoTu_StoolB_{tbl}", new Vector3(3.5f, 0.20f, tz + 0.85f), new Vector3(0.32f, 0.40f, 0.32f), matPlasticRed);
            }

            // 3) Sidewalk Obstacles & Authentic 2004 Parked Bicycles (Ngõ 199 + Sạp Truyện + Nét Cỏ + Nhà Để Xe Khu Tập Thể)
            BuildDrainConstructionObstacle(archRoot, new Vector3(3.9f, 0f, 34.5f), matPlasticRed, matWhiteStripe, matConcrete);
            Material matBikeCream = GetMat("MiniNhatCream", new Color32(0xE8, 0xE2, 0xCE, 0xFF));
            Material matBikeMaroon = GetMat("PhuongHoangMaroon", new Color32(0x74, 0x2A, 0x2A, 0xFF));
            BuildParkedBicycle(archRoot, "ParkedBike_SapTruyen", new Vector3(4.65f, 0f, 27.6f), -162f, matBikeCream, matSteel, hasBasket: true);
            BuildParkedBicycle(archRoot, "ParkedBike_Pole", new Vector3(-4.7f, 0f, 33.2f), 15f, matTinGreen, matSteel, hasBasket: true);
            BuildParkedBicycle(archRoot, "ParkedBike_NetCo_1", new Vector3(-4.25f, 0f, 40.6f), 22f, matTinBlue, matSteel, hasBasket: true);
            BuildParkedBicycle(archRoot, "ParkedBike_NetCo_2", new Vector3(-4.25f, 0f, 45.8f), -18f, matTinGreen, matSteel, hasBasket: false);
            BuildParkedBicycle(archRoot, "ParkedBike_TiHoaBinh", new Vector3(-4.8f, 0f, 70.1f), -20f, matTinGreen, matSteel, hasBasket: false);

            // Row of 4 student & resident bicycles parked side-by-side facing the wall inside Khu Tập Thể Bicycle Shed (x = -8.2..-5.4, z = 87.35)
            BuildParkedBicycle(archRoot, "ParkedBike_KTT_1", new Vector3(-8.15f, 0f, 87.35f), -168f, matTinGreen, matSteel, hasBasket: true);
            BuildParkedBicycle(archRoot, "ParkedBike_KTT_2", new Vector3(-7.25f, 0f, 87.35f), -175f, matBikeCream, matSteel, hasBasket: true);
            BuildParkedBicycle(archRoot, "ParkedBike_KTT_3", new Vector3(-6.35f, 0f, 87.35f), 172f, matTinBlue, matSteel, hasBasket: false);
            BuildParkedBicycle(archRoot, "ParkedBike_KTT_4", new Vector3(-5.45f, 0f, 87.35f), -170f, matBikeMaroon, matSteel, hasBasket: true);

            // -------- C. SÂN XÓM TRỌ BÀ SÁU COURTYARD ARCHITECTURE (z = 86..112) --------
            // Shared concrete water tank ("Bể nước xóm trọ"), tea stand under Phích Bình Minh, clotheslines, starfruit tree
            CreateSolidBox(archRoot, "XomTro_WaterTank", new Vector3(7.4f, 0.65f, 107.2f), new Vector3(2.2f, 1.3f, 1.8f), matConcrete);
            CreateSolidBox(archRoot, "XomTro_ThermosStand", new Vector3(5.8f, 0.32f, 106.8f), new Vector3(0.85f, 0.64f, 0.85f), matWoodDark);
            BuildStreetTree(archRoot, "XomTro_StarfruitTree", new Vector3(8.5f, 0f, 90.5f), 1.15f, matTreeTrunk, matFoliage);
            BuildClotheslineRack(archRoot, new Vector3(-6.2f, 0f, 106.5f), matSteel, matWhiteStripe, matTinBlue, matPlasticRed);

            // Upper 2nd-story veranda balconies overlooking the courtyard (Rooms 401-405 feel like a real 2-story boarding house!)
            CreateVisualBox(archRoot, "XomTro_WestUpperWing", new Vector3(-13.8f, 5.4f, 99.0f), new Vector3(3.8f, 3.2f, 25.0f),
                GetMat("Facade_0", facadeColors[0]));
            CreateVisualBox(archRoot, "XomTro_WestRoofTin", new Vector3(-13.6f, 7.1f, 99.0f), new Vector3(4.6f, 0.16f, 25.6f), matTinRed);
            CreateVisualBox(archRoot, "XomTro_EastUpperWing", new Vector3(13.8f, 5.4f, 99.0f), new Vector3(3.8f, 3.2f, 25.0f),
                GetMat("Facade_1", facadeColors[1]));
            CreateVisualBox(archRoot, "XomTro_EastRoofTin", new Vector3(13.6f, 7.1f, 99.0f), new Vector3(4.6f, 0.16f, 25.6f), matTinRed);
        }

        // ========================================================================================================
        // 3. 10 LIVING AMBIENT CITIZENS (WALKING, CHATTING, DRINKING TEA, EATING RICE)
        // ========================================================================================================

        private static void BuildAmbientCitizens(Transform cityRoot, GameStateHost host, Transform playerTf)
        {
            Transform npcRoot = new GameObject("AmbientCitizens_2004").transform;
            npcRoot.SetParent(cityRoot, false);

            // 1. Market Auntie in Nón Lá strolling Phố Mỹ Đình south sidewalk -> turning into Ngõ 199 -> Bà Ba tea stall
            SpawnAmbientPerson(npcRoot, "Citizen_CoDiCho_1",
                new Color32(0xC8, 0x6E, 0x52, 0xFF), new Color32(0x28, 0x28, 0x2E, 0xFF), conicalHat: true,
                new[]
                {
                    new Vector3(-22f, 0f, 1.5f),
                    new Vector3(-4.2f, 0f, 1.8f),
                    new Vector3(-4.8f, 0f, 18.0f),
                    new Vector3(-3.4f, 0f, 23.5f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing, DailyActivityPose.Walking, DailyActivityPose.TalkingGesture },
                new[] { 1.5f, 1.0f, 0.5f, 6.0f }, 1.25f, host, playerTf);

            // 2. Exam Student walking from Ngõ 199 -> Cô Tư Canteen -> Xóm Trọ Gate
            SpawnAmbientPerson(npcRoot, "Citizen_SiTuOnThi_2",
                new Color32(0xE8, 0xE6, 0xDC, 0xFF), new Color32(0x2D, 0x3E, 0x56, 0xFF), conicalHat: false,
                new[]
                {
                    new Vector3(4.8f, 0f, 18.5f),
                    new Vector3(4.6f, 0f, 43.0f),
                    new Vector3(4.8f, 0f, 63.8f),
                    new Vector3(3.8f, 0f, 81.0f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.TalkingGesture, DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing },
                new[] { 2.0f, 5.5f, 3.0f, 2.5f }, 1.40f, host, playerTf);

            // 3. Tea-Stall Uncle sitting & sipping tea at Bà Ba's table
            SpawnAmbientPerson(npcRoot, "Citizen_KhachTraDa_3",
                new Color32(0x5E, 0x72, 0x64, 0xFF), new Color32(0x36, 0x32, 0x2E, 0xFF), conicalHat: false,
                new[] { new Vector3(-2.6f, 0f, 21.2f) },
                new[] { DailyActivityPose.SittingTea },
                new[] { 10f }, 0f, host, playerTf, fixedYaw: -75f);

            // 4. Student Diner eating rice at Cô Tư's table
            SpawnAmbientPerson(npcRoot, "Citizen_SinhVienAnCom_4",
                new Color32(0x4C, 0x6E, 0x94, 0xFF), new Color32(0x2A, 0x2E, 0x38, 0xFF), conicalHat: false,
                new[] { new Vector3(3.5f, 0f, 42.35f) },
                new[] { DailyActivityPose.SittingTea },
                new[] { 10f }, 0f, host, playerTf, fixedYaw: 0f);

            // 5. Boulevard Pedestrian walking East-West along North sidewalk of Phố Mỹ Đình
            SpawnAmbientPerson(npcRoot, "Citizen_NguoiDiPho_5",
                new Color32(0xD8, 0xB8, 0x62, 0xFF), new Color32(0x32, 0x36, 0x40, 0xFF), conicalHat: true,
                new[]
                {
                    new Vector3(-38f, 0f, 15.6f),
                    new Vector3(-8f, 0f, 15.6f),
                    new Vector3(12f, 0f, 15.6f),
                    new Vector3(40f, 0f, 15.6f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing },
                new[] { 1.5f, 2.0f, 1.5f, 2.0f }, 1.35f, host, playerTf);

            // 6. Boulevard Pedestrian walking West-East on South sidewalk past Bus Stop
            SpawnAmbientPerson(npcRoot, "Citizen_KhachBenXe_6",
                new Color32(0x88, 0x4A, 0x44, 0xFF), new Color32(0x2A, 0x2C, 0x34, 0xFF), conicalHat: false,
                new[]
                {
                    new Vector3(34f, 0f, -1.8f),
                    new Vector3(6f, 0f, -1.8f),
                    new Vector3(-12f, 0f, -1.8f),
                    new Vector3(-34f, 0f, -1.8f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.TalkingGesture, DailyActivityPose.IdleBreathing, DailyActivityPose.IdleBreathing },
                new[] { 2.0f, 3.0f, 1.5f, 2.0f }, 1.30f, host, playerTf);

            // 7. Side-Alley Resident walking from Ngách 199/12 into Ngõ 199 -> Pawnshop -> Back
            SpawnAmbientPerson(npcRoot, "Citizen_DanNgach12_7",
                new Color32(0x74, 0x8A, 0x76, 0xFF), new Color32(0x3A, 0x36, 0x30, 0xFF), conicalHat: true,
                new[]
                {
                    new Vector3(-14.5f, 0f, 56.2f),
                    new Vector3(-4.8f, 0f, 56.2f),
                    new Vector3(-4.8f, 0f, 74.0f),
                    new Vector3(4.6f, 0f, 57.0f),
                    new Vector3(14.5f, 0f, 57.0f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.Walking, DailyActivityPose.TalkingGesture, DailyActivityPose.Walking, DailyActivityPose.IdleBreathing },
                new[] { 2.5f, 0.5f, 4.5f, 0.5f, 2.5f }, 1.25f, host, playerTf);

            // 8. Xóm Trọ Student Room 401 walking to courtyard water tank & drying clothes
            SpawnAmbientPerson(npcRoot, "Citizen_SinhVienXomTro_8",
                new Color32(0xDC, 0xC6, 0x8C, 0xFF), new Color32(0x28, 0x36, 0x4C, 0xFF), conicalHat: false,
                new[]
                {
                    new Vector3(-8.5f, 0f, 90.0f),
                    new Vector3(-5.8f, 0f, 105.0f),
                    new Vector3(5.6f, 0f, 105.5f)
                },
                new[] { DailyActivityPose.IdleBreathing, DailyActivityPose.ServingCounter, DailyActivityPose.TalkingGesture },
                new[] { 3.5f, 5.0f, 4.0f }, 1.20f, host, playerTf);
        }

        // ========================================================================================================
        // 4. POOLED 2004 HANOI TRAFFIC: BICYCLES (XE ĐẠP), CYCLOS (XÍCH LÔ), MỸ ĐÌNH BUS & 1 RARE RICH-KID SCOOTER
        // ========================================================================================================

        private static void BuildStreetTraffic(
            Transform cityRoot,
            GameStateHost host,
            DynamicEncounterDirector encDirector,
            Transform playerTf)
        {
            GameObject trafficGo = new GameObject("Traffic2004_Director");
            trafficGo.transform.SetParent(cityRoot, false);
            var director = trafficGo.AddComponent<StreetTrafficDirector>();

            var slots = new List<PooledVehicleSlot>();

            // 1. 2004 Hanoi Intercity Mỹ Đình Blue-White Bus (Eastbound outer loop so buses pass occasionally)
            slots.Add(CreateBusVehicle(trafficGo.transform, "Vehicle_Bus2004_East", new Vector3(-44f, 0f, 6.4f),
                new[] { new Vector3(-82f, 0f, 6.4f), new Vector3(82f, 0f, 6.4f) }, 7.0f));

            // 2. Phố Mỹ Đình Eastbound: Hanoi Cyclo ("Xích lô chở khách") + 2 Pedaling Bicycles ("Xe đạp Thống Nhất / Mini Nhật")
            slots.Add(CreateCycloVehicle(trafficGo.transform, "Vehicle_Pho_XichLo_East", new Vector3(-8f, 0f, 4.8f),
                new Color32(0x8E, 0x2C, 0x2A, 0xFF), new Color32(0x64, 0x6E, 0x58, 0xFF),
                new[] { new Vector3(-58f, 0f, 4.8f), new Vector3(58f, 0f, 4.8f) }, 2.25f, loopWrap: true,
                bellVi: "\"Kính coong!\" — Bác xích lô ngoài phố rà phanh nhường khách sang đường.",
                hasPassenger: true));

            slots.Add(CreateBicycleVehicle(trafficGo.transform, "Vehicle_Pho_XeDap_East1", new Vector3(-24f, 0f, 4.3f),
                new Color32(0x2E, 0x64, 0x46, 0xFF), new Color32(0xD8, 0xC8, 0x98, 0xFF),
                new[] { new Vector3(-58f, 0f, 4.3f), new Vector3(58f, 0f, 4.3f) }, 2.85f, loopWrap: true,
                bellVi: "\"Kính coong!\" — Cô đạp xe Thống Nhất ngoài phố bóp chuông nhường đường.",
                conicalHat: true, hasBasket: true, hasPillionFriend: false));

            slots.Add(CreateBicycleVehicle(trafficGo.transform, "Vehicle_Pho_XeDap_East2", new Vector3(18f, 0f, 4.5f),
                new Color32(0xE6, 0xE0, 0xCC, 0xFF), new Color32(0xEC, 0xEA, 0xE2, 0xFF),
                new[] { new Vector3(-58f, 0f, 4.5f), new Vector3(58f, 0f, 4.5f) }, 3.05f, loopWrap: true,
                bellVi: null, conicalHat: false, hasBasket: true, hasPillionFriend: false));

            // 3. Phố Mỹ Đình Westbound: Hanoi Cyclo + Pedaling Student Bicycle
            slots.Add(CreateCycloVehicle(trafficGo.transform, "Vehicle_Pho_XichLo_West", new Vector3(16f, 0f, 13.1f),
                new Color32(0x2B, 0x56, 0x7E, 0xFF), new Color32(0x6E, 0x66, 0x54, 0xFF),
                new[] { new Vector3(58f, 0f, 13.1f), new Vector3(-58f, 0f, 13.1f) }, 2.15f, loopWrap: true,
                bellVi: "\"Kính coong! Xích lô xin đường nhé!\"",
                hasPassenger: true));

            slots.Add(CreateBicycleVehicle(trafficGo.transform, "Vehicle_Pho_XeDap_West1", new Vector3(-16f, 0f, 13.5f),
                new Color32(0x2C, 0x56, 0x82, 0xFF), new Color32(0x48, 0x6A, 0x8C, 0xFF),
                new[] { new Vector3(58f, 0f, 13.5f), new Vector3(-58f, 0f, 13.5f) }, 2.95f, loopWrap: true,
                bellVi: null, conicalHat: false, hasBasket: false, hasPillionFriend: true));

            // 4. ONLY ONE RARE "RICH KID / ĐẠI GIA" SCOOTER (Pearl-White Honda @ / Spacy on extra-wide 230m loop!)
            slots.Add(CreateRichKidScooterVehicle(trafficGo.transform, "Vehicle_RichKid_TayGa_RareWest", new Vector3(52f, 0f, 11.4f),
                new[] { new Vector3(115f, 0f, 11.4f), new Vector3(-115f, 0f, 11.4f) }, 9.4f,
                hornVi: "\"BÍP BÍP!\" — Công tử đại gia cưỡi xe tay ga @ trắng bóng hiếm hoi phóng vút qua phố toàn xe đạp với xích lô!"));

            // 5. Ngõ 199 Everyday Traffic #1: Two Students Sharing a Mini Nhật Bicycle ("Đèo bạn trên gác-ba-ga") into Ngõ 199 -> Ngách 199/12!
            Vector3[] alleyBikeInRoute =
            {
                new Vector3(-24f, 0f, 4.6f),
                new Vector3(1.25f, 0f, 6.5f),
                new Vector3(1.25f, 0f, 20.0f),
                new Vector3(0.95f, 0f, 38.0f),
                new Vector3(1.25f, 0f, 55.8f),
                new Vector3(16.5f, 0f, 55.8f)
            };
            slots.Add(CreateBicycleVehicle(trafficGo.transform, "Vehicle_Alley_XeDapSinhVien_In", new Vector3(1.25f, 0f, 23.0f),
                new Color32(0xE8, 0xE2, 0xCE, 0xFF), new Color32(0xF0, 0xEE, 0xE6, 0xFF),
                alleyBikeInRoute, 2.35f, loopWrap: true,
                bellVi: "\"Kính coong! Kính coong!\" — Hai bạn sinh viên đèo nhau bằng xe đạp Mini Nhật lách chậm nhường Tùng.",
                conicalHat: false, hasBasket: true, hasPillionFriend: true));

            // 6. Ngõ 199 Everyday Traffic #2: Hanoi Cyclo ("Xích lô Hà Nội") rolling calmly out of Ngách 199/12 -> Ngõ 199 -> Phố Mỹ Đình!
            Vector3[] alleyCycloOutRoute =
            {
                new Vector3(-16.5f, 0f, 57.2f),
                new Vector3(-1.35f, 0f, 57.2f),
                new Vector3(-1.35f, 0f, 36.0f),
                new Vector3(-1.35f, 0f, 17.5f),
                new Vector3(-1.65f, 0f, 12.8f),
                new Vector3(-34f, 0f, 12.8f)
            };
            slots.Add(CreateCycloVehicle(trafficGo.transform, "Vehicle_Alley_XichLo_Out", new Vector3(-1.35f, 0f, 49.0f),
                new Color32(0x8A, 0x2A, 0x28, 0xFF), new Color32(0x5E, 0x68, 0x52, 0xFF),
                alleyCycloOutRoute, 1.95f, loopWrap: true,
                bellVi: "\"Kính coong! Cho bác xích lô qua tí cháu ơi!\" — Bác đạp xích lô rà phanh nhường đường.",
                hasPassenger: true));

            // 7. Ngõ 199 Everyday Traffic #3: Market Auntie in Nón Lá pedaling her Hòa Bình bicycle along upper Ngõ 199 circuit
            Vector3[] upperAlleyBikeCircuit =
            {
                new Vector3(1.35f, 0f, 58.5f),
                new Vector3(1.35f, 0f, 80.5f),
                new Vector3(-1.35f, 0f, 80.5f),
                new Vector3(-1.35f, 0f, 58.5f)
            };
            slots.Add(CreateBicycleVehicle(trafficGo.transform, "Vehicle_Alley_XeDapCoDiCho", new Vector3(1.35f, 0f, 66.0f),
                new Color32(0x2E, 0x62, 0x44, 0xFF), new Color32(0xC6, 0x76, 0x58, 0xFF),
                upperAlleyBikeCircuit, 2.15f, loopWrap: false,
                bellVi: "\"Kính coong!\" — Cô đi chợ đạp xe Hòa Bình bóp chuông leng keng xin đường.",
                conicalHat: true, hasBasket: true, hasPillionFriend: false));

            director.ConfigureVehicles(playerTf, encDirector, host, slots.ToArray());
        }

        // ========================================================================================================
        // 5. 3 INTERACTIVE ROAMING STREET DOGS ("CHÓ CỎ") + "TRỘM CHÓ!" SNATCHER MOTORBIKE EVENT
        // ========================================================================================================

        private static void BuildStreetDogsAndSnatcherEvent(
            Transform cityRoot,
            GameStateHost host,
            InGameHudController hud,
            Transform playerTf)
        {
            GameObject dogRootGo = new GameObject("StreetDogsAndSnatcher_Director");
            dogRootGo.transform.SetParent(cityRoot, false);
            var director = dogRootGo.AddComponent<StreetDogAndSnatcherDirector>();

            // 3 Roaming Dogs
            StreetDogAgent dog1 = BuildArticulatedDog(
                dogRootGo.transform, "Dog_VangBaBa", "Chó Vàng quán Bà Ba",
                new Color32(0xC8, 0x92, 0x46, 0xFF),
                new[]
                {
                    new Vector3(-2.2f, 0f, 19.2f),
                    new Vector3(-1.8f, 0f, 26.5f),
                    new Vector3(-3.8f, 0f, 24.0f)
                },
                safeSpot: new Vector3(-5.2f, 0f, 22.0f),
                playerTf);

            StreetDogAgent dog2 = BuildArticulatedDog(
                dogRootGo.transform, "Dog_MucCoTu", "Chó Đốm quán Cô Tư",
                new Color32(0x8E, 0x6A, 0x44, 0xFF),
                new[]
                {
                    new Vector3(2.8f, 0f, 41.5f),
                    new Vector3(1.8f, 0f, 51.0f),
                    new Vector3(3.8f, 0f, 49.5f)
                },
                safeSpot: new Vector3(5.6f, 0f, 47.0f),
                playerTf);

            StreetDogAgent dog3 = BuildArticulatedDog(
                dogRootGo.transform, "Dog_CunXomTro", "Cún con sân Xóm Trọ",
                new Color32(0xD8, 0xA8, 0x5E, 0xFF),
                new[]
                {
                    new Vector3(2.5f, 0f, 91.0f),
                    new Vector3(4.5f, 0f, 101.0f),
                    new Vector3(-2.0f, 0f, 99.5f)
                },
                safeSpot: new Vector3(6.5f, 0f, 105.0f),
                playerTf);

            // 2-Rider Dog-Snatcher Motorbike (starts hidden, speeds from Ngõ 199 entrance -> turns down Ngách 199/12 East)
            Vector3[] snatcherRoute =
            {
                new Vector3(0.2f, 0f, 16.5f),
                new Vector3(0.1f, 0f, 34.0f),
                new Vector3(0.3f, 0f, 56.2f),
                new Vector3(17.5f, 0f, 56.2f)
            };
            PooledVehicleSlot snatcherSlot = CreateMotorbikeVehicle(
                dogRootGo.transform, "SnatcherBike_TwoRiders", snatcherRoute[0],
                new Color32(0x1E, 0x1E, 0x22, 0xFF), new Color32(0x28, 0x28, 0x2E, 0xFF),
                snatcherRoute, 9.2f, loopWrap: false, hornVi: null, addPillionSnatcher: true);
            snatcherSlot.root.gameObject.SetActive(false);

            director.Configure(
                host,
                playerTf,
                hud,
                snatcherSlot.root.gameObject,
                snatcherSlot.wheels,
                snatcherRoute,
                new[] { dog1, dog2, dog3 });
        }

        // ========================================================================================================
        // PROCEDURAL ARTICULATED HUMANS, VEHICLES, DOGS & BUILDING HELPERS
        // ========================================================================================================

        private static void PrepareNpcInteractableRoot(Transform npcRoot, Vector3 worldFootPos, Vector3 colliderSize)
        {
            npcRoot.localScale = Vector3.one;
            npcRoot.localPosition = worldFootPos;

            // Hide bare legacy rectangular cube renderer on root while keeping BoxCollider + WorldTriggerInteractable intact!
            var mr = npcRoot.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;

            var bc = npcRoot.GetComponent<BoxCollider>();
            if (bc != null)
            {
                bc.center = new Vector3(0f, colliderSize.y * 0.5f, 0f);
                bc.size = colliderSize;
            }
        }

        private static void UpgradeEncounterNpcVisual(
            Transform npcTf,
            Color32 shirt,
            Color32 pants,
            DailyActivityPose pose,
            GameStateHost host,
            Transform playerTf)
        {
            if (npcTf == null) return;
            Vector3 localPos = npcTf.localPosition;
            localPos.y = 0f;
            PrepareNpcInteractableRoot(npcTf, localPos, new Vector3(1.0f, 1.85f, 1.0f));

            ArticulatedCharacterRig rig = BuildArticulatedHuman(
                npcTf, "Visual_Human",
                shirt, pants, new Color32(0x20, 0x1E, 0x20, 0xFF),
                hasApron: false, apronColor: default, hasConicalHat: false, hasHairBun: false);

            AttachRoutine(npcTf.gameObject, host, playerTf, rig,
                new[] { npcTf.position },
                new[] { pose },
                new[] { 8f },
                new[] { float.NaN },
                speed: 0f);
        }

        private static void StageHaiQuayXeVignette(Transform haiDramaRoot, GameStateHost host, Transform playerTf)
        {
            // Keep existing Sign_Drama & clean old placeholder cubes before staging full motorbike + 4 people
            Transform oldStage = haiDramaRoot.Find("Vignette_HaiQuayXe_3D");
            if (oldStage != null) UnityEngine.Object.DestroyImmediate(oldStage.gameObject);

            Transform oldCam = haiDramaRoot.Find("Bystander_Cameraman2004");
            if (oldCam != null) oldCam.gameObject.SetActive(false);
            Transform oldCdr = haiDramaRoot.Find("Camcorder_2004");
            if (oldCdr != null) oldCdr.gameObject.SetActive(false);

            Transform signDrama = haiDramaRoot.Find("Sign_Drama");
            if (signDrama != null)
            {
                signDrama.localPosition = new Vector3(0f, 2.45f, 0f);
                signDrama.localRotation = Quaternion.identity;
            }

            Transform stage = new GameObject("Vignette_HaiQuayXe_3D").transform;
            stage.SetParent(haiDramaRoot, false);

            // Hải sitting on idling Honda Dream motorbike
            CreateMotorbikeVehicle(stage, "Hai_HondaDream", new Vector3(-0.9f, 0f, 0.2f),
                new Color32(0x78, 0x22, 0x24, 0xFF), new Color32(0x6E, 0x72, 0x58, 0xFF),
                null, 0f, false, null);

            // Tuấn & Linh arguing face-to-face under the warm streetlamp
            GameObject tuanGo = new GameObject("Actor_Tuan");
            tuanGo.transform.SetParent(stage, false);
            tuanGo.transform.localPosition = new Vector3(0.45f, 0f, -0.35f);
            tuanGo.transform.localEulerAngles = new Vector3(0f, 25f, 0f);
            var tuanRig = BuildArticulatedHuman(tuanGo.transform, "Vis",
                new Color32(0x2F, 0x48, 0x6D, 0xFF), new Color32(0x3A, 0x52, 0x72, 0xFF), new Color32(0x1E, 0x1C, 0x1E, 0xFF),
                false, default, false, false);
            tuanRig.CurrentPose = DailyActivityPose.TalkingGesture;

            GameObject linhGo = new GameObject("Actor_Linh");
            linhGo.transform.SetParent(stage, false);
            linhGo.transform.localPosition = new Vector3(0.85f, 0f, 0.65f);
            linhGo.transform.localEulerAngles = new Vector3(0f, -155f, 0f);
            var linhRig = BuildArticulatedHuman(linhGo.transform, "Vis",
                new Color32(0xE8, 0xD8, 0x8E, 0xFF), new Color32(0x28, 0x3C, 0x5A, 0xFF), new Color32(0x1E, 0x1C, 0x1E, 0xFF),
                false, default, false, true);
            linhRig.CurrentPose = DailyActivityPose.TalkingGesture;

            // Student bystander holding 2004 MiniDV camcorder
            GameObject camGuy = new GameObject("Actor_Cameraman2004");
            camGuy.transform.SetParent(stage, false);
            camGuy.transform.localPosition = new Vector3(1.9f, 0f, -0.8f);
            camGuy.transform.localEulerAngles = new Vector3(0f, -45f, 0f);
            var camRig = BuildArticulatedHuman(camGuy.transform, "Vis",
                new Color32(0x6E, 0x7E, 0x6A, 0xFF), new Color32(0x2E, 0x2E, 0x34, 0xFF), new Color32(0x22, 0x20, 0x22, 0xFF),
                false, default, false, false);
            camRig.CurrentPose = DailyActivityPose.ServingCounter;
        }

        private static ArticulatedCharacterRig BuildArticulatedHuman(
            Transform parent,
            string rootName,
            Color32 shirtColor,
            Color32 pantsColor,
            Color32 hairColor,
            bool hasApron,
            Color32 apronColor,
            bool hasConicalHat,
            bool hasHairBun,
            bool attachBroom = false)
        {
            Transform existing = parent.Find(rootName);
            if (existing != null) UnityEngine.Object.DestroyImmediate(existing.gameObject);

            GameObject rootGo = new GameObject(rootName);
            rootGo.transform.SetParent(parent, false);

            Material skinMat = GetMat("HumanSkin2004", new Color32(0xE0, 0xB1, 0x8A, 0xFF));
            Material shirtMat = GetMat($"Shirt_{shirtColor.r}_{shirtColor.g}_{shirtColor.b}", shirtColor);
            Material pantsMat = GetMat($"Pants_{pantsColor.r}_{pantsColor.g}_{pantsColor.b}", pantsColor);
            Material hairMat = GetMat($"Hair_{hairColor.r}_{hairColor.g}_{hairColor.b}", hairColor);
            Material shoeMat = GetMat("SandalDark", new Color32(0x30, 0x2A, 0x26, 0xFF));

            Transform pelvis = new GameObject("Pelvis").transform;
            pelvis.SetParent(rootGo.transform, false);
            pelvis.localPosition = new Vector3(0f, 0.88f, 0f);

            // Torso
            Transform torso = new GameObject("TorsoPivot").transform;
            torso.SetParent(pelvis, false);
            CreateVisualBox(torso, "TorsoMesh", new Vector3(0f, 0.28f, 0f), new Vector3(0.42f, 0.54f, 0.24f), shirtMat);

            if (hasApron)
            {
                Material apronMat = GetMat($"Apron_{apronColor.r}_{apronColor.g}", apronColor);
                CreateVisualBox(torso, "ApronMesh", new Vector3(0f, 0.04f, 0.13f), new Vector3(0.38f, 0.48f, 0.03f), apronMat);
            }

            // Head + Hair + Optional Nón Lá
            Transform head = new GameObject("HeadPivot").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, 0.58f, 0f);
            CreateVisualSphere(head, "HeadMesh", new Vector3(0f, 0.14f, 0f), new Vector3(0.24f, 0.27f, 0.24f), skinMat);
            CreateVisualSphere(head, "HairCap", new Vector3(0f, 0.20f, -0.02f), new Vector3(0.255f, 0.20f, 0.255f), hairMat);

            if (hasHairBun)
            {
                CreateVisualSphere(head, "HairBun", new Vector3(0f, 0.16f, -0.14f), new Vector3(0.11f, 0.11f, 0.11f), hairMat);
            }
            if (hasConicalHat)
            {
                Material hatMat = GetMat("NonLaPalm", new Color32(0xDF, 0xCA, 0x96, 0xFF));
                CreateVisualCylinder(head, "NonLaBrim", new Vector3(0f, 0.28f, 0f), new Vector3(0.52f, 0.04f, 0.52f), hatMat);
                CreateVisualSphere(head, "NonLaTop", new Vector3(0f, 0.33f, 0f), new Vector3(0.28f, 0.12f, 0.28f), hatMat);
            }

            // Arms
            Transform armL = new GameObject("LeftArmPivot").transform;
            armL.SetParent(torso, false);
            armL.localPosition = new Vector3(-0.27f, 0.48f, 0f);
            CreateVisualBox(armL, "UpperSleeveL", new Vector3(0f, -0.11f, 0f), new Vector3(0.12f, 0.22f, 0.12f), shirtMat);
            CreateVisualBox(armL, "ForearmL", new Vector3(0f, -0.32f, 0f), new Vector3(0.095f, 0.26f, 0.095f), skinMat);

            Transform armR = new GameObject("RightArmPivot").transform;
            armR.SetParent(torso, false);
            armR.localPosition = new Vector3(0.27f, 0.48f, 0f);
            CreateVisualBox(armR, "UpperSleeveR", new Vector3(0f, -0.11f, 0f), new Vector3(0.12f, 0.22f, 0.12f), shirtMat);
            CreateVisualBox(armR, "ForearmR", new Vector3(0f, -0.32f, 0f), new Vector3(0.095f, 0.26f, 0.095f), skinMat);

            if (attachBroom)
            {
                Material broomMat = GetMat("BambooBroom", new Color32(0xC6, 0xA6, 0x64, 0xFF));
                GameObject broom = CreateVisualBox(armR, "ChổiĐót", new Vector3(-0.08f, -0.58f, 0.22f), new Vector3(0.04f, 0.95f, 0.04f), broomMat);
                broom.transform.localEulerAngles = new Vector3(28f, 0f, 12f);
                CreateVisualBox(broom.transform, "BroomFan", new Vector3(0f, -0.48f, 0f), new Vector3(0.32f, 0.26f, 0.06f), broomMat);
            }

            // Legs
            Transform legL = new GameObject("LeftLegPivot").transform;
            legL.SetParent(pelvis, false);
            legL.localPosition = new Vector3(-0.11f, 0f, 0f);
            CreateVisualBox(legL, "PantL", new Vector3(0f, -0.40f, 0f), new Vector3(0.15f, 0.78f, 0.16f), pantsMat);
            CreateVisualBox(legL, "ShoeL", new Vector3(0f, -0.83f, 0.04f), new Vector3(0.14f, 0.08f, 0.24f), shoeMat);

            Transform legR = new GameObject("RightLegPivot").transform;
            legR.SetParent(pelvis, false);
            legR.localPosition = new Vector3(0.11f, 0f, 0f);
            CreateVisualBox(legR, "PantR", new Vector3(0f, -0.40f, 0f), new Vector3(0.15f, 0.78f, 0.16f), pantsMat);
            CreateVisualBox(legR, "ShoeR", new Vector3(0f, -0.83f, 0.04f), new Vector3(0.14f, 0.08f, 0.24f), shoeMat);

            var rig = rootGo.AddComponent<ArticulatedCharacterRig>();
            rig.BindPivots(pelvis, torso, head, armL, armR, legL, legR, (Mathf.Abs(parent.name.GetHashCode()) % 53) * 0.17f);
            return rig;
        }

        private static void SpawnAmbientPerson(
            Transform parent,
            string name,
            Color32 shirt,
            Color32 pants,
            bool conicalHat,
            Vector3[] waypoints,
            DailyActivityPose[] poses,
            float[] dwells,
            float speed,
            GameStateHost host,
            Transform playerTf,
            float fixedYaw = float.NaN)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = waypoints[0];
            if (!float.IsNaN(fixedYaw)) go.transform.eulerAngles = new Vector3(0f, fixedYaw, 0f);

            var rig = BuildArticulatedHuman(go.transform, "Vis", shirt, pants, new Color32(0x22, 0x20, 0x22, 0xFF),
                false, default, conicalHat, false);

            float[] yaws = new float[waypoints.Length];
            for (int i = 0; i < yaws.Length; i++) yaws[i] = fixedYaw;

            AttachRoutine(go, host, playerTf, rig, waypoints, poses, dwells, yaws, speed);
        }

        private static void AttachRoutine(
            GameObject target,
            GameStateHost host,
            Transform playerTf,
            ArticulatedCharacterRig rig,
            Vector3[] points,
            DailyActivityPose[] poses,
            float[] dwells,
            float[] yaws,
            float speed)
        {
            var routine = target.GetComponent<AmbientNpcRoutine>();
            if (routine == null) routine = target.AddComponent<AmbientNpcRoutine>();
            routine.ConfigureRoutine(host, playerTf, rig, points, poses, dwells, yaws, speed, pingPong: true, facePlayer: true);
        }

        private static PooledVehicleSlot CreateBusVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Vector3[] route,
            float speed)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Material bodyCream = GetMat("BusCream2004", new Color32(0xEC, 0xE6, 0xD4, 0xFF));
            Material stripeBlue = GetMat("BusStripeBlue", new Color32(0x28, 0x5C, 0x96, 0xFF));
            Material glassDark = GetMat("VehicleGlass", new Color32(0x36, 0x4A, 0x58, 0xFF));
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material lampWarm = GetMat("HeadlampYellow", new Color32(0xFF, 0xE4, 0x84, 0xFF));

            CreateSolidBox(root.transform, "BusChassis", new Vector3(0f, 1.35f, 0f), new Vector3(2.35f, 2.05f, 7.2f), bodyCream);
            CreateVisualBox(root.transform, "BusBlueStripe", new Vector3(0f, 1.05f, 0f), new Vector3(2.39f, 0.48f, 7.24f), stripeBlue);
            CreateVisualBox(root.transform, "BusWindows", new Vector3(0f, 1.72f, 0.1f), new Vector3(2.38f, 0.72f, 6.4f), glassDark);
            CreateVisualBox(root.transform, "HeadlampL", new Vector3(-0.82f, 0.75f, 3.62f), new Vector3(0.32f, 0.22f, 0.06f), lampWarm);
            CreateVisualBox(root.transform, "HeadlampR", new Vector3(0.82f, 0.75f, 3.62f), new Vector3(0.32f, 0.22f, 0.06f), lampWarm);

            Transform[] wheels =
            {
                CreateWheel(root.transform, "WL_F", new Vector3(-1.12f, 0.44f, 2.2f), 0.88f, 0.24f, tireBlack),
                CreateWheel(root.transform, "WR_F", new Vector3(1.12f, 0.44f, 2.2f), 0.88f, 0.24f, tireBlack),
                CreateWheel(root.transform, "WL_B", new Vector3(-1.12f, 0.44f, -2.2f), 0.88f, 0.24f, tireBlack),
                CreateWheel(root.transform, "WR_B", new Vector3(1.12f, 0.44f, -2.2f), 0.88f, 0.24f, tireBlack)
            };

            GameObject hl = CreateVehicleHeadlight(root.transform, new Vector3(0f, 0.9f, 3.7f));
            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = wheels,
                headlightRoot = hl,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 5.2f,
                loopWrapJump = true,
                hornWarningVi = "\"BÍP BÍP!\" — Xe khách Mỹ Đình phanh nhường đường ở vạch sang đường!"
            };
        }

        private static PooledVehicleSlot CreateCarVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Color32 bodyColor,
            Vector3[] route,
            float speed,
            bool isTruck = false)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Material bodyMat = GetMat($"Car_{bodyColor.r}_{bodyColor.g}", bodyColor);
            Material glassDark = GetMat("VehicleGlass", new Color32(0x36, 0x4A, 0x58, 0xFF));
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material tarpMat = GetMat("TruckCanvas", new Color32(0x64, 0x6E, 0x5E, 0xFF));

            if (isTruck)
            {
                CreateSolidBox(root.transform, "TruckCab", new Vector3(0f, 1.05f, 1.45f), new Vector3(1.85f, 1.55f, 1.55f), bodyMat);
                CreateVisualBox(root.transform, "CabWindshield", new Vector3(0f, 1.32f, 2.24f), new Vector3(1.65f, 0.62f, 0.06f), glassDark);
                CreateSolidBox(root.transform, "TruckCargo", new Vector3(0f, 1.25f, -0.75f), new Vector3(1.92f, 1.85f, 2.85f), tarpMat);
            }
            else
            {
                CreateSolidBox(root.transform, "SedanLower", new Vector3(0f, 0.62f, 0f), new Vector3(1.72f, 0.62f, 4.1f), bodyMat);
                CreateVisualBox(root.transform, "SedanCabin", new Vector3(0f, 1.15f, -0.15f), new Vector3(1.52f, 0.54f, 2.1f), bodyMat);
                CreateVisualBox(root.transform, "SedanGlass", new Vector3(0f, 1.16f, -0.15f), new Vector3(1.55f, 0.44f, 1.85f), glassDark);
            }

            Transform[] wheels =
            {
                CreateWheel(root.transform, "WL_F", new Vector3(-0.86f, 0.34f, 1.3f), 0.68f, 0.20f, tireBlack),
                CreateWheel(root.transform, "WR_F", new Vector3(0.86f, 0.34f, 1.3f), 0.68f, 0.20f, tireBlack),
                CreateWheel(root.transform, "WL_B", new Vector3(-0.86f, 0.34f, -1.3f), 0.68f, 0.20f, tireBlack),
                CreateWheel(root.transform, "WR_B", new Vector3(0.86f, 0.34f, -1.3f), 0.68f, 0.20f, tireBlack)
            };

            GameObject hl = CreateVehicleHeadlight(root.transform, new Vector3(0f, 0.7f, 2.15f));
            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = wheels,
                headlightRoot = hl,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 4.0f,
                loopWrapJump = true,
                hornWarningVi = "\"Bíp!\" — Ô tô ngoài mặt phố giảm tốc nhường người đi bộ."
            };
        }

        private static PooledVehicleSlot CreateMotorbikeVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Color32 bikeColor,
            Color32 riderShirt,
            Vector3[] route,
            float speed,
            bool loopWrap,
            string hornVi,
            bool addPillionSnatcher = false)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Material bodyMat = GetMat($"Dream_{bikeColor.r}_{bikeColor.g}", bikeColor);
            Material fairingWhite = GetMat("DreamLegShieldWhite", new Color32(0xEF, 0xEC, 0xE2, 0xFF));
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material chromeMat = GetMat("StainlessSteel", new Color32(0xB8, 0xBE, 0xC4, 0xFF));

            // Classic 2004 Honda Dream II silhouette (maroon/green body + white leg-shield "yếm trắng" + black seat + chrome exhaust)
            CreateVisualBox(root.transform, "DreamFrame", new Vector3(0f, 0.52f, -0.05f), new Vector3(0.22f, 0.30f, 1.35f), bodyMat);
            CreateVisualBox(root.transform, "DreamYemTrang", new Vector3(0f, 0.62f, 0.42f), new Vector3(0.52f, 0.54f, 0.14f), fairingWhite);
            CreateVisualBox(root.transform, "DreamSeat", new Vector3(0f, 0.72f, -0.22f), new Vector3(0.26f, 0.12f, 0.76f), tireBlack);
            CreateVisualBox(root.transform, "Handlebar", new Vector3(0f, 0.96f, 0.46f), new Vector3(0.66f, 0.06f, 0.06f), chromeMat);
            CreateVisualBox(root.transform, "Headlamp", new Vector3(0f, 0.96f, 0.52f), new Vector3(0.18f, 0.12f, 0.08f), fairingWhite);

            Transform wF = CreateWheel(root.transform, "WheelFront", new Vector3(0f, 0.28f, 0.64f), 0.56f, 0.10f, tireBlack);
            Transform wB = CreateWheel(root.transform, "WheelBack", new Vector3(0f, 0.28f, -0.58f), 0.56f, 0.10f, tireBlack);

            // Rider seated on motorbike
            GameObject rider = new GameObject("Rider");
            rider.transform.SetParent(root.transform, false);
            rider.transform.localPosition = new Vector3(0f, 0.22f, -0.06f);
            var rig = BuildArticulatedHuman(rider.transform, "Vis", riderShirt, new Color32(0x28, 0x30, 0x3E, 0xFF),
                new Color32(0x1E, 0x1E, 0x22, 0xFF), false, default, false, false);
            rig.CurrentPose = DailyActivityPose.SittingTea;

            if (addPillionSnatcher)
            {
                GameObject pillion = new GameObject("PillionSnatcher");
                pillion.transform.SetParent(root.transform, false);
                pillion.transform.localPosition = new Vector3(0f, 0.24f, -0.44f);
                var pRig = BuildArticulatedHuman(pillion.transform, "Vis", new Color32(0x3A, 0x26, 0x24, 0xFF),
                    new Color32(0x20, 0x22, 0x28, 0xFF), new Color32(0x18, 0x18, 0x1A, 0xFF),
                    false, default, false, false, attachBroom: true); // Holding catch-pole!
                pRig.CurrentPose = DailyActivityPose.SittingTea;
            }

            GameObject hl = CreateVehicleHeadlight(root.transform, new Vector3(0f, 0.95f, 0.58f));
            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = new[] { wF, wB },
                headlightRoot = hl,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 2.8f,
                loopWrapJump = loopWrap,
                hornWarningVi = hornVi
            };
        }

        private static PooledVehicleSlot CreateBicycleVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Color32 frameColor,
            Color32 riderShirt,
            Vector3[] route,
            float speed,
            bool loopWrap,
            string bellVi,
            bool conicalHat,
            bool hasBasket,
            bool hasPillionFriend)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Transform bikeSlot = new GameObject("MeshySlot_Bicycle2004").transform;
            bikeSlot.SetParent(root.transform, false);

            Material frameMat = GetMat($"BikeFrame_{frameColor.r}_{frameColor.g}", frameColor);
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material chromeMat = GetMat("StainlessSteel", new Color32(0xB8, 0xBE, 0xC4, 0xFF));
            Material basketMat = GetMat("WireBasket", new Color32(0x8E, 0x94, 0x9A, 0xFF));
            Material bookWhite = GetMat("RoadStripeWhite", new Color32(0xEC, 0xE8, 0xDE, 0xFF));

            // Thin classic 2004 Vietnamese bicycle frame (Hòa Bình / Thống Nhất / Mini Nhật)
            GameObject seatTube = CreateVisualBox(bikeSlot, "SeatTube", new Vector3(0f, 0.52f, -0.16f), new Vector3(0.045f, 0.48f, 0.045f), frameMat);
            seatTube.transform.localEulerAngles = new Vector3(-12f, 0f, 0f);
            GameObject downTube = CreateVisualBox(bikeSlot, "DownTube", new Vector3(0f, 0.52f, 0.16f), new Vector3(0.045f, 0.58f, 0.045f), frameMat);
            downTube.transform.localEulerAngles = new Vector3(36f, 0f, 0f);
            CreateVisualBox(bikeSlot, "TopTube", new Vector3(0f, 0.67f, 0.08f), new Vector3(0.04f, 0.04f, 0.50f), frameMat);
            CreateVisualBox(bikeSlot, "ChainStay", new Vector3(0f, 0.32f, -0.34f), new Vector3(0.09f, 0.04f, 0.42f), frameMat);
            GameObject fork = CreateVisualBox(bikeSlot, "FrontFork", new Vector3(0f, 0.58f, 0.46f), new Vector3(0.045f, 0.56f, 0.045f), chromeMat);
            fork.transform.localEulerAngles = new Vector3(-14f, 0f, 0f);

            CreateVisualBox(bikeSlot, "Handlebar", new Vector3(0f, 0.88f, 0.39f), new Vector3(0.54f, 0.045f, 0.045f), chromeMat);
            CreateVisualBox(bikeSlot, "Saddle", new Vector3(0f, 0.77f, -0.20f), new Vector3(0.15f, 0.055f, 0.23f), tireBlack);
            CreateVisualBox(bikeSlot, "RearRack_GacBaGa", new Vector3(0f, 0.63f, -0.52f), new Vector3(0.16f, 0.04f, 0.38f), chromeMat);

            if (hasBasket)
            {
                CreateVisualBox(bikeSlot, "FrontBasket", new Vector3(0f, 0.73f, 0.54f), new Vector3(0.26f, 0.18f, 0.22f), basketMat);
                CreateVisualBox(bikeSlot, "BasketBooks", new Vector3(0f, 0.78f, 0.54f), new Vector3(0.18f, 0.10f, 0.16f), bookWhite);
            }

            Transform wF = CreateBicycleWheel(bikeSlot, "WheelFront", new Vector3(0f, 0.31f, 0.55f), tireBlack, chromeMat);
            Transform wB = CreateBicycleWheel(bikeSlot, "WheelBack", new Vector3(0f, 0.31f, -0.53f), tireBlack, chromeMat);

            // Cyclist with hands gripping handlebars & live pedaling legs
            GameObject rider = new GameObject("MeshySlot_Cyclist");
            rider.transform.SetParent(root.transform, false);
            rider.transform.localPosition = new Vector3(0f, 0.05f, -0.20f);
            var rig = BuildArticulatedHuman(rider.transform, "Vis", riderShirt, new Color32(0x28, 0x34, 0x48, 0xFF),
                new Color32(0x1E, 0x1E, 0x22, 0xFF), false, default, conicalHat, false);
            UnityEngine.Object.DestroyImmediate(rig); // Driven directly by zero-GC pedaling in StreetTrafficDirector!

            Transform torso = rider.transform.Find("Vis/Pelvis/TorsoPivot");
            Transform armL = rider.transform.Find("Vis/Pelvis/TorsoPivot/LeftArmPivot");
            Transform armR = rider.transform.Find("Vis/Pelvis/TorsoPivot/RightArmPivot");
            Transform legL = rider.transform.Find("Vis/Pelvis/LeftLegPivot");
            Transform legR = rider.transform.Find("Vis/Pelvis/RightLegPivot");
            if (torso != null) torso.localRotation = Quaternion.Euler(14f, 0f, 0f);
            if (armL != null) armL.localRotation = Quaternion.Euler(-52f, 6f, 0f);
            if (armR != null) armR.localRotation = Quaternion.Euler(-52f, -6f, 0f);

            // Classic 2004 student pillion friend sitting sideways on rear gác-ba-ga!
            if (hasPillionFriend)
            {
                GameObject pillion = new GameObject("MeshySlot_PillionStudentSideways");
                pillion.transform.SetParent(root.transform, false);
                pillion.transform.localPosition = new Vector3(0.04f, -0.04f, -0.52f);
                pillion.transform.localEulerAngles = new Vector3(0f, 90f, 0f); // Seated sideways ("ngồi vắt chân một bên gác-ba-ga")
                var pRig = BuildArticulatedHuman(pillion.transform, "Vis", new Color32(0xE2, 0xD8, 0x96, 0xFF),
                    new Color32(0x26, 0x36, 0x4E, 0xFF), new Color32(0x1C, 0x1A, 0x1E, 0xFF),
                    false, default, false, true);
                pRig.CurrentPose = DailyActivityPose.SittingTea;
            }

            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = new[] { wF, wB },
                pedalLeftLeg = legL,
                pedalRightLeg = legR,
                pedalBasePitch = -38f,
                headlightRoot = null,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 2.4f,
                loopWrapJump = loopWrap,
                hornWarningVi = bellVi
            };
        }

        private static PooledVehicleSlot CreateCycloVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Color32 seatColor,
            Color32 driverShirt,
            Vector3[] route,
            float speed,
            bool loopWrap,
            string bellVi,
            bool hasPassenger)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Transform cycloSlot = new GameObject("MeshySlot_HanoiCyclo2004").transform;
            cycloSlot.SetParent(root.transform, false);

            Material seatMat = GetMat($"CycloSeat_{seatColor.r}_{seatColor.g}", seatColor);
            Material frameGreen = GetMat("CycloFrameGreen", new Color32(0x26, 0x52, 0x3E, 0xFF));
            Material hoodCanvas = GetMat("CycloHoodBeige", new Color32(0xDF, 0xD5, 0xBC, 0xFF));
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material chromeMat = GetMat("StainlessSteel", new Color32(0xB8, 0xBE, 0xC4, 0xFF));

            // 3-Wheel Hanoi Xích Lô: Front passenger carriage + Beige sun-hood + Rear pedaling driver frame
            CreateVisualBox(cycloSlot, "FootPlatform", new Vector3(0f, 0.22f, 0.72f), new Vector3(0.88f, 0.06f, 0.50f), frameGreen);
            CreateVisualBox(cycloSlot, "PassengerCushion", new Vector3(0f, 0.44f, 0.34f), new Vector3(0.86f, 0.14f, 0.46f), seatMat);
            CreateVisualBox(cycloSlot, "PassengerBackrest", new Vector3(0f, 0.76f, 0.10f), new Vector3(0.86f, 0.54f, 0.12f), seatMat);
            CreateVisualBox(cycloSlot, "SidePanelL", new Vector3(-0.45f, 0.58f, 0.38f), new Vector3(0.06f, 0.34f, 0.58f), frameGreen);
            CreateVisualBox(cycloSlot, "SidePanelR", new Vector3(0.45f, 0.58f, 0.38f), new Vector3(0.06f, 0.34f, 0.58f), frameGreen);

            // Folded/raised beige canvas canopy ("Mui xích lô Hà Nội")
            CreateVisualBox(cycloSlot, "HoodStrutL", new Vector3(-0.44f, 1.06f, 0.12f), new Vector3(0.04f, 0.68f, 0.04f), chromeMat);
            CreateVisualBox(cycloSlot, "HoodStrutR", new Vector3(0.44f, 1.06f, 0.12f), new Vector3(0.04f, 0.68f, 0.04f), chromeMat);
            GameObject hoodRoof = CreateVisualBox(cycloSlot, "CanvasSunHood", new Vector3(0f, 1.40f, 0.28f), new Vector3(0.94f, 0.08f, 0.78f), hoodCanvas);
            hoodRoof.transform.localEulerAngles = new Vector3(6f, 0f, 0f);
            CreateVisualBox(cycloSlot, "HoodBackCurtain", new Vector3(0f, 1.16f, -0.06f), new Vector3(0.90f, 0.44f, 0.05f), hoodCanvas);

            // Rear bicycle frame & wide steering bar
            CreateVisualBox(cycloSlot, "RearSpineFrame", new Vector3(0f, 0.48f, -0.46f), new Vector3(0.09f, 0.10f, 1.08f), frameGreen);
            CreateVisualBox(cycloSlot, "SteeringHandlebar", new Vector3(0f, 0.98f, -0.14f), new Vector3(0.76f, 0.045f, 0.045f), chromeMat);
            CreateVisualBox(cycloSlot, "DriverSaddle", new Vector3(0f, 0.88f, -0.62f), new Vector3(0.16f, 0.06f, 0.24f), tireBlack);

            Transform wFL = CreateBicycleWheel(cycloSlot, "WheelFrontL", new Vector3(-0.54f, 0.32f, 0.44f), tireBlack, chromeMat);
            Transform wFR = CreateBicycleWheel(cycloSlot, "WheelFrontR", new Vector3(0.54f, 0.32f, 0.44f), tireBlack, chromeMat);
            Transform wRear = CreateBicycleWheel(cycloSlot, "WheelRear", new Vector3(0f, 0.32f, -0.98f), tireBlack, chromeMat);

            // Cyclo Driver in Nón Lá standing/pedaling high behind the passenger carriage
            GameObject driver = new GameObject("MeshySlot_CycloDriver");
            driver.transform.SetParent(root.transform, false);
            driver.transform.localPosition = new Vector3(0f, 0.14f, -0.60f);
            var dRig = BuildArticulatedHuman(driver.transform, "Vis", driverShirt, new Color32(0x32, 0x34, 0x2E, 0xFF),
                new Color32(0x22, 0x20, 0x20, 0xFF), false, default, hasConicalHat: true, hasHairBun: false);
            UnityEngine.Object.DestroyImmediate(dRig);

            Transform dTorso = driver.transform.Find("Vis/Pelvis/TorsoPivot");
            Transform dArmL = driver.transform.Find("Vis/Pelvis/TorsoPivot/LeftArmPivot");
            Transform dArmR = driver.transform.Find("Vis/Pelvis/TorsoPivot/RightArmPivot");
            Transform dLegL = driver.transform.Find("Vis/Pelvis/LeftLegPivot");
            Transform dLegR = driver.transform.Find("Vis/Pelvis/RightLegPivot");
            if (dTorso != null) dTorso.localRotation = Quaternion.Euler(10f, 0f, 0f);
            if (dArmL != null) dArmL.localRotation = Quaternion.Euler(-46f, 10f, 0f);
            if (dArmR != null) dArmR.localRotation = Quaternion.Euler(-46f, -10f, 0f);

            if (hasPassenger)
            {
                GameObject passenger = new GameObject("MeshySlot_CycloPassenger");
                passenger.transform.SetParent(root.transform, false);
                passenger.transform.localPosition = new Vector3(0f, -0.08f, 0.30f);
                var pRig = BuildArticulatedHuman(passenger.transform, "Vis", new Color32(0xE2, 0xC8, 0x8A, 0xFF),
                    new Color32(0x2C, 0x34, 0x46, 0xFF), new Color32(0x20, 0x1E, 0x22, 0xFF),
                    false, default, hasConicalHat: false, hasHairBun: true);
                pRig.CurrentPose = DailyActivityPose.SittingTea;
            }

            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = new[] { wFL, wFR, wRear },
                pedalLeftLeg = dLegL,
                pedalRightLeg = dLegR,
                pedalBasePitch = -30f,
                headlightRoot = null,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 2.8f,
                loopWrapJump = loopWrap,
                hornWarningVi = bellVi
            };
        }

        private static PooledVehicleSlot CreateRichKidScooterVehicle(
            Transform parent,
            string name,
            Vector3 startPos,
            Vector3[] route,
            float speed,
            string hornVi)
        {
            // Flashy 2004 "Công tử Đại Gia / Rich Kid" Pearl-White Honda @ / Spacy Automatic Scooter
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = startPos;

            Material pearlWhite = GetMat("RichScooterPearlWhite", new Color32(0xF6, 0xF5, 0xF0, 0xFF));
            Material goldTrim = GetMat("RichGoldTrim", new Color32(0xD8, 0xAF, 0x42, 0xFF));
            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));
            Material chromeMat = GetMat("StainlessSteel", new Color32(0xB8, 0xBE, 0xC4, 0xFF));

            Transform scooter = new GameObject("MeshySlot_RichKidScooter2004").transform;
            scooter.SetParent(root.transform, false);

            CreateVisualBox(scooter, "ScooterFloorboard", new Vector3(0f, 0.34f, 0.05f), new Vector3(0.44f, 0.14f, 1.15f), pearlWhite);
            CreateVisualBox(scooter, "FrontFairingShield", new Vector3(0f, 0.72f, 0.48f), new Vector3(0.52f, 0.68f, 0.28f), pearlWhite);
            CreateVisualBox(scooter, "RearBodyCowl", new Vector3(0f, 0.58f, -0.34f), new Vector3(0.46f, 0.38f, 0.76f), pearlWhite);
            CreateVisualBox(scooter, "GoldEmblem", new Vector3(0f, 0.78f, 0.63f), new Vector3(0.24f, 0.10f, 0.03f), goldTrim);
            CreateVisualBox(scooter, "LuxurySeat", new Vector3(0f, 0.78f, -0.24f), new Vector3(0.34f, 0.12f, 0.74f), tireBlack);
            CreateVisualBox(scooter, "HandlebarCowl", new Vector3(0f, 1.04f, 0.42f), new Vector3(0.66f, 0.10f, 0.14f), pearlWhite);

            Transform wF = CreateWheel(scooter, "WheelFront", new Vector3(0f, 0.26f, 0.64f), 0.52f, 0.13f, tireBlack);
            Transform wB = CreateWheel(scooter, "WheelBack", new Vector3(0f, 0.26f, -0.58f), 0.52f, 0.13f, tireBlack);

            // Flashy Rich-Kid Rider (bright crimson polo shirt, dark sunglasses, spiky hair)
            GameObject rider = new GameObject("MeshySlot_RichKidRider");
            rider.transform.SetParent(root.transform, false);
            rider.transform.localPosition = new Vector3(0f, 0.26f, -0.10f);
            var rig = BuildArticulatedHuman(rider.transform, "Vis", new Color32(0xD8, 0x2C, 0x2E, 0xFF),
                new Color32(0xEE, 0xEC, 0xE4, 0xFF), new Color32(0x18, 0x18, 0x1C, 0xFF),
                false, default, false, false);
            rig.CurrentPose = DailyActivityPose.SittingTea;

            Transform head = rider.transform.Find("Vis/Pelvis/TorsoPivot/HeadPivot");
            if (head != null)
            {
                CreateVisualBox(head, "RichKidSunglasses", new Vector3(0f, 0.16f, 0.12f), new Vector3(0.20f, 0.05f, 0.04f), tireBlack);
            }

            GameObject hl = CreateVehicleHeadlight(root.transform, new Vector3(0f, 0.92f, 0.64f));
            return new PooledVehicleSlot
            {
                root = root.transform,
                wheels = new[] { wF, wB },
                headlightRoot = hl,
                routeWaypoints = route,
                cruiseSpeed = speed,
                stopRadiusForPlayer = 3.2f,
                loopWrapJump = true,
                hornWarningVi = hornVi
            };
        }

        private static Transform CreateBicycleWheel(Transform parent, string name, Vector3 localPos, Material tireMat, Material rimMat)
        {
            Transform pivot = CreateWheel(parent, name, localPos, 0.62f, 0.05f, tireMat);
            GameObject spokeCrossA = CreateVisualBox(pivot, "SpokeA", Vector3.zero, new Vector3(0.02f, 0.54f, 0.03f), rimMat);
            GameObject spokeCrossB = CreateVisualBox(pivot, "SpokeB", Vector3.zero, new Vector3(0.02f, 0.03f, 0.54f), rimMat);
            return pivot;
        }

        private static StreetDogAgent BuildArticulatedDog(
            Transform parent,
            string objName,
            string displayNameVi,
            Color32 coatColor,
            Vector3[] patrolPoints,
            Vector3 safeSpot,
            Transform playerTf)
        {
            GameObject dogGo = new GameObject(objName);
            dogGo.transform.SetParent(parent, false);
            dogGo.transform.position = patrolPoints[0];

            var bc = dogGo.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0.32f, 0f);
            bc.size = new Vector3(0.55f, 0.65f, 0.85f);

            Material furMat = GetMat($"DogCoat_{coatColor.r}_{coatColor.g}", coatColor);
            Material darkMat = GetMat("DogNoseDark", new Color32(0x28, 0x22, 0x1E, 0xFF));

            CreateVisualBox(dogGo.transform, "Body", new Vector3(0f, 0.34f, 0f), new Vector3(0.24f, 0.24f, 0.54f), furMat);

            Transform head = new GameObject("HeadPivot").transform;
            head.SetParent(dogGo.transform, false);
            head.localPosition = new Vector3(0f, 0.44f, 0.26f);
            CreateVisualBox(head, "Head", new Vector3(0f, 0.05f, 0.08f), new Vector3(0.20f, 0.19f, 0.22f), furMat);
            CreateVisualBox(head, "Snout", new Vector3(0f, 0.01f, 0.21f), new Vector3(0.11f, 0.10f, 0.14f), furMat);
            CreateVisualBox(head, "Nose", new Vector3(0f, 0.03f, 0.28f), new Vector3(0.05f, 0.04f, 0.03f), darkMat);
            CreateVisualBox(head, "EarL", new Vector3(-0.08f, 0.15f, 0.05f), new Vector3(0.05f, 0.09f, 0.06f), darkMat);
            CreateVisualBox(head, "EarR", new Vector3(0.08f, 0.15f, 0.05f), new Vector3(0.05f, 0.09f, 0.06f), darkMat);

            Transform tail = new GameObject("TailPivot").transform;
            tail.SetParent(dogGo.transform, false);
            tail.localPosition = new Vector3(0f, 0.44f, -0.26f);
            CreateVisualBox(tail, "TailMesh", new Vector3(0f, 0.08f, -0.10f), new Vector3(0.05f, 0.05f, 0.22f), furMat);

            Transform fl = CreateDogLeg(dogGo.transform, "FL", new Vector3(-0.08f, 0.24f, 0.18f), furMat);
            Transform fr = CreateDogLeg(dogGo.transform, "FR", new Vector3(0.08f, 0.24f, 0.18f), furMat);
            Transform bl = CreateDogLeg(dogGo.transform, "BL", new Vector3(-0.08f, 0.24f, -0.18f), furMat);
            Transform br = CreateDogLeg(dogGo.transform, "BR", new Vector3(0.08f, 0.24f, -0.18f), furMat);

            var agent = dogGo.AddComponent<StreetDogAgent>();
            agent.ConfigureDog(displayNameVi, patrolPoints, safeSpot, playerTf, tail, head, fl, fr, bl, br);
            return agent;
        }

        private static Transform CreateDogLeg(Transform parent, string name, Vector3 pos, Material mat)
        {
            Transform p = new GameObject(name).transform;
            p.SetParent(parent, false);
            p.localPosition = pos;
            CreateVisualBox(p, "Leg", new Vector3(0f, -0.12f, 0f), new Vector3(0.06f, 0.24f, 0.06f), mat);
            return p;
        }

        private static Transform CreateWheel(Transform parent, string name, Vector3 localPos, float diameter, float width, Material mat)
        {
            Transform pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = localPos;

            GameObject cyl = CreateVisualCylinder(pivot, "Tire", Vector3.zero, new Vector3(diameter, width * 0.5f, diameter), mat);
            cyl.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            return pivot;
        }

        private static GameObject CreateVehicleHeadlight(Transform parent, Vector3 localPos)
        {
            GameObject go = new GameObject("NightHeadlight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = new Color(1f, 0.88f, 0.56f, 1f);
            light.intensity = 10f;
            light.range = 14f;
            light.spotAngle = 48f;
            light.shadows = LightShadows.None;
            go.SetActive(false);
            return go;
        }

        private static void BuildTubeHouse(
            Transform parent,
            string name,
            Vector3 basePos,
            float width,
            float depth,
            int floors,
            float facingYaw,
            Material wallMat,
            Material shutterMat,
            Material awningMat,
            Material steelMat)
        {
            GameObject house = new GameObject(name);
            house.transform.SetParent(parent, false);
            house.transform.position = basePos;
            house.transform.eulerAngles = new Vector3(0f, facingYaw, 0f);

            float h = floors * 3.3f;
            CreateVisualBox(house.transform, "MainBlock", new Vector3(0f, h * 0.5f, 0f), new Vector3(width, h, depth), wallMat);

            // Ground-floor awning
            CreateVisualBox(house.transform, "FrontAwning", new Vector3(0f, 2.75f, depth * 0.5f + 0.65f), new Vector3(width * 0.94f, 0.10f, 1.35f), awningMat);

            // Upper-floor balconies & green wooden window shutters
            for (int f = 1; f < floors; f++)
            {
                float fy = f * 3.3f;
                CreateVisualBox(house.transform, $"Balcony_{f}", new Vector3(0f, fy + 0.12f, depth * 0.5f + 0.45f), new Vector3(width * 0.78f, 0.18f, 0.9f), wallMat);
                CreateVisualBox(house.transform, $"Railing_{f}", new Vector3(0f, fy + 0.62f, depth * 0.5f + 0.86f), new Vector3(width * 0.78f, 0.82f, 0.07f), shutterMat);
                CreateVisualBox(house.transform, $"WindowL_{f}", new Vector3(-width * 0.22f, fy + 1.55f, depth * 0.5f + 0.04f), new Vector3(0.85f, 1.25f, 0.06f), shutterMat);
                CreateVisualBox(house.transform, $"WindowR_{f}", new Vector3(width * 0.22f, fy + 1.55f, depth * 0.5f + 0.04f), new Vector3(0.85f, 1.25f, 0.06f), shutterMat);
            }

            // Iconic 2004 Hanoi horizontal stainless rooftop water tank ("Bồn nước Inox Sơn Hà")
            GameObject tank = CreateVisualCylinder(house.transform, "RooftopInoxTank", new Vector3(width * 0.18f, h + 0.55f, -0.4f), new Vector3(0.95f, 0.85f, 0.95f), steelMat);
            tank.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
        }

        private static void BuildStreetTree(Transform parent, string name, Vector3 pos, float scale, Material trunkMat, Material leafMat)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;

            CreateSolidBox(tree.transform, "Trunk", new Vector3(0f, 1.5f * scale, 0f), new Vector3(0.42f * scale, 3.0f * scale, 0.42f * scale), trunkMat);
            CreateVisualSphere(tree.transform, "CanopyMain", new Vector3(0f, 3.6f * scale, 0f), new Vector3(3.4f * scale, 2.2f * scale, 3.4f * scale), leafMat);
            CreateVisualSphere(tree.transform, "CanopySide", new Vector3(0.8f * scale, 3.2f * scale, 0.6f * scale), new Vector3(2.4f * scale, 1.7f * scale, 2.4f * scale), leafMat);
        }

        private static void BuildBusStopShelter(Transform parent, Vector3 pos, Material roofMat, Material steelMat, Material benchMat)
        {
            GameObject stop = new GameObject("BusStop_NghiaTan2004");
            stop.transform.SetParent(parent, false);
            stop.transform.position = pos;

            CreateSolidBox(stop.transform, "PostL", new Vector3(-1.5f, 1.35f, 0f), new Vector3(0.10f, 2.7f, 0.10f), steelMat);
            CreateSolidBox(stop.transform, "PostR", new Vector3(1.5f, 1.35f, 0f), new Vector3(0.10f, 2.7f, 0.10f), steelMat);
            CreateVisualBox(stop.transform, "Roof", new Vector3(0f, 2.72f, 0.25f), new Vector3(3.4f, 0.10f, 1.5f), roofMat);
            CreateSolidBox(stop.transform, "Bench", new Vector3(0f, 0.26f, 0.1f), new Vector3(2.4f, 0.52f, 0.48f), benchMat);
        }

        private static void BuildDrainConstructionObstacle(Transform parent, Vector3 pos, Material redMat, Material whiteMat, Material concreteMat)
        {
            GameObject obs = new GameObject("Obstacle_DrainRepair2004");
            obs.transform.SetParent(parent, false);
            obs.transform.position = pos;

            // Physical obstacle collider forcing pedestrians & player to step around naturally
            CreateSolidBox(obs.transform, "ConcretePipe", new Vector3(0.45f, 0.35f, 0f), new Vector3(0.75f, 0.70f, 1.6f), concreteMat);
            CreateSolidBox(obs.transform, "BarrierBarRed", new Vector3(-0.35f, 0.82f, 0f), new Vector3(1.5f, 0.14f, 0.12f), redMat);
            CreateVisualBox(obs.transform, "BarrierStripe", new Vector3(-0.35f, 0.82f, 0.01f), new Vector3(0.55f, 0.15f, 0.13f), whiteMat);
            CreateVisualBox(obs.transform, "LegL", new Vector3(-0.95f, 0.42f, 0f), new Vector3(0.08f, 0.85f, 0.45f), concreteMat);
            CreateVisualBox(obs.transform, "LegR", new Vector3(0.25f, 0.42f, 0f), new Vector3(0.08f, 0.85f, 0.45f), concreteMat);
        }

        private static void BuildParkedBicycle(Transform parent, string name, Vector3 pos, float yaw, Material frameMat, Material wheelMat, bool hasBasket = false)
        {
            GameObject bike = new GameObject($"MeshySlot_{name}");
            bike.transform.SetParent(parent, false);
            bike.transform.position = pos;
            bike.transform.eulerAngles = new Vector3(0f, yaw, 6f);

            Material tireBlack = GetMat("TireRubber", new Color32(0x1C, 0x1D, 0x20, 0xFF));

            // Invisible obstacle collider + slender tubular 2004 bicycle frame (no thick solid slab!)
            var bc = bike.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0.50f, 0f);
            bc.size = new Vector3(0.28f, 0.95f, 1.35f);

            GameObject seatTube = CreateVisualBox(bike.transform, "SeatTube", new Vector3(0f, 0.52f, -0.16f), new Vector3(0.045f, 0.48f, 0.045f), frameMat);
            seatTube.transform.localEulerAngles = new Vector3(-12f, 0f, 0f);
            GameObject downTube = CreateVisualBox(bike.transform, "DownTube", new Vector3(0f, 0.52f, 0.16f), new Vector3(0.045f, 0.58f, 0.045f), frameMat);
            downTube.transform.localEulerAngles = new Vector3(36f, 0f, 0f);
            CreateVisualBox(bike.transform, "TopTube", new Vector3(0f, 0.67f, 0.08f), new Vector3(0.04f, 0.04f, 0.50f), frameMat);
            CreateVisualBox(bike.transform, "ChainStay", new Vector3(0f, 0.32f, -0.34f), new Vector3(0.09f, 0.04f, 0.42f), frameMat);
            CreateVisualBox(bike.transform, "Handlebar", new Vector3(0f, 0.88f, 0.40f), new Vector3(0.52f, 0.045f, 0.045f), wheelMat);
            GameObject fork = CreateVisualBox(bike.transform, "FrontFork", new Vector3(0f, 0.58f, 0.46f), new Vector3(0.045f, 0.54f, 0.045f), wheelMat);
            fork.transform.localEulerAngles = new Vector3(-14f, 0f, 0f);
            CreateVisualBox(bike.transform, "Saddle", new Vector3(0f, 0.77f, -0.20f), new Vector3(0.14f, 0.055f, 0.22f), tireBlack);
            CreateVisualBox(bike.transform, "RearRack_GacBaGa", new Vector3(0f, 0.63f, -0.52f), new Vector3(0.16f, 0.04f, 0.36f), wheelMat);
            if (hasBasket)
            {
                CreateVisualBox(bike.transform, "FrontBasket", new Vector3(0f, 0.73f, 0.54f), new Vector3(0.24f, 0.17f, 0.20f), wheelMat);
            }
            CreateBicycleWheel(bike.transform, "WF", new Vector3(0f, 0.31f, 0.54f), tireBlack, wheelMat);
            CreateBicycleWheel(bike.transform, "WB", new Vector3(0f, 0.31f, -0.52f), tireBlack, wheelMat);
        }

        private static void BuildClotheslineRack(Transform parent, Vector3 pos, Material poleMat, Material shirt1, Material shirt2, Material shirt3)
        {
            GameObject rack = new GameObject("XomTro_Clothesline");
            rack.transform.SetParent(parent, false);
            rack.transform.position = pos;

            CreateSolidBox(rack.transform, "PoleL", new Vector3(-1.8f, 1.15f, 0f), new Vector3(0.08f, 2.3f, 0.08f), poleMat);
            CreateSolidBox(rack.transform, "PoleR", new Vector3(1.8f, 1.15f, 0f), new Vector3(0.08f, 2.3f, 0.08f), poleMat);
            CreateVisualBox(rack.transform, "Wire", new Vector3(0f, 2.15f, 0f), new Vector3(3.6f, 0.03f, 0.03f), poleMat);
            CreateVisualBox(rack.transform, "HangingShirt1", new Vector3(-0.9f, 1.75f, 0f), new Vector3(0.55f, 0.72f, 0.04f), shirt1);
            CreateVisualBox(rack.transform, "HangingShirt2", new Vector3(0f, 1.78f, 0f), new Vector3(0.52f, 0.66f, 0.04f), shirt2);
            CreateVisualBox(rack.transform, "HangingTowel", new Vector3(0.95f, 1.82f, 0f), new Vector3(0.42f, 0.58f, 0.04f), shirt3);
        }

        // ========================================================================================================
        // LOW-LEVEL PRIMITIVE & MATERIAL HELPERS
        // ========================================================================================================

        private static void PositionSign(Transform root, string relPath, Vector3 pos, float yaw = 0f, bool local = false)
        {
            Transform t = root.Find(relPath);
            if (t == null) return;
            if (local)
            {
                t.localPosition = pos;
                t.localEulerAngles = new Vector3(0f, yaw, 0f);
            }
            else
            {
                t.position = pos;
                t.eulerAngles = new Vector3(0f, yaw, 0f);
            }
        }

        private static void SetPosition(Transform parent, string childName, Vector3 localPos)
        {
            Transform t = parent.Find(childName);
            if (t != null) t.localPosition = localPos;
        }

        private static void SetTransform(Transform parent, string childName, Vector3 localPos, Vector3 localScale, Material mat = null)
        {
            Transform t = parent.Find(childName);
            if (t == null) return;
            t.localPosition = localPos;
            t.localScale = localScale;
            if (mat != null)
            {
                var r = t.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = mat;
            }
        }

        private static GameObject CreateSolidBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateVisualBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject go = CreateSolidBox(parent, name, localPos, localScale, mat);
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            return go;
        }

        private static GameObject CreateVisualSphere(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateVisualCylinder(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void FitHudStatValueLabels()
        {
            var allTmps = UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include);
            foreach (var tmp in allTmps)
            {
                if (tmp == null) continue;
                if (tmp.name == "HungerVal" || tmp.name == "SpiritVal")
                {
                    tmp.fontSize = 14f;
                    tmp.alignment = TextAlignmentOptions.Right;
                    var rt = tmp.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.sizeDelta = new Vector2(68f, rt.sizeDelta.y);
                        if (rt.anchorMin.x > 0.5f)
                        {
                            rt.anchoredPosition = new Vector2(-10f, rt.anchoredPosition.y);
                        }
                    }
                }
            }
        }

        private static void EnsureMaterialFolder()
        {
            if (!Directory.Exists(MatFolder))
            {
                Directory.CreateDirectory(MatFolder);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
        }

        private static Material GetMat(string key, Color32 color)
        {
            if (MatCache.TryGetValue(key, out Material cached) && cached != null) return cached;

            string path = $"{MatFolder}/Mat_{key}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit")
                            ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                            ?? Shader.Find("Standard");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.14f);
            EditorUtility.SetDirty(mat);
            MatCache[key] = mat;
            return mat;
        }
    }
}
