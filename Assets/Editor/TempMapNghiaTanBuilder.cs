using System;
using System.Collections.Generic;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.LivingWorld;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// Idempotent Builder for Temporary Nghĩa Tân 2004 Pass (TM2 -> TM7):
    /// - TM2: Scrubs remaining serialized old text & renames PhoMyDinh_* / BusStop_MyDinh2004 -> NghiaTan.
    /// - TM3: Shrinks Room 404 to 3.5m x 4.5m x 2.6m ceiling, real barred window < 1m from damp brick wall,
    ///        >= 0.9m walkable aisle (1.5m actual), all 8 trash + 3 relics + fan/stove/10k/bed/jar + RoachFleeBehaviour updated.
    /// - TM4: Covers alley sky (cantilevered upper floors, tarps, wire bundles, laundry poles), narrows upper alley (z=60..85)
    ///        to 4.6m, adds 3 blocked dark fake side-alleys (3.5..4.7m deep), relocates upper-alley landmarks/routes,
    ///        and adds sodium-yellow night streetlamps.
    /// - TM5: Compresses courtyard width to 15m (x = -7.5..+7.5) with single-story fibro-cement boarding rows (403, 404, 405)
    ///        nestled beneath the 3-story Khu Tập Thể Chuồng Cọp blocks; keeps all NPCs >= 3.4m from Door 404.
    /// - TM6: Distinct heights/builds/colors/props for all characters + Tí & Chú Tám; hides Múa Quạt from demo.
    /// - TM7: Chú Tám pawnshop interior + standalone Assets/Scenes/LoThayChin_Temp.unity (not in Build Settings).
    /// </summary>
    public static class TempMapNghiaTanBuilder
    {
        private const string NgoScenePath = "Assets/Scenes/Ngo199.unity";

        [MenuItem("SiTu8X/Build Temp Map Nghia Tan (TM2-TM7)")]
        public static void ApplyAll()
        {
            TempCharacterAndPropStyler.ClearCache();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // 1. Build standalone Hồi 3 scene Assets/Scenes/LoThayChin_Temp.unity first (TM7)
            TempCharacterAndPropStyler.BuildLoThayChinTempScene();

            // 2. Open Ngo199.unity and apply TM2 -> TM7 under TempMap_Root without wiping previous work
            Scene scene = EditorSceneManager.OpenScene(NgoScenePath, OpenSceneMode.Single);
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) throw new Exception("World_Ngo199_Greybox not found in Ngo199.unity!");

            Transform oldTemp = world.transform.Find("TempMap_Root");
            if (oldTemp != null) UnityEngine.Object.DestroyImmediate(oldTemp.gameObject);

            GameObject tempRoot = new GameObject("TempMap_Root");
            tempRoot.transform.SetParent(world.transform, false);

            var host = UnityEngine.Object.FindAnyObjectByType<GameStateHost>();
            GameObject playerGo = GameObject.Find("Player");
            Transform playerTf = playerGo != null ? playerGo.transform : null;

            // Reset player cleanly to spawn (0, 0.05, 0)
            if (playerGo != null)
            {
                var cc = playerGo.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                playerGo.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, 0f), Quaternion.identity);
                if (cc != null) cc.enabled = true;
            }

            // Execute TM2 -> TM7 passes
            ApplyTM2_TextAndNghiaTanRenames(world.transform);
            ApplyTM4_SuffocatingAlleyAndFakePassages(world.transform, tempRoot.transform, host, playerTf);
            ApplyTM5_CrampedCourtyardAndFibroRow(world.transform, tempRoot.transform, host, playerTf);
            ApplyTM3_TinyRoom404_And_CompactRoom405(world.transform, tempRoot.transform);
            TempCharacterAndPropStyler.RestyleAllCharactersAndHideMuaQuat(world.transform, tempRoot.transform);

            Transform propChuTam = world.transform.Find("Zone1_Ngo199/Prop_Shop_ChuTam");
            TempCharacterAndPropStyler.BuildChuTamPawnshopInterior(tempRoot.transform, propChuTam);
            PositionSign(world.transform, "Zone1_Ngo199/Sign_ChuTam", new Vector3(-2.12f, 3.22f, 72.00f), 90f);

            SetupSodiumNightStreetlamps(world.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            VerifyTempMapInvariants(world.transform);
            Debug.Log("[TempMapNghiaTanBuilder] Completed TM2-TM7 cleanly: Nghĩa Tân text, 3.5x4.5m Room 404, 4.6m narrowed alley + 3 fake alleys + covered sky, 15m courtyard + single-story fibro row, distinct cast + Tí/Chú Tám, and LoThayChin_Temp.unity.");
        }

        // ========================================================================================================
        // TM2: CLEAN OLD SERIALIZED STRINGS & RENAME PHOMYDINH -> PHONGHIATAN
        // ========================================================================================================

        private static void ApplyTM2_TextAndNghiaTanRenames(Transform world)
        {
            // 1. Rename Boulevard & Bus Stop objects (N3)
            Transform arch = world.Find("LivingCity2004_Root/Architecture_Hanoi2004");
            if (arch != null)
            {
                RenameChildIfFound(arch, "PhoMyDinh_Asphalt", "PhoNghiaTan_Asphalt");
                RenameChildIfFound(arch, "PhoMyDinh_SouthSidewalk", "PhoNghiaTan_SouthSidewalk");
                RenameChildIfFound(arch, "PhoMyDinh_NorthSidewalk_W", "PhoNghiaTan_NorthSidewalk_W");
                RenameChildIfFound(arch, "PhoMyDinh_NorthSidewalk_E", "PhoNghiaTan_NorthSidewalk_E");
                RenameChildIfFound(arch, "BusStop_MyDinh2004", "BusStop_NghiaTan2004");
            }

            // 2. Update serialized NPC display names & hidden sign text (F2 & TM2)
            Transform enc = world.Find("DynamicEncounters_Root");
            if (enc != null)
            {
                SetWtiDisplayName(enc.Find("Enc_1_GiangHo_CoTu/NPC_ThayHuan"), "Anh Cả Đạo Lý & Đàn Em");
                SetWtiDisplayName(enc.Find("Enc_1_GiangHo_CoTu/NPC_TruongCon"), "Đàn Em");
                SetWtiDisplayName(enc.Find("Enc_2_Reviewer_BaBa/NPC_IdolTopTop"), "Chiến Thần Review (Trí Tuệ Vỉa Hè)");
                SetTmpText(enc.Find("Enc_1_GiangHo_CoTu/Sign_Huan"), "ANH CẢ ĐẠO LÝ");
                SetTmpText(enc.Find("Enc_1_GiangHo_CoTu/Sign_Truong"), "ĐÀN EM");
                SetTmpText(enc.Find("Enc_2_Reviewer_BaBa/Sign_Reviewer"), "CHIẾN THẦN REVIEW");
            }

            // 3. Update NostalgicActivities2004 flavor lines so zero real manga/band names remain serialized
            Transform nost = world.Find("NostalgicActivities2004_Root");
            if (nost != null)
            {
                var s1 = nost.Find("Spot1_SapTruyenTranh500d")?.GetComponent<FlavorSpotInteractable>();
                if (s1 != null)
                {
                    s1.Configure("Sạp thuê truyện tranh 500đ/cuốn", "Xem truyện tranh", new[]
                    {
                        "Toàn Bảy Viên Bi Rồng, Mèo Máy Tương Lai với báo Tuổi Học Trò 500đ/cuốn! Thi xong nhất định thuê nguyên chồng đọc bù.",
                        "Cậu học sinh cạnh sạp đang đứng đọc ké tập có đoạn biến hình tóc vàng dựng đứng, cười tít cả mắt."
                    });
                }

                var s2 = nost.Find("Spot2_QuanNetCo_AOE_PS1")?.GetComponent<FlavorSpotInteractable>();
                if (s2 != null)
                {
                    s2.Configure("Quán Điện Tử Đĩa Vuông & Nét Cỏ (2.000đ/tiếng)", "Ngó quán Đế Chế", new[]
                    {
                        "Trong quán rền vang tiếng hò: \"Chặt gỗ đi! Bơm thực cho tao lên đời 3!\" — mùi máy tính CRT nóng hầm hập đúng chất hè 2004.",
                        "Góc trong có hai anh đang đá Bóng Đá Nhật trên đầu đĩa vuông: \"Cấm đem hậu vệ trọc lên tiền đạo sút phạt đấy nhé!\""
                    });
                }

                var s7 = nost.Find("Spot7_SinhVienDanGuitar_CauThang")?.GetComponent<FlavorSpotInteractable>();
                if (s7 != null)
                {
                    s7.Configure("Nhóm sinh viên đàn Guitar bậc cầu thang", "Nghe đàn hát", new[]
                    {
                        "Tiếng guitar thùng gỗ ngân vang một bài rock sinh viên giữa chiều hè khu tập thể.",
                        "Cả nhóm vỗ tay hát đồng thanh, sai nhịp nhưng rất to."
                    });
                }

                // Refresh comic & net-cafe sign material textures
                Texture2D texComic = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures_TapThe2004/tex_sign_truyentranh.png");
                Texture2D texNet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures_TapThe2004/tex_sign_netco_ps1.png");
                BindQuadTex(nost.Find("Spot1_SapTruyenTranh500d/Sign_TruyenTranh500d"), texComic);
                BindQuadTex(nost.Find("Spot2_QuanNetCo_AOE_PS1/Sign_NetCoPS1"), texNet);
            }

            // 4. Scrub "ngoài phố Mỹ Đình" -> "ngoài phố" on Traffic2004_Director slot 1 (N2)
            var traffic = world.GetComponentInChildren<StreetTrafficDirector>(true);
            if (traffic != null)
            {
                var so = new SerializedObject(traffic);
                var arr = so.FindProperty("vehicles");
                if (arr != null)
                {
                    for (int i = 0; i < arr.arraySize; i++)
                    {
                        var hornProp = arr.GetArrayElementAtIndex(i).FindPropertyRelative("hornWarningVi");
                        if (hornProp != null && !string.IsNullOrEmpty(hornProp.stringValue) && hornProp.stringValue.Contains("phố Mỹ Đình"))
                        {
                            hornProp.stringValue = hornProp.stringValue.Replace("ngoài phố Mỹ Đình", "ngoài phố");
                        }
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        // ========================================================================================================
        // TM4: SUFFOCATING ALLEY (COVERED SKY D1 + NARROW 4.6M END D3 + 3 BLOCKED FAKE ALLEYS D4)
        // ========================================================================================================

        private static void ApplyTM4_SuffocatingAlleyAndFakePassages(
            Transform world,
            Transform tempRoot,
            GameStateHost host,
            Transform playerTf)
        {
            GameObject alleyRoot = new GameObject("TM4_SuffocatingAlley");
            alleyRoot.transform.SetParent(tempRoot, false);

            Material wallOchre = Mat("TM4_WallOchre", new Color32(0xD6, 0xBC, 0x84, 0xFF));
            Material wallDamp = Mat("TM4_WallDamp", new Color32(0x9E, 0x92, 0x7A, 0xFF));
            Material brickDark = Mat("TM4_BrickDark", new Color32(0x78, 0x46, 0x36, 0xFF));
            Material tarpBlue = Mat("TM4_TarpBlue", new Color32(0x2B, 0x56, 0x7A, 0xFF));
            Material tinRust = Mat("TM4_TinRust", new Color32(0x7E, 0x48, 0x38, 0xFF));
            Material cableBlack = Mat("TM4_CableBlack", new Color32(0x18, 0x18, 0x1C, 0xFF));
            Material bambooMat = Mat("TM4_BambooPole", new Color32(0xA6, 0x8C, 0x52, 0xFF));
            Material clothWhite = Mat("TM4_ClothWhite", new Color32(0xEA, 0xE6, 0xDA, 0xFF));
            Material clothPink = Mat("TM4_ClothPink", new Color32(0xC8, 0x6E, 0x72, 0xFF));
            Material jarTerracotta = Mat("TM4_ChumSanh", new Color32(0x6E, 0x3A, 0x28, 0xFF));
            Material ironRust = Mat("TM4_IronRust", new Color32(0x38, 0x44, 0x48, 0xFF));

            // -------- D1: BỊT BỚT TRỜI TRÊN ĐẦU NGÕ (z = 18..54) --------
            // Overhanging 2nd/3rd story cantilevered rooms, wide tarps, tangled wire bundles & overhead laundry poles
            float[] lowerOverhangZ = { 20.5f, 28.5f, 36.5f, 44.5f, 51.0f };
            for (int i = 0; i < lowerOverhangZ.Length; i++)
            {
                float oz = lowerOverhangZ[i];
                // Left & right jutting 2nd-story bays leaning 1.8m into the alley sky
                Box(alleyRoot.transform, $"SkyOverhang_L_{i}", new Vector3(-5.25f, 5.10f, oz), new Vector3(2.80f, 3.40f, 6.20f),
                    i % 2 == 0 ? wallOchre : wallDamp, solid: false);
                Box(alleyRoot.transform, $"SkyOverhang_R_{i}", new Vector3(5.25f, 5.30f, oz + 1.4f), new Vector3(2.80f, 3.40f, 6.20f),
                    i % 2 == 0 ? wallDamp : wallOchre, solid: false);

                // Slanted rusted tin & blue tarp awnings jutting further inward
                GameObject awL = Box(alleyRoot.transform, $"SkyAwning_L_{i}", new Vector3(-3.30f, 3.42f, oz), new Vector3(2.40f, 0.07f, 4.80f),
                    i % 2 == 0 ? tarpBlue : tinRust, solid: false);
                awL.transform.localEulerAngles = new Vector3(0f, 0f, -8f);

                GameObject awR = Box(alleyRoot.transform, $"SkyAwning_R_{i}", new Vector3(3.30f, 3.56f, oz + 1.6f), new Vector3(2.40f, 0.07f, 4.80f),
                    i % 2 == 0 ? tinRust : tarpBlue, solid: false);
                awR.transform.localEulerAngles = new Vector3(0f, 0f, 8f);
            }

            // Criss-crossing tangled 2004 power/telecom wire bundles & bamboo laundry lines across the sky (z = 19..83)
            for (float wz = 19.5f; wz <= 83.0f; wz += 5.5f)
            {
                float spanW = wz < 58f ? 11.5f : 5.4f;
                for (int b = 0; b < 3; b++)
                {
                    GameObject wire = Box(alleyRoot.transform, $"CrossCable_{wz:F0}_{b}",
                        new Vector3(0f, 3.85f + b * 0.14f, wz + b * 0.35f),
                        new Vector3(spanW, 0.035f, 0.035f), cableBlack, solid: false);
                    wire.transform.localEulerAngles = new Vector3(0f, (b - 1) * 14f, (b % 2 == 0 ? 3f : -3f));
                }

                if (((int)wz) % 2 == 1)
                {
                    Box(alleyRoot.transform, $"LaundryPole_{wz:F0}", new Vector3(0f, 4.25f, wz + 1.8f),
                        new Vector3(spanW * 0.85f, 0.04f, 0.04f), bambooMat, solid: false);
                    Box(alleyRoot.transform, $"HangingShirtA_{wz:F0}", new Vector3(-0.75f, 3.88f, wz + 1.8f),
                        new Vector3(0.48f, 0.68f, 0.04f), clothWhite, solid: false);
                    Box(alleyRoot.transform, $"HangingShirtB_{wz:F0}", new Vector3(0.65f, 3.92f, wz + 1.8f),
                        new Vector3(0.44f, 0.60f, 0.04f), clothPink, solid: false);
                }
            }

            // -------- D3: CUỐI NGÕ HẸP CÒN 4.6M (z = 59.5..85.2, x = -2.45..+2.45) --------
            // Pinch-in walls at z = 59.5..62.0 narrowing smoothly from +-6.5m to +-2.45m, with gaps for FakeAlleys 2 & 3 and Chú Tám window!
            Box(alleyRoot.transform, "NarrowStepIn_L", new Vector3(-4.60f, 2.50f, 60.20f), new Vector3(4.60f, 5.00f, 1.40f), wallOchre, solid: true);
            Box(alleyRoot.transform, "NarrowStepIn_R", new Vector3(4.60f, 2.50f, 60.20f), new Vector3(4.60f, 5.00f, 1.40f), wallOchre, solid: true);

            // West narrowed walls (x = -2.45): z=60.5..69.8, z=69.8..74.2 is Chú Tám iron-barred storefront!, z=74.2..75.3, gap z=75.3..77.1 FakeAlley3, z=77.1..85.6
            Box(alleyRoot.transform, "NarrowWall_L_Seg1", new Vector3(-2.65f, 2.50f, 65.15f), new Vector3(0.40f, 5.00f, 9.30f), wallDamp, solid: true);
            Box(alleyRoot.transform, "NarrowWall_L_Seg2", new Vector3(-2.65f, 2.50f, 74.75f), new Vector3(0.40f, 5.00f, 1.15f), wallOchre, solid: true);
            Box(alleyRoot.transform, "NarrowWall_L_Seg3", new Vector3(-2.65f, 2.50f, 81.35f), new Vector3(0.40f, 5.00f, 8.50f), wallDamp, solid: true);

            // East narrowed walls (x = +2.45): z=60.5..66.8, gap z=66.8..68.8 FakeAlley2, z=68.8..85.6
            Box(alleyRoot.transform, "NarrowWall_R_Seg1", new Vector3(2.65f, 2.50f, 63.65f), new Vector3(0.40f, 5.00f, 6.30f), wallOchre, solid: true);
            Box(alleyRoot.transform, "NarrowWall_R_Seg2", new Vector3(2.65f, 2.50f, 77.20f), new Vector3(0.40f, 5.00f, 16.80f), wallDamp, solid: true);

            // Leaning 2nd-story cantilevered upper floors along narrowed stretch leaving only a 2.5m sky slit!
            Box(alleyRoot.transform, "NarrowUpperOverhang_L", new Vector3(-2.15f, 4.85f, 73.0f), new Vector3(1.85f, 2.90f, 24.5f), wallOchre, solid: false);
            Box(alleyRoot.transform, "NarrowUpperOverhang_R", new Vector3(2.15f, 5.00f, 73.0f), new Vector3(1.85f, 2.90f, 24.5f), wallDamp, solid: false);

            // -------- D4: 3 KHE NGÁCH GIẢ TỐI SÂU 3.5-4.8M, BỊ CHẶN BỞI RÀO / XE ĐẠP / CHUM SÀNH --------
            // Fake Alley 1: West side at z = 36.2 (cut between lower houses, 2.1m wide, 4.6m deep, blocked at entrance)
            BuildFakeSideAlley(alleyRoot.transform, "FakeAlley_1_West_Z36",
                origin: new Vector3(-6.35f, 0f, 36.2f), yaw: -90f, width: 2.1f, depth: 4.6f,
                wallDamp, brickDark, jarTerracotta, ironRust, bambooMat);

            // Fake Alley 2: East side of narrowed stretch at z = 67.8 (2.0m wide, 4.5m deep)
            BuildFakeSideAlley(alleyRoot.transform, "FakeAlley_2_East_Z68",
                origin: new Vector3(2.55f, 0f, 67.8f), yaw: 90f, width: 2.0f, depth: 4.5f,
                wallDamp, brickDark, jarTerracotta, ironRust, bambooMat);

            // Fake Alley 3: West side of narrowed stretch at z = 76.2 (1.8m wide, 4.2m deep)
            BuildFakeSideAlley(alleyRoot.transform, "FakeAlley_3_West_Z76",
                origin: new Vector3(-2.55f, 0f, 76.2f), yaw: -90f, width: 1.8f, depth: 4.2f,
                wallDamp, brickDark, jarTerracotta, ironRust, bambooMat);

            // -------- RELOCATE UPPER-ALLEY LANDMARKS, SIGNS, POLES, CHUỒNG CỌP & ROUTES --------
            Transform zone1 = world.Find("Zone1_Ngo199");
            if (zone1 != null)
            {
                // Keep Alley_HouseWing_Left & Alley_HouseWing_Right tucked cleanly
                SetPos(zone1, "Alley_HouseWing_Left", new Vector3(-6.20f, 2.40f, 39.20f));
                SetPos(zone1, "Alley_HouseWing_Right", new Vector3(4.10f, 2.40f, 63.50f));

                // V-NÉT Phone Booth tucked along East narrowed wall (x = +1.88, z = 64.5 -> leaves 3.7m clear lane!)
                // Dress it as a recognizable 2004 blue card phone booth (blue metal frame, frosted glass panels, wall phone & keypad inside)
                Transform vnet = zone1.Find("Prop_Booth_VNET");
                if (vnet != null)
                {
                    vnet.position = new Vector3(1.88f, 1.25f, 64.50f);
                    var vmr = vnet.GetComponent<MeshRenderer>();
                    if (vmr != null) vmr.enabled = false; // Keep solid BoxCollider + TRG_BOOTH intact while showing detailed booth shell!

                    GameObject boothShell = new GameObject("MeshySlot_VNetPhoneBooth2004");
                    boothShell.transform.SetParent(alleyRoot.transform, false);
                    boothShell.transform.position = new Vector3(1.88f, 0f, 64.50f);

                    Material boothBlue = Mat("TM4_VNetBlue", new Color32(0x1E, 0x4E, 0x82, 0xFF));
                    Material boothGlass = Mat("TM4_VNetFrostedGlass", new Color32(0x9A, 0xB8, 0xC8, 0xFF));
                    Material phoneGrey = Mat("TM4_VNetPhoneUnit", new Color32(0xC8, 0xCC, 0xD0, 0xFF));
                    Material receiverRed = Mat("TM4_VNetHandset", new Color32(0xB8, 0x2E, 0x2A, 0xFF));

                    Box(boothShell.transform, "BoothRoof", new Vector3(0f, 2.38f, 0f), new Vector3(1.06f, 0.16f, 1.06f), boothBlue, solid: false);
                    Box(boothShell.transform, "BoothBackWall", new Vector3(0.46f, 1.18f, 0f), new Vector3(0.10f, 2.36f, 1.02f), boothBlue, solid: false);
                    Box(boothShell.transform, "BoothLowerSkirtN", new Vector3(0f, 0.42f, 0.48f), new Vector3(1.00f, 0.84f, 0.06f), boothBlue, solid: false);
                    Box(boothShell.transform, "BoothLowerSkirtS", new Vector3(0f, 0.42f, -0.48f), new Vector3(1.00f, 0.84f, 0.06f), boothBlue, solid: false);
                    Box(boothShell.transform, "BoothGlassN", new Vector3(0f, 1.56f, 0.48f), new Vector3(0.92f, 1.38f, 0.03f), boothGlass, solid: false);
                    Box(boothShell.transform, "BoothGlassS", new Vector3(0f, 1.56f, -0.48f), new Vector3(0.92f, 1.38f, 0.03f), boothGlass, solid: false);
                    Box(boothShell.transform, "PostNW", new Vector3(-0.48f, 1.18f, 0.48f), new Vector3(0.07f, 2.36f, 0.07f), boothBlue, solid: false);
                    Box(boothShell.transform, "PostSW", new Vector3(-0.48f, 1.18f, -0.48f), new Vector3(0.07f, 2.36f, 0.07f), boothBlue, solid: false);
                    Box(boothShell.transform, "WallCardPhoneBox", new Vector3(0.36f, 1.38f, 0f), new Vector3(0.14f, 0.38f, 0.28f), phoneGrey, solid: false);
                    Box(boothShell.transform, "PhoneHandset", new Vector3(0.30f, 1.38f, -0.10f), new Vector3(0.06f, 0.24f, 0.06f), receiverRed, solid: false);
                }
                PositionSign(world, "Zone1_Ngo199/Sign_VNet", new Vector3(1.68f, 2.86f, 64.50f), -55f);

                // Night Streetlamp & "Hải! Quay xe!" fitted cleanly inside the 4.6m narrowed lane (z = 79.5)
                SetPos(zone1, "Prop_StreetLampPole_Night", new Vector3(-2.25f, 2.20f, 79.50f));
                SetPos(zone1, "NightStreetLamp_Light", new Vector3(-1.45f, 3.85f, 79.50f));
                Transform hai = zone1.Find("Prop_Drama_HaiQuayXe");
                if (hai != null)
                {
                    hai.position = new Vector3(-0.35f, 0f, 79.50f);
                    Transform camActor = hai.Find("Vignette_HaiQuayXe_3D/Actor_Cameraman2004");
                    if (camActor != null) camActor.localPosition = new Vector3(1.35f, 0f, -1.05f);
                }

                // Narrowed Xóm Trọ Red Gate (width 4.9m at z = 85.2; Zone_Gate_XomTro z=85.2 < Blocker_XomTroGate z=85.7!)
                SetPosScale(zone1, "Gate_PillarL", new Vector3(-2.35f, 1.85f, 85.20f), new Vector3(0.55f, 3.70f, 0.55f));
                SetPosScale(zone1, "Gate_PillarR", new Vector3(2.35f, 1.85f, 85.20f), new Vector3(0.55f, 3.70f, 0.55f));
                SetPosScale(zone1, "Gate_SignRed", new Vector3(0f, 3.45f, 85.20f), new Vector3(5.30f, 0.72f, 0.50f));
                PositionSign(world, "Zone1_Ngo199/Sign_XomTro", new Vector3(0f, 3.45f, 84.85f), 0f);
                SetPos(zone1, "Prop_BangNoiQuy_Cong", new Vector3(-1.75f, 1.45f, 84.88f));
                SetPos(zone1, "Zone_Gate_XomTro", new Vector3(0f, 1.40f, 85.20f));
                SetPos(zone1, "Blocker_XomTroGate", new Vector3(0f, 1.50f, 85.70f));

                Transform gateVis = zone1.Find("Blocker_XomTroGate/GateBarrier_Visual");
                if (gateVis != null) gateVis.localScale = new Vector3(0.76f, 1f, 1f);
            }

            // Pull upper-alley Chuồng Cọp cages, poles & parked bicycle inward to x = +-2.2m
            Transform ktt = world.Find("KhuTapThe2004_Root");
            if (ktt != null)
            {
                SetPos(ktt, "Ngo_ChuongCop_L_2", new Vector3(-2.20f, 3.45f, 65.00f));
                SetPos(ktt, "Ngo_ChuongCop_R_2", new Vector3(2.20f, 6.45f, 68.50f));
                SetPos(ktt, "Ngo_ChuongCop_L_3", new Vector3(-2.20f, 6.45f, 77.00f));
                SetPos(ktt, "Ngo_ChuongCop_R_3", new Vector3(2.20f, 3.55f, 80.50f));
                SetPos(ktt, "BangTin_ToDanPho_OuterGate", new Vector3(1.65f, 1.55f, 84.88f));
                Transform outerBoard = ktt.Find("BangTin_ToDanPho_OuterGate");
                if (outerBoard != null) outerBoard.localScale = new Vector3(1.35f, 0.90f, 1f);
            }

            Transform arch = world.Find("LivingCity2004_Root/Architecture_Hanoi2004");
            if (arch != null)
            {
                SetPos(arch, "AlleyUtilityPole_3", new Vector3(-2.25f, 2.30f, 66.00f));
                SetPos(arch, "AlleyUtilityPole_4", new Vector3(-2.25f, 2.30f, 82.00f));
                SetPos(arch, "OverheadCable_A_4", new Vector3(-2.20f, 4.25f, 74.00f));
                SetPos(arch, "OverheadCable_B_4", new Vector3(-2.12f, 4.08f, 74.00f));
                SetPosScale(arch, "Ngo_Sidewalk_L2", new Vector3(-2.05f, 0.02f, 72.50f), new Vector3(0.80f, 0.04f, 24.50f));
                SetPosScale(arch, "Ngo_Sidewalk_R2", new Vector3(2.05f, 0.02f, 72.50f), new Vector3(0.80f, 0.04f, 24.50f));
                SetPos(arch, "MeshySlot_ParkedBike_TiHoaBinh", new Vector3(-2.05f, 0f, 68.60f));
            }

            // Update upper-alley Citizen & Bicycle waypoints so nobody walks or pedals into the narrowed 4.6m walls!
            Transform citizens = world.Find("LivingCity2004_Root/AmbientCitizens_2004");
            if (citizens != null)
            {
                RebindCitizenWaypoints(citizens.Find("Citizen_SiTuOnThi_2"), host, playerTf, new[]
                {
                    new Vector3(4.6f, 0f, 18.5f),
                    new Vector3(4.4f, 0f, 43.0f),
                    new Vector3(1.1f, 0f, 63.8f),
                    new Vector3(1.1f, 0f, 81.0f)
                }, 1.35f);

                RebindCitizenWaypoints(citizens.Find("Citizen_DanNgach12_7"), host, playerTf, new[]
                {
                    new Vector3(-14.5f, 0f, 56.2f),
                    new Vector3(-1.3f, 0f, 56.2f),
                    new Vector3(-1.2f, 0f, 73.2f),
                    new Vector3(1.3f, 0f, 57.0f),
                    new Vector3(14.5f, 0f, 57.0f)
                }, 1.25f);
            }

            var trafficDir = world.GetComponentInChildren<StreetTrafficDirector>(true);
            if (trafficDir != null)
            {
                var so = new SerializedObject(trafficDir);
                var arr = so.FindProperty("vehicles");
                if (arr != null)
                {
                    for (int i = 0; i < arr.arraySize; i++)
                    {
                        var elem = arr.GetArrayElementAtIndex(i);
                        var rootObj = elem.FindPropertyRelative("root").objectReferenceValue as Transform;
                        if (rootObj != null && rootObj.name == "Vehicle_Alley_XeDapCoDiCho")
                        {
                            rootObj.position = new Vector3(0.85f, 0f, 66.0f);
                            var wps = elem.FindPropertyRelative("routeWaypoints");
                            wps.arraySize = 4;
                            wps.GetArrayElementAtIndex(0).vector3Value = new Vector3(0.85f, 0f, 58.5f);
                            wps.GetArrayElementAtIndex(1).vector3Value = new Vector3(0.85f, 0f, 80.5f);
                            wps.GetArrayElementAtIndex(2).vector3Value = new Vector3(-0.85f, 0f, 80.5f);
                            wps.GetArrayElementAtIndex(3).vector3Value = new Vector3(-0.85f, 0f, 58.5f);
                        }
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void BuildFakeSideAlley(
            Transform parent,
            string name,
            Vector3 origin,
            float yaw,
            float width,
            float depth,
            Material wallMat,
            Material brickMat,
            Material jarMat,
            Material ironMat,
            Material bambooMat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = origin;
            root.transform.eulerAngles = new Vector3(0f, yaw, 0f);

            // Dark narrow side passage extending along local +Z (depth 4.2..4.6m), physically blocked at z = 0.65m
            Box(root.transform, "AlleyFloor", new Vector3(0f, -0.05f, depth * 0.5f), new Vector3(width + 0.4f, 0.10f, depth), brickMat, solid: false);
            Box(root.transform, "SideWallL", new Vector3(-width * 0.5f - 0.12f, 2.20f, depth * 0.5f), new Vector3(0.24f, 4.40f, depth), wallMat, solid: false);
            Box(root.transform, "SideWallR", new Vector3(width * 0.5f + 0.12f, 2.20f, depth * 0.5f), new Vector3(0.24f, 4.40f, depth), wallMat, solid: false);
            Box(root.transform, "DeadEndBackWall", new Vector3(0f, 2.20f, depth), new Vector3(width + 0.5f, 4.40f, 0.25f), brickMat, solid: false);
            Box(root.transform, "LowCeilingOverhang", new Vector3(0f, 2.95f, depth * 0.55f), new Vector3(width + 0.3f, 0.22f, depth * 0.85f), wallMat, solid: false);

            // Physical invisible player blocker + authentic 2004 clutter blocking entrance (terracotta water jar, iron grate, bamboo pole)
            Box(root.transform, "SolidPlayerBlocker", new Vector3(0f, 1.10f, 0.55f), new Vector3(width + 0.2f, 2.20f, 0.35f), null, solid: true, hideMesh: true);

            GameObject jar1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            jar1.name = "Blocked_ChumNuocSanh";
            jar1.transform.SetParent(root.transform, false);
            jar1.transform.localPosition = new Vector3(-width * 0.24f, 0.38f, 0.68f);
            jar1.transform.localScale = new Vector3(0.56f, 0.38f, 0.56f);
            UnityEngine.Object.DestroyImmediate(jar1.GetComponent<Collider>());
            jar1.GetComponent<Renderer>().sharedMaterial = jarMat;

            Box(root.transform, "Blocked_RustedGateFrame", new Vector3(width * 0.14f, 0.68f, 0.62f), new Vector3(width * 0.62f, 1.32f, 0.07f), ironMat, solid: false);
            GameObject pole = Box(root.transform, "Blocked_BambooCrossbar", new Vector3(0f, 0.86f, 0.52f), new Vector3(width * 0.96f, 0.06f, 0.06f), bambooMat, solid: false);
            pole.transform.localEulerAngles = new Vector3(0f, 0f, 7f);
        }

        // ========================================================================================================
        // TM5: CRAMPED 15M COURTYARD + LOW SINGLE-STORY FIBRO ROOMS (403, 404, 405) UNDER 3-STORY KHU TẬP THỂ
        // ========================================================================================================

        private static void ApplyTM5_CrampedCourtyardAndFibroRow(
            Transform world,
            Transform tempRoot,
            GameStateHost host,
            Transform playerTf)
        {
            GameObject courtRoot = new GameObject("TM5_FibroBoardingRow");
            courtRoot.transform.SetParent(tempRoot, false);

            Material limeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/TapThe2004/Mat_KTT_WeatheredLimeWall.mat")
                               ?? Mat("TM5_Lime", new Color32(0xD8, 0xC2, 0x8A, 0xFF));
            Material fibroMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/TapThe2004/Mat_KTT_FibroRustedRoof.mat")
                                ?? Mat("TM5_Fibro", new Color32(0x74, 0x6E, 0x64, 0xFF));
            Material brickWall = Mat("TM5_DampRedBrick", new Color32(0x7C, 0x42, 0x32, 0xFF));

            // 1. Compress Zone2_SanXomTro Courtyard to 15.0m wide x 24.0m long (x = -7.50..+7.50, z = 86.0..110.0)
            Transform zone2 = world.Find("Zone2_SanXomTro");
            if (zone2 != null)
            {
                zone2.localPosition = Vector3.zero;
                SetPosScale(zone2, "Ground_Courtyard", new Vector3(0f, -0.25f, 98.00f), new Vector3(15.60f, 0.50f, 24.80f));
                SetPosScale(zone2, "Wall_CourtFrontL", new Vector3(-5.05f, 2.20f, 86.00f), new Vector3(5.20f, 4.40f, 0.45f));
                SetPosScale(zone2, "Wall_CourtFrontR", new Vector3(5.05f, 2.20f, 86.00f), new Vector3(5.20f, 4.40f, 0.45f));
                SetPosScale(zone2, "Wall_CourtBack", new Vector3(0f, 2.20f, 110.00f), new Vector3(15.60f, 4.40f, 0.50f));

                // Low single-story boarding row facades (height 2.65m!) at x = -7.50 (Room 405 doorway z=98.32..99.68) & x = +7.50 (Room 404 doorway z=98.35..99.65)
                SetPosScale(zone2, "Wall_CourtLeft_A", new Vector3(-7.50f, 1.32f, 92.16f), new Vector3(0.24f, 2.65f, 12.32f));
                SetPosScale(zone2, "Wall_CourtLeft_B", new Vector3(-7.50f, 1.32f, 104.84f), new Vector3(0.24f, 2.65f, 10.32f));
                SetPosScale(zone2, "Wall_CourtLeft_Lintel", new Vector3(-7.50f, 2.38f, 99.00f), new Vector3(0.24f, 0.55f, 1.36f));

                SetPosScale(zone2, "Wall_CourtRight_A", new Vector3(7.50f, 1.32f, 92.17f), new Vector3(0.24f, 2.65f, 12.35f));
                SetPosScale(zone2, "Wall_CourtRight_B", new Vector3(7.50f, 1.32f, 104.82f), new Vector3(0.24f, 2.65f, 10.35f));
                SetPosScale(zone2, "Wall_CourtRight_Lintel", new Vector3(7.50f, 2.38f, 99.00f), new Vector3(0.24f, 0.55f, 1.30f));

                SetPosScale(zone2, "Blocker_Door404", new Vector3(7.50f, 1.08f, 99.00f), new Vector3(0.28f, 2.15f, 1.30f));
                PositionSign(world, "Zone2_SanXomTro/Sign_Door405", new Vector3(-7.26f, 2.42f, 99.00f), -90f);
                PositionSign(world, "Zone2_SanXomTro/Sign_Door404", new Vector3(7.26f, 2.42f, 99.00f), 90f);

                // Bà Sáu sweeping >= 9.2m clear of Door 404 (7.50, 99.00)
                Transform baSau = zone2.Find("NPC_BaSau");
                if (baSau != null)
                {
                    baSau.position = new Vector3(-3.30f, 0f, 91.20f);
                    Transform signBs = baSau.Find("Sign_BaSau");
                    if (signBs != null) signBs.localPosition = new Vector3(0f, 1.95f, 0f);
                    RebindCitizenWaypoints(baSau, host, playerTf, new[]
                    {
                        new Vector3(-3.30f, 0f, 91.20f),
                        new Vector3(-1.90f, 0f, 96.80f),
                        new Vector3(-3.60f, 0f, 103.20f)
                    }, 1.10f);
                }

                // Phích Bình Minh by NE shared water tank
                SetPos(zone2, "Prop_Thermos_BinhMinh", new Vector3(3.15f, 0.70f, 107.20f));
                PositionSign(world, "Zone2_SanXomTro/Sign_Thermos", new Vector3(3.15f, 1.75f, 107.20f), 15f);
            }

            // 2. Build Low Sloped Corrugated Fibro-Cement Roofs over both Single-Story Boarding Rows (P.401/405 West & P.403/404 East)
            GameObject eastFibroRoof = Box(courtRoot.transform, "DayTroCap4_EastFibroRoof",
                new Vector3(9.30f, 2.66f, 98.00f), new Vector3(4.30f, 0.08f, 23.80f), fibroMat, solid: false);
            eastFibroRoof.transform.localEulerAngles = new Vector3(0f, 0f, 4f);

            GameObject westFibroRoof = Box(courtRoot.transform, "DayTroCap4_WestFibroRoof",
                new Vector3(-9.30f, 2.66f, 98.00f), new Vector3(4.30f, 0.08f, 23.80f), fibroMat, solid: false);
            westFibroRoof.transform.localEulerAngles = new Vector3(0f, 0f, -4f);

            // Fill solid room mass for neighboring non-enterable single-story rooms (P.403 North of 404, storage South of 404, P.401 South of 405)
            Box(courtRoot.transform, "Room403_BlockMass", new Vector3(9.35f, 1.30f, 105.65f), new Vector3(3.60f, 2.60f, 8.60f), limeMat, solid: false);
            Box(courtRoot.transform, "EastSouth_BlockMass", new Vector3(9.35f, 1.30f, 91.30f), new Vector3(3.60f, 2.60f, 10.50f), limeMat, solid: false);
            Box(courtRoot.transform, "Room401_BlockMass", new Vector3(-9.35f, 1.30f, 91.20f), new Vector3(3.60f, 2.60f, 10.40f), limeMat, solid: false);
            Box(courtRoot.transform, "WestNorth_BlockMass", new Vector3(-9.35f, 1.30f, 105.75f), new Vector3(3.60f, 2.60f, 8.40f), limeMat, solid: false);

            // Damp red-brick outer walls sitting 0.72m (< 1m!) right outside Room 404 & Room 405 windows!
            Box(courtRoot.transform, "BrickWall_Outside404Window", new Vector3(11.84f, 2.20f, 99.00f), new Vector3(0.24f, 4.40f, 6.20f), brickWall, solid: false);
            Box(courtRoot.transform, "BrickWall_Outside405Window", new Vector3(-11.84f, 2.20f, 99.00f), new Vector3(0.24f, 4.40f, 6.20f), brickWall, solid: false);

            // 3. Shift the 3-Story Khu Tập Thể Apartment Wings inward so their Chuồng Cọp cages loom right above the single-story fibro rows!
            Transform ktt = world.Find("KhuTapThe2004_Root");
            if (ktt != null)
            {
                SetPos(ktt, "DayA4_West", new Vector3(2.30f, 0f, -1.0f));
                SetPos(ktt, "DayB4_East", new Vector3(-2.30f, 0f, -1.0f));
                SetPos(ktt, "DayC4_North", new Vector3(0f, 0f, -2.0f));

                SetPos(ktt, "Staircase_NW_BlockA4", new Vector3(-5.75f, 0f, 106.80f));
                SetPos(ktt, "Staircase_SE_BlockB4", new Vector3(5.75f, 0f, 89.20f));

                SetPos(ktt, "Door_P401", new Vector3(-7.36f, 0f, 90.40f));
                SetPos(ktt, "Win_P401", new Vector3(-7.36f, 1.05f, 92.80f));
                SetPos(ktt, "Win_P405_Front", new Vector3(-7.36f, 1.05f, 95.60f));
                SetPos(ktt, "BepThan_P401", new Vector3(-6.80f, 0f, 91.50f));

                SetPos(ktt, "Door_P403_TuanLinh", new Vector3(7.36f, 0f, 104.50f));
                SetPos(ktt, "Win_P403", new Vector3(7.36f, 1.05f, 102.30f));
                SetPos(ktt, "Win_P404_Front", new Vector3(7.36f, 1.05f, 97.35f));
                SetPos(ktt, "BepThan_P403", new Vector3(6.80f, 0f, 103.40f));

                SetPos(ktt, "Door_P402", new Vector3(-2.60f, 0f, 109.72f));
                SetPos(ktt, "Win_P402", new Vector3(-0.30f, 1.05f, 109.72f));
                SetPos(ktt, "BepThan_P402", new Vector3(-3.65f, 0f, 109.05f));

                SetPos(ktt, "BikeShed_FibroRoof", new Vector3(-4.85f, 2.68f, 87.30f));
                SetPos(ktt, "BangTin_ToDanPho_Chalkboard", new Vector3(-4.85f, 1.56f, 86.32f));

                SetPos(ktt, "KTT_BanyanAndChessCorner", new Vector3(-1.35f, 0f, 101.60f));
                SetPos(ktt, "WaterTank_FibroRoof", new Vector3(4.55f, 2.35f, 107.60f));
                SetPos(ktt, "WashBasin_Red", new Vector3(3.45f, 0.12f, 108.30f));
                SetPos(ktt, "WashBasin_Blue", new Vector3(5.85f, 0.10f, 107.10f));
            }

            Transform arch = world.Find("LivingCity2004_Root/Architecture_Hanoi2004");
            if (arch != null)
            {
                SetPos(arch, "MeshySlot_ParkedBike_KTT_1", new Vector3(-6.15f, 0f, 87.35f));
                SetPos(arch, "MeshySlot_ParkedBike_KTT_2", new Vector3(-5.32f, 0f, 87.35f));
                SetPos(arch, "MeshySlot_ParkedBike_KTT_3", new Vector3(-4.48f, 0f, 87.35f));
                SetPos(arch, "MeshySlot_ParkedBike_KTT_4", new Vector3(-3.65f, 0f, 87.35f));
                SetPos(arch, "XomTro_WaterTank", new Vector3(4.65f, 0.65f, 107.60f));
                SetPos(arch, "XomTro_ThermosStand", new Vector3(3.15f, 0.32f, 107.20f));
                SetPos(arch, "XomTro_StarfruitTree", new Vector3(5.35f, 0f, 92.60f));
                SetPos(arch, "XomTro_Clothesline", new Vector3(-3.30f, 0f, 107.20f));
            }

            // 4. Reposition Courtyard Nostalgic Spots & Re-bind World Animation Loops (>= 5.5m clear of Door 404!)
            Transform nost = world.Find("NostalgicActivities2004_Root");
            if (nost != null)
            {
                // Hopscotch & Ô ăn quan at (-4.15, 0, 93.80)
                Transform spot4 = nost.Find("Spot4_TreConLoCo_OAnQuan_BanBi");
                if (spot4 != null)
                {
                    Vector3 c4 = new Vector3(-4.15f, 0f, 93.80f);
                    spot4.position = c4;
                    Transform hopper = spot4.Find("MeshySlot_KidHopscotch");
                    var hopLoop = hopper != null ? hopper.GetComponent<KidHopscotchLoop>() : null;
                    if (hopLoop != null)
                    {
                        hopLoop.Configure(new[]
                        {
                            c4 + new Vector3(-0.85f, 0f, -1.25f),
                            c4 + new Vector3(-0.85f, 0f, -0.70f),
                            c4 + new Vector3(-0.85f, 0f, -0.15f),
                            c4 + new Vector3(-0.85f, 0f, 0.40f),
                            c4 + new Vector3(-0.85f, 0f, 0.95f)
                        },
                        FindSub(hopper, "ArmL"), FindSub(hopper, "ArmR"), FindSub(hopper, "LegL"));
                    }
                }

                // Hide-and-seek at banyan tree (-2.45, 0, 101.60) & water tank (+5.35, 0, 108.50)
                SetPos(nost, "Spot5_TreConTronTim_GocBang", new Vector3(-2.45f, 0f, 101.60f));
                SetPos(nost, "Hider_BehindWaterTank", new Vector3(5.35f, 0f, 108.50f));

                // Badminton rotated along Z at (1.35, 0, 91.50) -> 8.5m away from Door 404!
                Transform spot6 = nost.Find("Spot6_SinhVienCauLong_SanTapThe");
                if (spot6 != null)
                {
                    Vector3 c6 = new Vector3(1.35f, 0f, 91.50f);
                    spot6.position = c6;
                    spot6.eulerAngles = new Vector3(0f, 90f, 0f);
                    Transform stuA = spot6.Find("MeshySlot_StudentBadminton_A");
                    Transform stuB = spot6.Find("MeshySlot_StudentBadminton_B");
                    Transform bird = spot6.Find("MeshySlot_QuaCauLong");
                    var volley = spot6.GetComponent<ParabolicVolleyLoop>();
                    if (volley != null && stuA != null && stuB != null && bird != null)
                    {
                        volley.Configure(
                            bird,
                            FindSub(stuA, "ArmR"),
                            FindSub(stuB, "ArmR"),
                            c6 + new Vector3(0f, 1.55f, 1.95f),
                            c6 + new Vector3(0f, 1.55f, -1.95f),
                            height: 1.45f,
                            duration: 1.15f,
                            footKick: false);
                    }
                }

                // Guitar trio at NE courtyard corner (1.95, 0, 105.80) -> 8.8m away from Door 404!
                Transform spot7 = nost.Find("Spot7_SinhVienDanGuitar_CauThang");
                if (spot7 != null)
                {
                    spot7.position = new Vector3(1.95f, 0f, 105.80f);
                    spot7.eulerAngles = new Vector3(0f, -65f, 0f);
                }
            }

            // 5. Update Courtyard Encounters, Citizen 8 & Courtyard Dog inside 15m courtyard
            Transform enc = world.Find("DynamicEncounters_Root");
            if (enc != null)
            {
                // Chủ Tịch Đa Cấp at (2.85, 0, 102.60) -> distance to Door 404 (7.50, 99.00) = 5.88m (>= 3.4m!)
                SetPos(enc, "Enc_4_DaCap_Cua404", new Vector3(2.85f, 0f, 102.60f));
                SetPos(enc, "Enc_5_Wibu_SanDem", new Vector3(-3.10f, 0f, 105.40f));
            }

            Transform citizens = world.Find("LivingCity2004_Root/AmbientCitizens_2004");
            if (citizens != null)
            {
                RebindCitizenWaypoints(citizens.Find("Citizen_SinhVienXomTro_8"), host, playerTf, new[]
                {
                    new Vector3(-5.1f, 0f, 90.0f),
                    new Vector3(-3.2f, 0f, 105.6f),
                    new Vector3(2.6f, 0f, 106.2f)
                }, 1.15f);
            }

            Transform dog3Tf = world.Find("LivingCity2004_Root/StreetDogsAndSnatcher_Director/Dog_CunXomTro");
            var dog3 = dog3Tf != null ? dog3Tf.GetComponent<StreetDogAgent>() : null;
            if (dog3 != null)
            {
                dog3Tf.position = new Vector3(1.1f, 0f, 94.5f);
                var dSo = new SerializedObject(dog3);
                var pts = dSo.FindProperty("patrolPoints");
                pts.arraySize = 3;
                pts.GetArrayElementAtIndex(0).vector3Value = new Vector3(1.1f, 0f, 94.5f);
                pts.GetArrayElementAtIndex(1).vector3Value = new Vector3(2.2f, 0f, 99.8f);
                pts.GetArrayElementAtIndex(2).vector3Value = new Vector3(-2.0f, 0f, 98.5f);
                dSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ========================================================================================================
        // TM3: TINY ROOM 404 (3.5M X 4.5M, CEILING 2.6M, WINDOW < 1M FROM BRICK WALL) & COMPACT ROOM 405
        // ========================================================================================================

        private static void ApplyTM3_TinyRoom404_And_CompactRoom405(Transform world, Transform tempRoot)
        {
            GameObject roomVisuals = new GameObject("TM3_Room404_405_ShellDetails");
            roomVisuals.transform.SetParent(tempRoot, false);

            Material wall404Mat = Mat("TM3_Room404Wall", new Color32(0xC9, 0xBA, 0x96, 0xFF));
            Material fibroCeiling = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/TapThe2004/Mat_KTT_FibroRustedRoof.mat")
                                    ?? Mat("TM3_Fibro", new Color32(0x76, 0x70, 0x66, 0xFF));
            Material ironBarMat = Mat("TM3_WindowBars", new Color32(0x2E, 0x3C, 0x3A, 0xFF));
            Material woodBedMat = Mat("TM3_PlankWood", new Color32(0x68, 0x46, 0x28, 0xFF));
            Material reedMat = Mat("TM3_ReedMat", new Color32(0xC6, 0xAE, 0x72, 0xFF));
            Material bulbMat = Mat("TM3_WarmBulb", new Color32(0xFF, 0xDF, 0x88, 0xFF));

            // -------- A. COMPACT ROOM 405 (West side: x = -7.62..-11.12 [3.5m], z = 96.75..101.25 [4.5m], h = 2.60m) --------
            Transform zone3 = world.Find("Zone3_Room405_Inspect");
            if (zone3 != null)
            {
                zone3.localPosition = Vector3.zero;
                SetPosScale(zone3, "Floor_405", new Vector3(-9.37f, -0.25f, 99.00f), new Vector3(3.80f, 0.50f, 4.80f));
                SetPosScale(zone3, "Wall_405_North", new Vector3(-9.37f, 1.32f, 101.35f), new Vector3(3.80f, 2.65f, 0.20f));
                SetPosScale(zone3, "Wall_405_South", new Vector3(-9.37f, 1.32f, 96.65f), new Vector3(3.80f, 2.65f, 0.20f));
                SetPosScale(zone3, "Wall_405_West", new Vector3(-11.18f, 1.32f, 99.00f), new Vector3(0.20f, 2.65f, 4.80f));

                SetPosScale(zone3, "Flaw_405_Roof", new Vector3(-9.37f, 2.58f, 99.00f), new Vector3(3.60f, 0.14f, 4.60f));
                SetPosScale(zone3, "Flaw_405_Window", new Vector3(-11.02f, 1.48f, 99.00f), new Vector3(0.16f, 1.05f, 1.25f));
                SetPosScale(zone3, "Flaw_405_Painting", new Vector3(-9.37f, 1.52f, 101.18f), new Vector3(1.15f, 0.85f, 0.10f));
                SetPosScale(zone3, "Flaw_405_Meter", new Vector3(-7.70f, 1.62f, 97.45f), new Vector3(0.32f, 0.48f, 0.18f));
                SetPosScale(zone3, "Flaw_405_Fan", new Vector3(-9.37f, 2.34f, 99.00f), new Vector3(1.05f, 0.16f, 1.05f));
            }

            // -------- B. TINY ROOM 404 (East side: interior 3.50m x 4.50m, ceiling 2.60m, x = 7.62..11.12, z = 96.75..101.25) --------
            Transform zone4 = world.Find("Zone4_Room404_CleanAndNight");
            if (zone4 == null) throw new Exception("Zone4_Room404_CleanAndNight missing!");

            zone4.localPosition = Vector3.zero;
            SetPosScale(zone4, "Floor_404", new Vector3(9.37f, -0.25f, 99.00f), new Vector3(3.80f, 0.50f, 4.80f));
            SetPosScale(zone4, "Wall_404_North", new Vector3(9.37f, 1.32f, 101.35f), new Vector3(3.80f, 2.65f, 0.20f));
            SetPosScale(zone4, "Wall_404_South", new Vector3(9.37f, 1.32f, 96.65f), new Vector3(3.80f, 2.65f, 0.20f));

            // Turn solid Wall_404_East into a real window wall opening (z = 98.42..99.58, y = 1.15..2.02) looking out at BrickWall_Outside404Window (x = 11.84, 0.66m away < 1m!)
            Transform eastWallOrig = zone4.Find("Wall_404_East");
            if (eastWallOrig != null)
            {
                // Repurpose Wall_404_East as the lower sill wall under the window so collider prevents walking out while window stays open!
                eastWallOrig.localPosition = new Vector3(11.18f, 0.58f, 99.00f);
                eastWallOrig.localScale = new Vector3(0.16f, 1.16f, 4.80f);
                eastWallOrig.GetComponent<Renderer>().sharedMaterial = wall404Mat;
            }
            Box(roomVisuals.transform, "Wall404_EastTop", new Vector3(11.18f, 2.32f, 99.00f), new Vector3(0.16f, 0.62f, 4.80f), wall404Mat, solid: true);
            Box(roomVisuals.transform, "Wall404_EastLeft", new Vector3(11.18f, 1.58f, 97.58f), new Vector3(0.16f, 0.88f, 1.72f), wall404Mat, solid: true);
            Box(roomVisuals.transform, "Wall404_EastRight", new Vector3(11.18f, 1.58f, 100.42f), new Vector3(0.16f, 0.88f, 1.72f), wall404Mat, solid: true);
            for (int b = -2; b <= 2; b++)
            {
                Box(roomVisuals.transform, $"Wall404_WinBar_{b + 2}", new Vector3(11.18f, 1.58f, 99.00f + b * 0.22f),
                    new Vector3(0.03f, 0.88f, 0.03f), ironBarMat, solid: false);
            }

            // Low 2.60m Fibro ceiling + single weak hanging 40W bulb
            Box(roomVisuals.transform, "Room404_Ceiling260", new Vector3(9.37f, 2.60f, 99.00f), new Vector3(3.75f, 0.08f, 4.75f), fibroCeiling, solid: false);
            Box(roomVisuals.transform, "Room404_BulbCord", new Vector3(9.37f, 2.42f, 99.00f), new Vector3(0.02f, 0.32f, 0.02f), ironBarMat, solid: false);
            GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "Room404_BareBulb40W";
            bulb.transform.SetParent(roomVisuals.transform, false);
            bulb.transform.position = new Vector3(9.37f, 2.24f, 99.00f);
            bulb.transform.localScale = new Vector3(0.10f, 0.13f, 0.10f);
            UnityEngine.Object.DestroyImmediate(bulb.GetComponent<Collider>());
            bulb.GetComponent<Renderer>().sharedMaterial = bulbMat;

            // Narrow wooden plank bed (NE corner: 1.95m x 1.05m x 0.48m) + thin reed mat -> leaves 1.50m West aisle & 2.67m Center aisle!
            SetPosScale(zone4, "Prop_404_Bed", new Vector3(10.10f, 0.24f, 100.68f), new Vector3(1.95f, 0.48f, 1.05f), woodBedMat);
            Box(roomVisuals.transform, "Room404_BedReedMat", new Vector3(10.10f, 0.49f, 100.68f), new Vector3(1.88f, 0.025f, 0.98f), reedMat, solid: false);

            // Small scratched wooden study desk (SE corner: 1.20m x 0.68m x 0.74m)
            SetPosScale(zone4, "Prop_404_Table", new Vector3(10.45f, 0.37f, 97.14f), new Vector3(1.20f, 0.74f, 0.68f), woodBedMat);

            // Desktop items (distinct non-overlapping colliders!)
            SetPosScale(zone4, "Relic_404_Letter", new Vector3(10.22f, 0.77f, 97.22f), new Vector3(0.30f, 0.06f, 0.36f));
            SetPosScale(zone4, "Prop_404_MuoiVungJar", new Vector3(10.84f, 0.86f, 97.06f), new Vector3(0.20f, 0.24f, 0.20f));
            SetPosScale(zone4, "Prop_404_BackpackNoodle", new Vector3(9.96f, 0.80f, 96.96f), new Vector3(0.26f, 0.12f, 0.22f));

            // Usables & Relics around room perimeter (walkable center stays 100% open!)
            SetPosScale(zone4, "Use_CoilStove", new Vector3(8.35f, 0.14f, 96.96f), new Vector3(0.34f, 0.22f, 0.34f));
            Transform breakerDecal = zone4.Find("Use_CoilStove/Decal_GiayCauDao404");
            if (breakerDecal != null)
            {
                breakerDecal.position = new Vector3(8.35f, 0.88f, 96.77f);
                breakerDecal.eulerAngles = new Vector3(0f, 180f, 0f);
                breakerDecal.localScale = new Vector3(0.85f, 1.15f, 1f);
            }
            SetPosScale(zone4, "Relic_BreakerNote", new Vector3(8.35f, 1.26f, 96.78f), new Vector3(0.34f, 0.42f, 0.08f));
            SetPosScale(zone4, "Relic_MathTest", new Vector3(8.02f, 0.06f, 99.95f), new Vector3(0.32f, 0.10f, 0.34f));
            SetPosScale(zone4, "Use_FanCoc", new Vector3(8.12f, 0.22f, 100.88f), new Vector3(0.32f, 0.36f, 0.32f));
            SetPosScale(zone4, "Use_Money10k", new Vector3(9.34f, 0.06f, 100.08f), new Vector3(0.28f, 0.10f, 0.22f));

            // 8 Trash items spaced >= 0.55m apart so every single [E] raycast hits cleanly
            SetPosScale(zone4, "Trash_1_Noodle", new Vector3(9.05f, 0.10f, 97.12f), new Vector3(0.32f, 0.18f, 0.32f));
            SetPosScale(zone4, "Trash_2_Socks", new Vector3(8.82f, 0.12f, 100.82f), new Vector3(0.26f, 0.22f, 0.26f));
            SetPosScale(zone4, "Trash_3_Outline", new Vector3(7.96f, 0.10f, 97.62f), new Vector3(0.34f, 0.18f, 0.34f));
            SetPosScale(zone4, "Trash_4_Web", new Vector3(7.86f, 2.28f, 101.08f), new Vector3(0.40f, 0.38f, 0.40f));
            SetPosScale(zone4, "Trash_5_Bottle", new Vector3(10.86f, 0.16f, 97.86f), new Vector3(0.24f, 0.32f, 0.24f));
            SetPosScale(zone4, "Trash_6_Candy", new Vector3(9.62f, 0.06f, 98.76f), new Vector3(0.28f, 0.12f, 0.28f));
            SetPosScale(zone4, "Trash_7_Bowl", new Vector3(10.74f, 0.12f, 99.58f), new Vector3(0.30f, 0.20f, 0.30f));

            // Cockroach + RoachFleeBehaviour local coordinates inside the 3.5x4.5m room!
            Transform roachTf = zone4.Find("Trash_8_Roach");
            if (roachTf != null)
            {
                Vector3 rInit = new Vector3(9.92f, 0.08f, 98.28f);
                Vector3 rTry1 = new Vector3(8.62f, 0.08f, 97.92f);
                Vector3 rTry2 = new Vector3(8.58f, 0.08f, 100.12f);
                Vector3 rSettle = new Vector3(10.25f, 0.05f, 100.12f);

                roachTf.localPosition = rInit;
                roachTf.localScale = new Vector3(0.26f, 0.10f, 0.34f);

                var flee = roachTf.GetComponent<RoachFleeBehaviour>();
                if (flee != null)
                {
                    var fSo = new SerializedObject(flee);
                    fSo.FindProperty("initialPos").vector3Value = rInit;
                    fSo.FindProperty("try1Pos").vector3Value = rTry1;
                    fSo.FindProperty("try2Pos").vector3Value = rTry2;
                    fSo.FindProperty("settledPos").vector3Value = rSettle;
                    fSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        // ========================================================================================================
        // ATMOSPHERIC SODIUM-YELLOW NIGHT STREETLAMPS & ROOM 404 NIGHT BULB (AUTO-TOGGLED WITH NIGHT ATMOSPHERE)
        // ========================================================================================================

        private static void SetupSodiumNightStreetlamps(Transform world)
        {
            Transform mainNightLamp = world.Find("Zone1_Ngo199/NightStreetLamp_Light");
            if (mainNightLamp == null) return;

            // Remove old child lamps for idempotency
            var oldChildren = new List<GameObject>();
            for (int i = 0; i < mainNightLamp.childCount; i++)
            {
                oldChildren.Add(mainNightLamp.GetChild(i).gameObject);
            }
            foreach (GameObject c in oldChildren) UnityEngine.Object.DestroyImmediate(c);

            // Tune primary night streetlamp to authentic Hanoi 2004 sodium amber (#FFA428)
            var mainLight = mainNightLamp.GetComponent<Light>();
            if (mainLight != null)
            {
                mainLight.color = new Color(1f, 0.66f, 0.18f, 1f);
                mainLight.intensity = 5.5f;
                mainLight.range = 14f;
            }

            // Spawn child sodium streetlamps along Ngõ 199, V-NÉT booth, Courtyard & Room 404 weak 40W bulb!
            (string Name, Vector3 WorldPos, Color Col, float Intensity, float Range)[] extraLamps =
            {
                ("ExtraNightLamp_DauNgo_BaBa", new Vector3(-2.6f, 3.8f, 20.5f), new Color(1f, 0.65f, 0.18f), 4.8f, 13f),
                ("ExtraNightLamp_GiuaNgo_CoTu", new Vector3(2.4f, 3.8f, 44.5f), new Color(1f, 0.65f, 0.18f), 4.5f, 13f),
                ("ExtraNightLamp_BotVNet_InnerBulb", new Vector3(1.82f, 2.22f, 64.5f), new Color(1f, 0.80f, 0.38f), 3.6f, 6.5f),
                ("ExtraNightLamp_SanTapThe", new Vector3(-2.5f, 3.4f, 96.0f), new Color(1f, 0.68f, 0.22f), 3.4f, 12f),
                ("ExtraNightLamp_BeNuocPhich", new Vector3(3.4f, 2.8f, 106.8f), new Color(1f, 0.68f, 0.22f), 3.0f, 8.5f),
                ("ExtraNightLamp_Room404_40W", new Vector3(9.37f, 2.18f, 99.00f), new Color(1f, 0.76f, 0.36f), 2.4f, 5.8f)
            };

            foreach (var l in extraLamps)
            {
                GameObject go = new GameObject(l.Name);
                go.transform.SetParent(mainNightLamp, false);
                go.transform.position = l.WorldPos;
                var lt = go.AddComponent<Light>();
                lt.type = LightType.Point;
                lt.color = l.Col;
                lt.intensity = l.Intensity;
                lt.range = l.Range;
                lt.shadows = LightShadows.None;
            }

            // Keep NightStreetLamp_Light inactive in saved Daytime scene (T26SceneAndMenuVerifier invariant!)
            mainNightLamp.gameObject.SetActive(false);
        }

        // ========================================================================================================
        // BUILT-IN INVARIANT VERIFIER
        // ========================================================================================================

        private static void VerifyTempMapInvariants(Transform world)
        {
            Transform gateZone = world.Find("Zone1_Ngo199/Zone_Gate_XomTro");
            Transform gateBlocker = world.Find("Zone1_Ngo199/Blocker_XomTroGate");
            if (gateZone == null || gateBlocker == null || gateZone.position.z >= gateBlocker.position.z)
                throw new Exception("Gate invariant broken: Zone_Gate_XomTro must be strictly in front of Blocker_XomTroGate!");

            Transform door404 = world.Find("Zone2_SanXomTro/Blocker_Door404");
            Transform daCap = world.Find("DynamicEncounters_Root/Enc_4_DaCap_Cua404");
            Transform baSau = world.Find("Zone2_SanXomTro/NPC_BaSau");
            if (door404 != null && daCap != null)
            {
                float d = Vector2.Distance(new Vector2(door404.position.x, door404.position.z), new Vector2(daCap.position.x, daCap.position.z));
                if (d < 3.4f) throw new Exception($"Enc_4_DaCap_Cua404 too close to Door 404 ({d:F2}m < 3.4m)!");
            }
            if (door404 != null && baSau != null)
            {
                float d = Vector2.Distance(new Vector2(door404.position.x, door404.position.z), new Vector2(baSau.position.x, baSau.position.z));
                if (d < 3.4f) throw new Exception($"NPC_BaSau too close to Door 404 ({d:F2}m < 3.4m)!");
            }

            Transform muaQuat = world.Find("DynamicEncounters_Root/Enc_3_Livestream_SanXomTro");
            if (muaQuat != null && muaQuat.gameObject.activeSelf)
                throw new Exception("Múa Quạt must remain hidden in demo!");
        }

        // ========================================================================================================
        // SMALL SCENE HELPERS
        // ========================================================================================================

        private static Material Mat(string key, Color32 col) => TempCharacterAndPropStyler.GetMat(key, col);

        private static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool solid, bool hideMesh = false)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            var r = go.GetComponent<Renderer>();
            if (hideMesh && r != null) r.enabled = false;
            else if (mat != null && r != null) r.sharedMaterial = mat;
            return go;
        }

        private static void RenameChildIfFound(Transform parent, string oldName, string newName)
        {
            Transform t = parent.Find(oldName);
            if (t != null) t.name = newName;
        }

        private static void SetWtiDisplayName(Transform t, string newDisplayName)
        {
            var wti = t != null ? t.GetComponent<WorldTriggerInteractable>() : null;
            if (wti == null) return;
            var so = new SerializedObject(wti);
            so.FindProperty("displayName").stringValue = newDisplayName;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTmpText(Transform t, string text)
        {
            var tmp = t != null ? t.GetComponent<TMP_Text>() : null;
            if (tmp != null) tmp.text = text;
        }

        private static void BindQuadTex(Transform quad, Texture2D tex)
        {
            if (quad == null || tex == null) return;
            var r = quad.GetComponent<Renderer>();
            if (r == null || r.sharedMaterial == null) return;
            if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", tex);
            if (r.sharedMaterial.HasProperty("_MainTex")) r.sharedMaterial.SetTexture("_MainTex", tex);
            EditorUtility.SetDirty(r.sharedMaterial);
        }

        private static void SetPos(Transform parent, string childName, Vector3 worldPos)
        {
            Transform t = parent != null ? parent.Find(childName) : null;
            if (t != null) t.position = worldPos;
        }

        private static void SetPosScale(Transform parent, string childName, Vector3 worldPos, Vector3 localScale, Material mat = null)
        {
            Transform t = parent != null ? parent.Find(childName) : null;
            if (t == null) return;
            t.position = worldPos;
            t.localScale = localScale;
            if (mat != null)
            {
                var r = t.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = mat;
            }
        }

        private static void PositionSign(Transform world, string relPath, Vector3 worldPos, float yaw)
        {
            Transform t = world.Find(relPath);
            if (t == null) return;
            t.position = worldPos;
            t.eulerAngles = new Vector3(0f, yaw, 0f);
        }

        private static void RebindCitizenWaypoints(Transform npc, GameStateHost host, Transform playerTf, Vector3[] points, float speed)
        {
            if (npc == null) return;
            npc.position = points[0];
            var routine = npc.GetComponent<AmbientNpcRoutine>();
            var rig = npc.GetComponentInChildren<ArticulatedCharacterRig>(true);
            if (routine == null || rig == null) return;

            var poses = new DailyActivityPose[points.Length];
            var dwells = new float[points.Length];
            var yaws = new float[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                poses[i] = npc.name == "NPC_BaSau" ? DailyActivityPose.SweepingYard : DailyActivityPose.IdleBreathing;
                dwells[i] = 3.0f;
                yaws[i] = float.NaN;
            }
            routine.ConfigureRoutine(host, playerTf, rig, points, poses, dwells, yaws, speed, pingPong: true, facePlayer: true);
        }

        private static Transform FindSub(Transform root, string exactName)
        {
            if (root == null) return null;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == exactName) return t;
            }
            return null;
        }
    }
}
