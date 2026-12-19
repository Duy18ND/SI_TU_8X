using System;
using System.Collections.Generic;
using System.IO;
using SiTu8X.Interaction;
using SiTu8X.LivingWorld;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// TM6 & TM7 Helper Builder:
    /// 1) Restyles all existing characters in Ngo199.unity in-place (keeping Visual_* / MeshySlot_* placeholders, colliders & scripts)
    ///    with distinct heights (1.22m..1.74m), builds (skinny/stocky/round-belly), outfits & signature props per MODEL_PROMPTS.md §2-3.
    /// 2) Spawns Tí (Bùi Văn Tiến) & Chú Tám, and hides Múa Quạt (Enc_3_Livestream_SanXomTro) from the demo.
    /// 3) Builds Chú Tám's Pawnshop Interior (glass counter, abacus, shelves of radios/fans, Tí's pawned Hòa Bình bicycle).
    /// 4) Builds standalone Hồi 3 scene Assets/Scenes/LoThayChin_Temp.unity (not added to EditorBuildSettings).
    /// </summary>
    public static class TempCharacterAndPropStyler
    {
        public const string LoScenePath = "Assets/Scenes/LoThayChin_Temp.unity";
        private const string MatFolder = "Assets/Materials/TempNghiaTan2004";
        private const string FontBoldPath = "Assets/Fonts/TMP/BeVietnamPro-Bold SDF.asset";

        private static readonly Dictionary<string, Material> MatCache = new Dictionary<string, Material>();

        public static void ClearCache() => MatCache.Clear();

        // ========================================================================================================
        // TM6: DISTINCT CHARACTERS, PROPORTIONS, PALETTES & SIGNATURE PROPS (MODEL_PROMPTS.md §2-3)
        // ========================================================================================================

        public static void RestyleAllCharactersAndHideMuaQuat(Transform world, Transform tempRoot)
        {
            EnsureMatDir();

            Transform zone1 = world.Find("Zone1_Ngo199");
            Transform zone2 = world.Find("Zone2_SanXomTro");
            Transform encRoot = world.Find("DynamicEncounters_Root");

            // 1. Bà Ba (1.50m, silver low bun, cream blouse + pale-blue trim, dark brown pants, woven Quạt Nan)
            Transform visBaBa = zone1?.Find("NPC_BaBa_TraDa/Visual_BaBa");
            if (visBaBa != null)
            {
                ApplyBodyScaleAndColors(visBaBa, heightMeters: 1.50f, widthScale: 0.92f,
                    shirt: new Color32(0xEA, 0xE3, 0xCF, 0xFF),
                    pants: new Color32(0x44, 0x32, 0x26, 0xFF),
                    hair: new Color32(0xB4, 0xB4, 0xBA, 0xFF));
                Transform torso = FindSub(visBaBa, "TorsoPivot");
                Transform armR = FindSub(visBaBa, "RightArmPivot");
                ClearTempAcc(visBaBa);
                if (torso != null)
                {
                    AddAccBox(torso, "Acc_BlueCollarTrim", new Vector3(0f, 0.52f, 0.02f), new Vector3(0.24f, 0.06f, 0.25f),
                        new Color32(0x9A, 0xBD, 0xD4, 0xFF));
                }
                if (armR != null)
                {
                    GameObject fan = AddAccCylinder(armR, "Acc_QuatNan", new Vector3(0.02f, -0.44f, 0.14f),
                        new Vector3(0.26f, 0.012f, 0.28f), new Color32(0xD8, 0xBF, 0x84, 0xFF));
                    fan.transform.localEulerAngles = new Vector3(75f, 15f, 20f);
                }
            }

            // 2. Bà Sáu (1.54m, short permed black hair, burgundy floral pajamas, cream slippers, Chùm Chìa Khóa at hip)
            Transform visBaSau = zone2?.Find("NPC_BaSau/Visual_BaSau");
            if (visBaSau != null)
            {
                ApplyBodyScaleAndColors(visBaSau, heightMeters: 1.54f, widthScale: 1.00f,
                    shirt: new Color32(0x7A, 0x2E, 0x3E, 0xFF),
                    pants: new Color32(0x74, 0x2A, 0x3A, 0xFF),
                    hair: new Color32(0x24, 0x20, 0x24, 0xFF),
                    shoes: new Color32(0xE4, 0xDC, 0xC2, 0xFF));
                ClearTempAcc(visBaSau);
                Transform torso = FindSub(visBaSau, "TorsoPivot");
                Transform head = FindSub(visBaSau, "HeadPivot");
                if (head != null)
                {
                    // Curly perm volume puffs
                    AddAccSphere(head, "Acc_PermCurlL", new Vector3(-0.11f, 0.18f, -0.02f), new Vector3(0.11f, 0.14f, 0.16f),
                        new Color32(0x24, 0x20, 0x24, 0xFF));
                    AddAccSphere(head, "Acc_PermCurlR", new Vector3(0.11f, 0.18f, -0.02f), new Vector3(0.11f, 0.14f, 0.16f),
                        new Color32(0x24, 0x20, 0x24, 0xFF));
                }
                if (torso != null)
                {
                    // Ochre floral dots + shiny hip key-ring ("Chùm chìa khóa chủ trọ")
                    AddAccBox(torso, "Acc_FloralPattern1", new Vector3(-0.09f, 0.34f, 0.125f), new Vector3(0.06f, 0.06f, 0.01f),
                        new Color32(0xDC, 0xAA, 0x4E, 0xFF));
                    AddAccBox(torso, "Acc_FloralPattern2", new Vector3(0.08f, 0.20f, 0.125f), new Vector3(0.06f, 0.06f, 0.01f),
                        new Color32(0xDC, 0xAA, 0x4E, 0xFF));
                    AddAccCylinder(torso, "Acc_KeyRing", new Vector3(0.22f, 0.03f, 0.06f), new Vector3(0.09f, 0.015f, 0.09f),
                        new Color32(0xD8, 0xC4, 0x62, 0xFF));
                    AddAccBox(torso, "Acc_KeysBundle", new Vector3(0.23f, -0.05f, 0.06f), new Vector3(0.04f, 0.11f, 0.06f),
                        new Color32(0xC8, 0xCC, 0xD0, 0xFF));
                }
            }

            // 3. Cô Tư (1.56m, sage green shirt, faded red apron, navy pants, blue slippers, Muôi Múc Canh)
            Transform visCoTu = zone1?.Find("NPC_CoTu_QuanCom/Visual_CoTu");
            if (visCoTu != null)
            {
                ApplyBodyScaleAndColors(visCoTu, heightMeters: 1.56f, widthScale: 0.96f,
                    shirt: new Color32(0x98, 0xB2, 0x94, 0xFF),
                    pants: new Color32(0x22, 0x2E, 0x44, 0xFF),
                    hair: new Color32(0x1E, 0x1C, 0x20, 0xFF),
                    shoes: new Color32(0x2E, 0x60, 0x9E, 0xFF));
                ClearTempAcc(visCoTu);
                Transform armR = FindSub(visCoTu, "RightArmPivot");
                if (armR != null)
                {
                    GameObject ladle = AddAccBox(armR, "Acc_MuoiCanhHandle", new Vector3(0f, -0.44f, 0.14f),
                        new Vector3(0.025f, 0.28f, 0.025f), new Color32(0xC8, 0xCE, 0xD4, 0xFF));
                    ladle.transform.localEulerAngles = new Vector3(65f, 0f, 0f);
                    AddAccSphere(ladle.transform, "LadleBowl", new Vector3(0f, -0.15f, 0.02f),
                        new Vector3(0.09f, 0.05f, 0.09f), new Color32(0xC8, 0xCE, 0xD4, 0xFF));
                }
            }

            // 4. Tuấn (1.68m, striped navy/cream t-shirt, light-blue jeans), Linh (1.57m, red hair clip, pale yellow), Hải (1.70m, olive jacket)
            Transform stageDrama = zone1?.Find("Prop_Drama_HaiQuayXe/Vignette_HaiQuayXe_3D");
            if (stageDrama != null)
            {
                Transform visTuan = stageDrama.Find("Actor_Tuan/Vis");
                if (visTuan != null)
                {
                    ApplyBodyScaleAndColors(visTuan, 1.68f, 0.95f,
                        new Color32(0x2A, 0x42, 0x66, 0xFF), new Color32(0x6C, 0x92, 0xB4, 0xFF), new Color32(0x1C, 0x1A, 0x1E, 0xFF));
                    ClearTempAcc(visTuan);
                    Transform tTorso = FindSub(visTuan, "TorsoPivot");
                    if (tTorso != null)
                    {
                        AddAccBox(tTorso, "Acc_CreamStripe1", new Vector3(0f, 0.38f, 0f), new Vector3(0.43f, 0.06f, 0.25f),
                            new Color32(0xEC, 0xE6, 0xD4, 0xFF));
                        AddAccBox(tTorso, "Acc_CreamStripe2", new Vector3(0f, 0.20f, 0f), new Vector3(0.43f, 0.06f, 0.25f),
                            new Color32(0xEC, 0xE6, 0xD4, 0xFF));
                    }
                }

                Transform visLinh = stageDrama.Find("Actor_Linh/Vis");
                if (visLinh != null)
                {
                    ApplyBodyScaleAndColors(visLinh, 1.57f, 0.88f,
                        new Color32(0xF0, 0xE2, 0x96, 0xFF), new Color32(0x32, 0x54, 0x82, 0xFF),
                        new Color32(0x1C, 0x1A, 0x1E, 0xFF), new Color32(0xEE, 0xEC, 0xE6, 0xFF));
                    ClearTempAcc(visLinh);
                    Transform lHead = FindSub(visLinh, "HeadPivot");
                    if (lHead != null)
                    {
                        AddAccBox(lHead, "Acc_RedHairClip", new Vector3(0.11f, 0.21f, 0.03f), new Vector3(0.04f, 0.03f, 0.07f),
                            new Color32(0xD8, 0x2E, 0x2E, 0xFF));
                    }
                }

                Transform visHai = stageDrama.Find("Hai_HondaDream/Rider/Vis");
                if (visHai != null)
                {
                    ApplyBodyScaleAndColors(visHai, 1.70f, 0.99f,
                        new Color32(0x5E, 0x68, 0x48, 0xFF), new Color32(0x32, 0x34, 0x3A, 0xFF),
                        new Color32(0x1A, 0x1A, 0x1E, 0xFF), new Color32(0xEC, 0xEA, 0xE0, 0xFF));
                    ClearTempAcc(visHai);
                    Transform hTorso = FindSub(visHai, "TorsoPivot");
                    if (hTorso != null)
                    {
                        AddAccBox(hTorso, "Acc_InnerWhiteTee", new Vector3(0f, 0.28f, 0.125f), new Vector3(0.14f, 0.50f, 0.02f),
                            new Color32(0xF2, 0xF0, 0xEA, 0xFF));
                    }
                }
            }

            // 5. Meme / Idol Cast + HIDE MÚA QUẠT FROM DEMO (F1 & TM6)
            if (encRoot != null)
            {
                // Anh Cả Đạo Lý (1.72m, stocky, hibiscus floral shirt over white undershirt, oversized gold chain, white pants)
                Transform visAnhCa = encRoot.Find("Enc_1_GiangHo_CoTu/NPC_ThayHuan/Visual_Human");
                if (visAnhCa != null)
                {
                    ApplyBodyScaleAndColors(visAnhCa, 1.72f, 1.12f,
                        new Color32(0xC8, 0x3E, 0x2E, 0xFF), new Color32(0xEE, 0xEC, 0xE4, 0xFF),
                        new Color32(0x1E, 0x1C, 0x20, 0xFF), new Color32(0x5E, 0x3A, 0x22, 0xFF));
                    ClearTempAcc(visAnhCa);
                    Transform torso = FindSub(visAnhCa, "TorsoPivot");
                    if (torso != null)
                    {
                        AddAccBox(torso, "Acc_WhiteUndershirt", new Vector3(0f, 0.28f, 0.124f), new Vector3(0.14f, 0.50f, 0.02f),
                            new Color32(0xF5, 0xF4, 0xEE, 0xFF));
                        AddAccBox(torso, "Acc_BigGoldChain", new Vector3(0f, 0.42f, 0.135f), new Vector3(0.24f, 0.12f, 0.03f),
                            new Color32(0xEE, 0xC2, 0x38, 0xFF));
                        AddAccBox(torso, "Acc_HibiscusFlowerL", new Vector3(-0.13f, 0.32f, 0.126f), new Vector3(0.07f, 0.07f, 0.01f),
                            new Color32(0xF4, 0xD2, 0x48, 0xFF));
                        AddAccBox(torso, "Acc_HibiscusFlowerR", new Vector3(0.13f, 0.18f, 0.126f), new Vector3(0.07f, 0.07f, 0.01f),
                            new Color32(0xF4, 0xD2, 0x48, 0xFF));
                    }
                }

                // Đàn Em (1.64m, skinny, bowl-cut hair, big ears, oversized black shirt, baggy grey pants, mismatched flip-flops)
                Transform visDanEm = encRoot.Find("Enc_1_GiangHo_CoTu/NPC_TruongCon/Visual_Human");
                if (visDanEm != null)
                {
                    ApplyBodyScaleAndColors(visDanEm, 1.64f, 0.82f,
                        new Color32(0x22, 0x22, 0x26, 0xFF), new Color32(0x6E, 0x72, 0x78, 0xFF),
                        new Color32(0x18, 0x18, 0x1C, 0xFF), new Color32(0xD4, 0x38, 0x32, 0xFF));
                    ClearTempAcc(visDanEm);
                    Transform shoeR = FindSub(visDanEm, "ShoeR");
                    if (shoeR != null) SetMat(shoeR, GetMat("MismatchBlueShoe", new Color32(0x28, 0x62, 0xB4, 0xFF)));
                    Transform head = FindSub(visDanEm, "HeadPivot");
                    if (head != null)
                    {
                        AddAccSphere(head, "Acc_BigEarL", new Vector3(-0.135f, 0.14f, 0f), new Vector3(0.05f, 0.08f, 0.04f),
                            new Color32(0xE0, 0xB1, 0x8A, 0xFF));
                        AddAccSphere(head, "Acc_BigEarR", new Vector3(0.135f, 0.14f, 0f), new Vector3(0.05f, 0.08f, 0.04f),
                            new Color32(0xE0, 0xB1, 0x8A, 0xFF));
                    }
                }

                // Chiến Thần Review (1.69m, frosted spiky hair, glasses, beige utility vest over orange polo, camera around neck)
                Transform visRev = encRoot.Find("Enc_2_Reviewer_BaBa/NPC_IdolTopTop/Visual_Human");
                if (visRev != null)
                {
                    ApplyBodyScaleAndColors(visRev, 1.69f, 0.96f,
                        new Color32(0xDF, 0x78, 0x2C, 0xFF), new Color32(0x5E, 0x5A, 0x4A, 0xFF),
                        new Color32(0x56, 0x48, 0x38, 0xFF));
                    ClearTempAcc(visRev);
                    Transform torso = FindSub(visRev, "TorsoPivot");
                    Transform head = FindSub(visRev, "HeadPivot");
                    if (torso != null)
                    {
                        AddAccBox(torso, "Acc_UtilityVestL", new Vector3(-0.12f, 0.28f, 0.02f), new Vector3(0.18f, 0.50f, 0.26f),
                            new Color32(0xC8, 0xBC, 0x9E, 0xFF));
                        AddAccBox(torso, "Acc_UtilityVestR", new Vector3(0.12f, 0.28f, 0.02f), new Vector3(0.18f, 0.50f, 0.26f),
                            new Color32(0xC8, 0xBC, 0x9E, 0xFF));
                        AddAccBox(torso, "Acc_CompactCamera", new Vector3(0f, 0.30f, 0.16f), new Vector3(0.13f, 0.09f, 0.07f),
                            new Color32(0x32, 0x34, 0x3A, 0xFF));
                    }
                    if (head != null)
                    {
                        AddAccBox(head, "Acc_RectGlasses", new Vector3(0f, 0.16f, 0.125f), new Vector3(0.19f, 0.04f, 0.02f),
                            new Color32(0x1C, 0x1E, 0x22, 0xFF));
                    }
                }

                // Chủ Tịch Đa Cấp (1.68m, navy suit jacket 3 sizes too big, crooked bright red tie, worn plastic sandals)
                Transform visChuTich = encRoot.Find("Enc_4_DaCap_Cua404/NPC_ChuTichAo/Visual_Human");
                if (visChuTich != null)
                {
                    ApplyBodyScaleAndColors(visChuTich, 1.68f, 0.95f,
                        new Color32(0x1E, 0x28, 0x42, 0xFF), new Color32(0x1E, 0x28, 0x42, 0xFF),
                        new Color32(0x14, 0x14, 0x18, 0xFF), new Color32(0x8E, 0x6E, 0x4A, 0xFF));
                    ClearTempAcc(visChuTich);
                    Transform torso = FindSub(visChuTich, "TorsoPivot");
                    if (torso != null)
                    {
                        // Oversized boxy suit shoulders & jacket flaps + crooked red tie + briefcase
                        AddAccBox(torso, "Acc_OversizedSuitShoulders", new Vector3(0f, 0.27f, 0f), new Vector3(0.56f, 0.58f, 0.30f),
                            new Color32(0x1E, 0x28, 0x42, 0xFF));
                        AddAccBox(torso, "Acc_WhiteShirtV", new Vector3(0f, 0.42f, 0.155f), new Vector3(0.14f, 0.22f, 0.01f),
                            new Color32(0xF2, 0xF0, 0xEA, 0xFF));
                        GameObject tie = AddAccBox(torso, "Acc_CrookedRedTie", new Vector3(0.02f, 0.30f, 0.162f),
                            new Vector3(0.055f, 0.32f, 0.015f), new Color32(0xD4, 0x26, 0x26, 0xFF));
                        tie.transform.localEulerAngles = new Vector3(0f, 0f, 11f);
                    }
                }

                // Anh Phòng 402 (1.70m, wild hair, round glasses, cloth forehead headband, faded green tank top, striped shorts, bare feet)
                Transform vis402 = encRoot.Find("Enc_5_Wibu_SanDem/NPC_PhapSuWibu/Visual_Human");
                if (vis402 != null)
                {
                    ApplyBodyScaleAndColors(vis402, 1.70f, 0.92f,
                        new Color32(0x6E, 0x92, 0x72, 0xFF), new Color32(0x46, 0x5E, 0x7A, 0xFF),
                        new Color32(0x1A, 0x18, 0x1C, 0xFF), new Color32(0xE0, 0xB1, 0x8A, 0xFF)); // Bare feet!
                    ClearTempAcc(vis402);
                    Transform head = FindSub(vis402, "HeadPivot");
                    if (head != null)
                    {
                        AddAccBox(head, "Acc_ForeheadClothBand", new Vector3(0f, 0.21f, 0.01f), new Vector3(0.265f, 0.045f, 0.265f),
                            new Color32(0xEC, 0xE8, 0xDC, 0xFF));
                        AddAccBox(head, "Acc_RoundGlasses", new Vector3(0f, 0.15f, 0.125f), new Vector3(0.18f, 0.05f, 0.02f),
                            new Color32(0x20, 0x20, 0x24, 0xFF));
                    }
                }

                // Hide Múa Quạt from Demo (F1 & TM6)
                Transform muaQuat = encRoot.Find("Enc_3_Livestream_SanXomTro");
                if (muaQuat != null) muaQuat.gameObject.SetActive(false);

                var director = UnityEngine.Object.FindAnyObjectByType<DynamicEncounterDirector>();
                if (director != null)
                {
                    var dSo = new SerializedObject(director);
                    var liveProp = dSo.FindProperty("livestreamRoot");
                    if (liveProp != null)
                    {
                        liveProp.objectReferenceValue = null;
                        dSo.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }

            // 6. Spawn Hồi 3-4 Reference Actor Tí (Bùi Văn Tiến — 1.66m, skinny, dark eye circles, washed grey-blue tee, khaki pants)
            //    Kept inactive under TempMap_Root/Hoi34_Actors_Preview during Day 1 demo gameplay, ready for Hồi 3-4 & lineup screenshot!
            GameObject previewActors = new GameObject("Hoi34_Actors_Preview");
            previewActors.transform.SetParent(tempRoot, false);
            GameObject tiPreview = BuildStandaloneDistinctCharacter(
                previewActors.transform, "NPC_Ti_BuiVanTien", "Visual_Ti",
                heightMeters: 1.66f, widthScale: 0.81f,
                shirt: new Color32(0x7A, 0x8D, 0x9E, 0xFF),
                pants: new Color32(0x8A, 0x7B, 0x62, 0xFF),
                hair: new Color32(0x1C, 0x1A, 0x1E, 0xFF),
                shoes: new Color32(0x36, 0x46, 0x58, 0xFF),
                pose: DailyActivityPose.IdleBreathing);
            AddTiSignatureDetails(tiPreview.transform.Find("Visual_Ti"));
            previewActors.SetActive(false);
        }

        // ========================================================================================================
        // TM7 PART A: CHÚ TÁM PAWNSHOP INTERIOR (TIỆM CẦM ĐỒ CHÚ TÁM + XE ĐẠP HÒA BÌNH CỦA TÍ)
        // ========================================================================================================

        public static GameObject BuildChuTamPawnshopInterior(Transform tempRoot, Transform propShopChuTam)
        {
            EnsureMatDir();

            // Place Prop_Shop_ChuTam cleanly along narrowed West alley wall (x = -2.45, z = 72.0) as an iron-grille storefront window
            // so players can see straight into Chú Tám's dimly lit pawnshop while keeping TRG_CHUTAM BoxCollider intact!
            if (propShopChuTam != null)
            {
                propShopChuTam.position = new Vector3(-2.45f, 1.30f, 72.00f);
                propShopChuTam.localScale = new Vector3(0.30f, 2.60f, 2.50f);
                var mr = propShopChuTam.GetComponent<MeshRenderer>();
                if (mr != null) mr.enabled = false; // Invisible interaction collider over iron grille window!

                Transform signBoard = propShopChuTam.Find("Board_CamDoChuTam");
                if (signBoard != null)
                {
                    signBoard.position = new Vector3(-2.26f, 2.85f, 72.00f);
                    signBoard.eulerAngles = new Vector3(0f, -90f, 0f);
                    signBoard.localScale = new Vector3(0.84f, 0.36f, 1f);
                }
            }

            GameObject shop = new GameObject("ChuTam_Pawnshop_Interior");
            shop.transform.SetParent(tempRoot, false);
            shop.transform.position = new Vector3(-4.55f, 0f, 72.00f);

            Material wallMat = GetMat("PawnWallCream", new Color32(0xC6, 0xB6, 0x94, 0xFF));
            Material floorMat = GetMat("PawnTileFloor", new Color32(0x6E, 0x66, 0x5C, 0xFF));
            Material woodDark = GetMat("PawnWoodDark", new Color32(0x4E, 0x34, 0x20, 0xFF));
            Material glassMat = GetMat("PawnGlassTop", new Color32(0x98, 0xBC, 0xC6, 0xFF));
            Material ironMat = GetMat("PawnIronBars", new Color32(0x2C, 0x3A, 0x3E, 0xFF));
            Material greenBike = GetMat("PawnBikeHoaBinh", new Color32(0x28, 0x5E, 0x42, 0xFF));
            Material silverMat = GetMat("PawnSilverRadio", new Color32(0xB8, 0xBE, 0xC4, 0xFF));
            Material redTag = GetMat("PawnRedTicket", new Color32(0xD2, 0x32, 0x2C, 0xFF));
            Material fanGreen = GetMat("PawnFanCocGreen", new Color32(0x6E, 0x9E, 0x7A, 0xFF));

            // Room shell (4.2m deep x 4.4m long x 2.8m tall, opening East at local x = +2.10 -> world x = -2.45)
            CreateBox(shop.transform, "Pawn_Floor", new Vector3(0f, -0.10f, 0f), new Vector3(4.20f, 0.20f, 4.40f), floorMat, solid: true);
            CreateBox(shop.transform, "Pawn_Ceiling", new Vector3(0f, 2.82f, 0f), new Vector3(4.20f, 0.16f, 4.40f), wallMat, solid: false);
            CreateBox(shop.transform, "Pawn_WallBack", new Vector3(-2.05f, 1.40f, 0f), new Vector3(0.18f, 2.80f, 4.40f), wallMat, solid: true);
            CreateBox(shop.transform, "Pawn_WallNorth", new Vector3(0f, 1.40f, 2.15f), new Vector3(4.20f, 2.80f, 0.18f), wallMat, solid: true);
            CreateBox(shop.transform, "Pawn_WallSouth", new Vector3(0f, 1.40f, -2.15f), new Vector3(4.20f, 2.80f, 0.18f), wallMat, solid: true);

            // Front half-walls + iron security bars ("Quầy cầm đồ song sắt") at local x = +2.08 (world x = -2.47)
            CreateBox(shop.transform, "Pawn_FrontLowerWall", new Vector3(2.08f, 0.48f, 0f), new Vector3(0.14f, 0.96f, 2.60f), wallMat, solid: false);
            CreateBox(shop.transform, "Pawn_FrontSideL", new Vector3(2.08f, 1.40f, -1.72f), new Vector3(0.16f, 2.80f, 0.92f), wallMat, solid: false);
            CreateBox(shop.transform, "Pawn_FrontSideR", new Vector3(2.08f, 1.40f, 1.72f), new Vector3(0.16f, 2.80f, 0.92f), wallMat, solid: false);
            for (float bz = -1.10f; bz <= 1.12f; bz += 0.22f)
            {
                CreateBox(shop.transform, $"IronGrilleBar_{bz:F2}", new Vector3(2.08f, 1.72f, bz), new Vector3(0.035f, 1.50f, 0.035f), ironMat, solid: false);
            }

            // Glass-top wooden pawn counter + wooden Abacus ("Bàn tính gỗ") + watches/Casio calculators inside
            Transform counterSlot = new GameObject("MeshySlot_PawnCounter").transform;
            counterSlot.SetParent(shop.transform, false);
            counterSlot.localPosition = new Vector3(0.85f, 0f, -0.15f);
            CreateBox(counterSlot, "CounterBase", new Vector3(0f, 0.46f, 0f), new Vector3(0.72f, 0.92f, 1.95f), woodDark, solid: false);
            CreateBox(counterSlot, "CounterGlassTop", new Vector3(0f, 0.96f, 0f), new Vector3(0.74f, 0.08f, 1.98f), glassMat, solid: false);
            CreateBox(counterSlot, "WoodenAbacus", new Vector3(0.10f, 1.03f, 0.42f), new Vector3(0.24f, 0.04f, 0.38f),
                GetMat("AbacusGoldWood", new Color32(0x9E, 0x6A, 0x32, 0xFF)), solid: false);
            CreateBox(counterSlot, "PawnedCasioCalc", new Vector3(-0.08f, 0.93f, -0.30f), new Vector3(0.14f, 0.03f, 0.20f), ironMat, solid: false);
            CreateBox(counterSlot, "PawnedWatchesTray", new Vector3(0.05f, 0.93f, -0.68f), new Vector3(0.24f, 0.03f, 0.34f), redTag, solid: false);

            // Back wooden shelves stacked with pawned cassette radios & squat desk fans
            CreateBox(shop.transform, "BackShelf_1", new Vector3(-1.72f, 1.15f, -0.20f), new Vector3(0.44f, 0.06f, 2.80f), woodDark, solid: false);
            CreateBox(shop.transform, "BackShelf_2", new Vector3(-1.72f, 1.78f, -0.20f), new Vector3(0.44f, 0.06f, 2.80f), woodDark, solid: false);
            for (int r = 0; r < 3; r++)
            {
                float rz = -1.10f + r * 0.92f;
                CreateBox(shop.transform, $"PawnedRadio_{r}", new Vector3(-1.68f, 1.32f, rz), new Vector3(0.22f, 0.24f, 0.42f), silverMat, solid: false);
                CreateBox(shop.transform, $"PawnedFan_{r}", new Vector3(-1.68f, 1.98f, rz), new Vector3(0.24f, 0.32f, 0.24f), fanGreen, solid: false);
            }

            // Tí's pawned green Hòa Bình bicycle ("Xe đạp Hòa Bình. Tem trường cấp ba ở quê.") leaning in North-West corner!
            Transform tiBike = new GameObject("MeshySlot_XeDapHoaBinh_CuaTi").transform;
            tiBike.SetParent(shop.transform, false);
            tiBike.localPosition = new Vector3(-0.55f, 0f, 1.48f);
            tiBike.localEulerAngles = new Vector3(0f, 68f, 5f);
            CreateBox(tiBike, "TopTube", new Vector3(0f, 0.68f, 0.06f), new Vector3(0.045f, 0.045f, 0.56f), greenBike, solid: false);
            CreateBox(tiBike, "DownTube", new Vector3(0f, 0.50f, 0.16f), new Vector3(0.045f, 0.56f, 0.045f), greenBike, solid: false);
            CreateBox(tiBike, "Handlebar", new Vector3(0f, 0.88f, 0.40f), new Vector3(0.52f, 0.045f, 0.045f), silverMat, solid: false);
            CreateBox(tiBike, "RearRack", new Vector3(0f, 0.64f, -0.50f), new Vector3(0.16f, 0.04f, 0.38f), greenBike, solid: false);
            CreateBox(tiBike, "WheelF", new Vector3(0f, 0.31f, 0.54f), new Vector3(0.05f, 0.62f, 0.62f), ironMat, solid: false);
            CreateBox(tiBike, "WheelB", new Vector3(0f, 0.31f, -0.52f), new Vector3(0.05f, 0.62f, 0.62f), ironMat, solid: false);
            CreateBox(tiBike, "RedPawnTicket", new Vector3(0f, 0.80f, 0.42f), new Vector3(0.02f, 0.16f, 0.11f), redTag, solid: false);

            // Chú Tám (1.63m, round belly, thinning grey combed-back hair, reading glasses low on nose, white ribbed tank top)
            GameObject chuTam = BuildStandaloneDistinctCharacter(
                shop.transform, "NPC_ChuTam", "Visual_ChuTam",
                heightMeters: 1.63f, widthScale: 1.12f,
                shirt: new Color32(0xF0, 0xEE, 0xE6, 0xFF),
                pants: new Color32(0x58, 0x42, 0x2E, 0xFF),
                hair: new Color32(0x9A, 0x9A, 0x9E, 0xFF),
                shoes: new Color32(0x4E, 0x36, 0x24, 0xFF),
                pose: DailyActivityPose.ServingCounter);
            chuTam.transform.localPosition = new Vector3(0.12f, 0f, -0.10f);
            chuTam.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
            AddChuTamSignatureDetails(chuTam.transform.Find("Visual_ChuTam"));

            // Warm 40W tungsten shop light inside pawnshop so interior glows invitingly behind the iron bars
            GameObject bulbGo = new GameObject("Pawnshop_WarmBulbLight");
            bulbGo.transform.SetParent(shop.transform, false);
            bulbGo.transform.localPosition = new Vector3(0.25f, 2.45f, 0f);
            var pt = bulbGo.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = new Color(1f, 0.80f, 0.44f, 1f);
            pt.intensity = 2.6f;
            pt.range = 6.5f;
            pt.shadows = LightShadows.None;

            return shop;
        }

        // ========================================================================================================
        // TM7 PART B: SEPARATE HỒI 3 SCENE — ASSETS/SCENES/LOTHAYCHIN_TEMP.UNITY (NOT IN BUILD SETTINGS)
        // ========================================================================================================

        public static void BuildLoThayChinTempScene()
        {
            EnsureMatDir();

            Scene loScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Hazy 5:30 AM summer cram-school dawn atmosphere
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.72f, 0.66f, 0.54f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.50f, 0.40f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.27f, 0.22f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.88f, 0.80f, 0.64f, 1f);
            RenderSettings.fogStartDistance = 10f;
            RenderSettings.fogEndDistance = 42f;

            GameObject sunGo = new GameObject("DawnSun_LoThayChin");
            sunGo.transform.eulerAngles = new Vector3(22f, -48f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.88f, 0.66f, 1f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;

            // Main Camera positioned at Tùng's first-person eye level near back aisle looking toward blackboard & Tí's front bench
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.62f, -6.2f);
            camGo.transform.eulerAngles = new Vector3(5f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.90f, 0.82f, 0.66f, 1f);
            cam.fieldOfView = 62f;

            GameObject root = new GameObject("LoThayChin_Temp_Root");

            Material cementFloor = GetMat("LoCementFloor", new Color32(0x74, 0x70, 0x68, 0xFF));
            Material limeWall = GetMat("LoLimeWall", new Color32(0xDF, 0xCC, 0x98, 0xFF));
            Material tinRoof = GetMat("LoCorrugatedTin", new Color32(0x7E, 0x4E, 0x3E, 0xFF));
            Material steelTruss = GetMat("LoSteelTruss", new Color32(0x46, 0x4E, 0x54, 0xFF));
            Material benchWood = GetMat("LoBenchWood", new Color32(0x6E, 0x4A, 0x2C, 0xFF));
            Material boardGreen = GetMat("LoBlackboardGreen", new Color32(0x1E, 0x3B, 0x2C, 0xFF));
            Material fanCream = GetMat("LoCeilingFanCream", new Color32(0xE8, 0xE0, 0xCC, 0xFF));
            Material speakerGrey = GetMat("LoHornSpeakerGrey", new Color32(0x88, 0x8C, 0x90, 0xFF));

            // Long corrugated-tin cram hall (10m wide x 18m long, z = -9..+9)
            CreateBox(root.transform, "Hall_Floor", new Vector3(0f, -0.15f, 0f), new Vector3(10.4f, 0.30f, 18.6f), cementFloor, solid: true);
            CreateBox(root.transform, "Hall_FrontWall", new Vector3(0f, 1.95f, 9.1f), new Vector3(10.4f, 3.9f, 0.25f), limeWall, solid: true);
            CreateBox(root.transform, "Hall_BackWall", new Vector3(0f, 1.95f, -9.1f), new Vector3(10.4f, 3.9f, 0.25f), limeWall, solid: true);

            // Side walls with high ventilation gaps letting morning sunbeams slice into the hot hall
            CreateBox(root.transform, "Hall_LeftWallLower", new Vector3(-5.1f, 1.25f, 0f), new Vector3(0.25f, 2.5f, 18.6f), limeWall, solid: true);
            CreateBox(root.transform, "Hall_RightWallLower", new Vector3(5.1f, 1.25f, 0f), new Vector3(0.25f, 2.5f, 18.6f), limeWall, solid: true);
            for (float pz = -7.5f; pz <= 7.5f; pz += 3.0f)
            {
                CreateBox(root.transform, $"PillarL_{pz:F0}", new Vector3(-5.05f, 2.0f, pz), new Vector3(0.32f, 4.0f, 0.32f), limeWall, solid: false);
                CreateBox(root.transform, $"PillarR_{pz:F0}", new Vector3(5.05f, 2.0f, pz), new Vector3(0.32f, 4.0f, 0.32f), limeWall, solid: false);
                CreateBox(root.transform, $"RoofTruss_{pz:F0}", new Vector3(0f, 3.72f, pz), new Vector3(10.3f, 0.12f, 0.12f), steelTruss, solid: false);
            }

            // Gabled corrugated metal roof sheets ("Nhà mái tôn dài nóng như chảo lửa")
            GameObject roofL = CreateBox(root.transform, "RoofTin_LeftSlope", new Vector3(-2.65f, 4.10f, 0f), new Vector3(5.6f, 0.10f, 19.0f), tinRoof, solid: false);
            roofL.transform.localEulerAngles = new Vector3(0f, 0f, 10f);
            GameObject roofR = CreateBox(root.transform, "RoofTin_RightSlope", new Vector3(2.65f, 4.10f, 0f), new Vector3(5.6f, 0.10f, 19.0f), tinRoof, solid: false);
            roofR.transform.localEulerAngles = new Vector3(0f, 0f, -10f);

            // Wooden Podium + Wide Blackboard + Chalk Math Text + Rusty Horn Loudspeaker ("Loa phóng thanh sắt rè")
            CreateBox(root.transform, "TeacherPodium", new Vector3(0f, 0.14f, 7.85f), new Vector3(6.4f, 0.28f, 1.8f), cementFloor, solid: true);
            CreateBox(root.transform, "BlackboardFrame", new Vector3(0f, 1.95f, 8.94f), new Vector3(5.8f, 1.75f, 0.08f), benchWood, solid: false);
            CreateBox(root.transform, "BlackboardSurface", new Vector3(0f, 1.95f, 8.89f), new Vector3(5.55f, 1.55f, 0.04f), boardGreen, solid: false);
            CreateBox(root.transform, "TeacherLectern", new Vector3(-2.1f, 0.76f, 7.55f), new Vector3(0.65f, 1.05f, 0.55f), benchWood, solid: false);

            TMP_FontAsset fontBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldPath);
            GameObject chalkGo = new GameObject("ChalkMathText");
            chalkGo.transform.SetParent(root.transform, false);
            chalkGo.transform.position = new Vector3(0f, 2.02f, 8.84f);
            chalkGo.transform.eulerAngles = Vector3.zero; // TMP faces -Z (toward students) by default!
            var tmp = chalkGo.AddComponent<TextMeshPro>();
            if (fontBold != null) tmp.font = fontBold;
            tmp.fontSize = 2.8f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color32(0xF2, 0xF0, 0xE6, 0xEA);
            tmp.text = "LÒ LUYỆN THI THẦY CHÍN — KHỐI A\nChuyên đề: Phương trình lượng giác & Tích phân";

            // Rusty metal horn loudspeaker on top-right wall bracket
            Transform hornSlot = new GameObject("MeshySlot_HornLoudspeaker").transform;
            hornSlot.SetParent(root.transform, false);
            hornSlot.localPosition = new Vector3(3.65f, 3.05f, 8.55f);
            hornSlot.localEulerAngles = new Vector3(16f, -155f, 0f);
            CreateBox(hornSlot, "SpeakerDriver", new Vector3(0f, 0f, -0.14f), new Vector3(0.18f, 0.18f, 0.22f), steelTruss, solid: false);
            CreateBox(hornSlot, "SpeakerHornFlare", new Vector3(0f, 0f, 0.12f), new Vector3(0.42f, 0.34f, 0.32f), speakerGrey, solid: false);

            // 3 Dusty Cream 3-Blade Ceiling Fans ("3 quạt trần")
            float[] fanZ = { 4.2f, 0.0f, -4.2f };
            for (int f = 0; f < fanZ.Length; f++)
            {
                Transform fanSlot = new GameObject($"MeshySlot_CeilingFan_{f}").transform;
                fanSlot.SetParent(root.transform, false);
                fanSlot.localPosition = new Vector3(0f, 3.25f, fanZ[f]);
                CreateBox(fanSlot, "DownRod", new Vector3(0f, 0.38f, 0f), new Vector3(0.04f, 0.76f, 0.04f), fanCream, solid: false);
                CreateBox(fanSlot, "MotorHub", Vector3.zero, new Vector3(0.24f, 0.10f, 0.24f), fanCream, solid: false);
                for (int b = 0; b < 3; b++)
                {
                    GameObject blade = new GameObject($"Blade_{b}");
                    blade.transform.SetParent(fanSlot, false);
                    blade.transform.localEulerAngles = new Vector3(0f, b * 120f + f * 25f, 0f);
                    CreateBox(blade.transform, "BladeMesh", new Vector3(0f, 0f, 0.36f), new Vector3(0.13f, 0.02f, 0.58f), fanCream, solid: false);
                }
            }

            // 6 Rows x 2 Columns of Packed Long Wooden Cram Benches & Narrow Desks (2.4m wide)
            for (int row = 0; row < 6; row++)
            {
                float rz = 5.4f - row * 1.95f;
                for (int side = -1; side <= 1; side += 2)
                {
                    float rx = side * 2.15f;
                    Transform benchSlot = new GameObject($"MeshySlot_CramBenchDesk_R{row}_{(side < 0 ? "L" : "R")}").transform;
                    benchSlot.SetParent(root.transform, false);
                    benchSlot.localPosition = new Vector3(rx, 0f, rz);

                    CreateBox(benchSlot, "DeskTop", new Vector3(0f, 0.72f, 0.28f), new Vector3(2.40f, 0.05f, 0.42f), benchWood, solid: true);
                    CreateBox(benchSlot, "DeskLegL", new Vector3(-1.10f, 0.36f, 0.28f), new Vector3(0.08f, 0.72f, 0.38f), benchWood, solid: false);
                    CreateBox(benchSlot, "DeskLegR", new Vector3(1.10f, 0.36f, 0.28f), new Vector3(0.08f, 0.72f, 0.38f), benchWood, solid: false);
                    CreateBox(benchSlot, "BenchSeat", new Vector3(0f, 0.43f, -0.22f), new Vector3(2.40f, 0.05f, 0.30f), benchWood, solid: true);
                    CreateBox(benchSlot, "BenchLegL", new Vector3(-1.10f, 0.21f, -0.22f), new Vector3(0.08f, 0.43f, 0.28f), benchWood, solid: false);
                    CreateBox(benchSlot, "BenchLegR", new Vector3(1.10f, 0.21f, -0.22f), new Vector3(0.08f, 0.43f, 0.28f), benchWood, solid: false);
                }
            }

            // Tí (Bùi Văn Tiến) slumped asleep at Front-Row Left Bench (x = -1.65, z = 5.18)!
            GameObject tiFront = BuildStandaloneDistinctCharacter(
                root.transform, "NPC_Ti_FrontRowSleeping", "Visual_Ti",
                heightMeters: 1.66f, widthScale: 0.81f,
                shirt: new Color32(0x7A, 0x8D, 0x9E, 0xFF),
                pants: new Color32(0x8A, 0x7B, 0x62, 0xFF),
                hair: new Color32(0x1C, 0x1A, 0x1E, 0xFF),
                shoes: new Color32(0x36, 0x46, 0x58, 0xFF),
                pose: DailyActivityPose.SittingTea);
            tiFront.transform.position = new Vector3(-1.55f, -0.18f, 5.18f);
            AddTiSignatureDetails(tiFront.transform.Find("Visual_Ti"));
            Transform tiTorso = FindSub(tiFront.transform, "TorsoPivot");
            if (tiTorso != null) tiTorso.localRotation = Quaternion.Euler(42f, 0f, 0f); // Slumped forward over desk!

            // Packed fellow exam students seated across benches + Thầy Chín at podium
            Vector3[] studentSeats =
            {
                new Vector3(1.55f, -0.18f, 5.18f),
                new Vector3(2.65f, -0.18f, 5.18f),
                new Vector3(-2.65f, -0.18f, 3.23f),
                new Vector3(-1.45f, -0.18f, 3.23f),
                new Vector3(1.85f, -0.18f, 3.23f),
                new Vector3(-2.10f, -0.18f, 1.28f),
                new Vector3(1.40f, -0.18f, 1.28f),
                new Vector3(-1.80f, -0.18f, -0.67f),
                new Vector3(2.40f, -0.18f, -0.67f)
            };
            Color32[] stuShirts =
            {
                new Color32(0xEC, 0xEA, 0xE2, 0xFF),
                new Color32(0xD8, 0xE4, 0xEC, 0xFF),
                new Color32(0xF0, 0xE2, 0x9A, 0xFF),
                new Color32(0xE8, 0xD6, 0xDC, 0xFF)
            };
            for (int s = 0; s < studentSeats.Length; s++)
            {
                GameObject stu = BuildStandaloneDistinctCharacter(
                    root.transform, $"CramStudent_{s}", "Vis",
                    heightMeters: s % 3 == 2 ? 1.57f : 1.67f, widthScale: 0.92f,
                    shirt: stuShirts[s % stuShirts.Length],
                    pants: new Color32(0x28, 0x36, 0x4E, 0xFF),
                    hair: new Color32(0x1C, 0x1A, 0x1E, 0xFF),
                    shoes: new Color32(0x32, 0x2E, 0x2A, 0xFF),
                    pose: DailyActivityPose.SittingTea);
                stu.transform.position = studentSeats[s];
            }

            GameObject teacher = BuildStandaloneDistinctCharacter(
                root.transform, "NPC_ThayChin_Podium", "Visual_ThayChin",
                heightMeters: 1.65f, widthScale: 0.96f,
                shirt: new Color32(0xE6, 0xE2, 0xD4, 0xFF),
                pants: new Color32(0x2E, 0x30, 0x38, 0xFF),
                hair: new Color32(0x6E, 0x6E, 0x74, 0xFF),
                shoes: new Color32(0x28, 0x22, 0x1E, 0xFF),
                pose: DailyActivityPose.TalkingGesture);
            teacher.transform.position = new Vector3(-1.65f, 0.28f, 7.85f);
            teacher.transform.eulerAngles = new Vector3(0f, 175f, 0f);

            // Outdoor side bench under corrugated awning ("Ghế băng trưa Hồi 3 — cảnh trọng tâm với Tí")
            CreateBox(root.transform, "NoonTalk_WoodenBench", new Vector3(6.4f, 0.42f, 2.0f), new Vector3(0.45f, 0.06f, 2.20f), benchWood, solid: true);

            EditorSceneManager.MarkSceneDirty(loScene);
            EditorSceneManager.SaveScene(loScene, LoScenePath);
        }

        // ========================================================================================================
        // INTERNAL CHARACTER & PRIMITIVE UTILITIES
        // ========================================================================================================

        public static GameObject BuildStandaloneDistinctCharacter(
            Transform parent,
            string objName,
            string visName,
            float heightMeters,
            float widthScale,
            Color32 shirt,
            Color32 pants,
            Color32 hair,
            Color32 shoes,
            DailyActivityPose pose)
        {
            GameObject go = new GameObject(objName);
            go.transform.SetParent(parent, false);

            GameObject vis = new GameObject(visName);
            vis.transform.SetParent(go.transform, false);

            Material skinMat = GetMat("Skin2004", new Color32(0xE0, 0xB1, 0x8A, 0xFF));
            Material shirtMat = GetMat($"Sh_{shirt.r}_{shirt.g}_{shirt.b}", shirt);
            Material pantsMat = GetMat($"Pa_{pants.r}_{pants.g}_{pants.b}", pants);
            Material hairMat = GetMat($"Ha_{hair.r}_{hair.g}_{hair.b}", hair);
            Material shoeMat = GetMat($"So_{shoes.r}_{shoes.g}_{shoes.b}", shoes);

            Transform pelvis = new GameObject("Pelvis").transform;
            pelvis.SetParent(vis.transform, false);
            pelvis.localPosition = new Vector3(0f, 0.88f, 0f);

            Transform torso = new GameObject("TorsoPivot").transform;
            torso.SetParent(pelvis, false);
            CreateBox(torso, "TorsoMesh", new Vector3(0f, 0.28f, 0f), new Vector3(0.42f, 0.54f, 0.24f), shirtMat, solid: false);

            Transform head = new GameObject("HeadPivot").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, 0.58f, 0f);
            CreateSphere(head, "HeadMesh", new Vector3(0f, 0.14f, 0f), new Vector3(0.24f, 0.27f, 0.24f), skinMat);
            CreateSphere(head, "HairCap", new Vector3(0f, 0.20f, -0.02f), new Vector3(0.255f, 0.20f, 0.255f), hairMat);

            Transform armL = new GameObject("LeftArmPivot").transform;
            armL.SetParent(torso, false);
            armL.localPosition = new Vector3(-0.27f, 0.48f, 0f);
            CreateBox(armL, "UpperSleeveL", new Vector3(0f, -0.11f, 0f), new Vector3(0.12f, 0.22f, 0.12f), shirtMat, solid: false);
            CreateBox(armL, "ForearmL", new Vector3(0f, -0.32f, 0f), new Vector3(0.095f, 0.26f, 0.095f), skinMat, solid: false);

            Transform armR = new GameObject("RightArmPivot").transform;
            armR.SetParent(torso, false);
            armR.localPosition = new Vector3(0.27f, 0.48f, 0f);
            CreateBox(armR, "UpperSleeveR", new Vector3(0f, -0.11f, 0f), new Vector3(0.12f, 0.22f, 0.12f), shirtMat, solid: false);
            CreateBox(armR, "ForearmR", new Vector3(0f, -0.32f, 0f), new Vector3(0.095f, 0.26f, 0.095f), skinMat, solid: false);

            Transform legL = new GameObject("LeftLegPivot").transform;
            legL.SetParent(pelvis, false);
            legL.localPosition = new Vector3(-0.11f, 0f, 0f);
            CreateBox(legL, "PantL", new Vector3(0f, -0.40f, 0f), new Vector3(0.15f, 0.78f, 0.16f), pantsMat, solid: false);
            CreateBox(legL, "ShoeL", new Vector3(0f, -0.83f, 0.04f), new Vector3(0.14f, 0.08f, 0.24f), shoeMat, solid: false);

            Transform legR = new GameObject("RightLegPivot").transform;
            legR.SetParent(pelvis, false);
            legR.localPosition = new Vector3(0.11f, 0f, 0f);
            CreateBox(legR, "PantR", new Vector3(0f, -0.40f, 0f), new Vector3(0.15f, 0.78f, 0.16f), pantsMat, solid: false);
            CreateBox(legR, "ShoeR", new Vector3(0f, -0.83f, 0.04f), new Vector3(0.14f, 0.08f, 0.24f), shoeMat, solid: false);

            float sy = heightMeters / 1.73f;
            vis.transform.localScale = new Vector3(widthScale, sy, widthScale);

            var rig = vis.AddComponent<ArticulatedCharacterRig>();
            rig.BindPivots(pelvis, torso, head, armL, armR, legL, legR, (Mathf.Abs(objName.GetHashCode()) % 37) * 0.19f);
            rig.CurrentPose = pose;
            if (pose == DailyActivityPose.SittingTea)
            {
                legL.localRotation = Quaternion.Euler(-78f, 0f, 0f);
                legR.localRotation = Quaternion.Euler(-78f, 0f, 0f);
                armL.localRotation = Quaternion.Euler(-45f, 8f, 0f);
                armR.localRotation = Quaternion.Euler(-45f, -8f, 0f);
            }

            return go;
        }

        public static void AddTiSignatureDetails(Transform visTi)
        {
            if (visTi == null) return;
            Transform head = FindSub(visTi, "HeadPivot");
            Transform armL = FindSub(visTi, "LeftArmPivot");
            if (head != null)
            {
                // Tired dark eye circles & messy overgrown fringe
                AddAccBox(head, "Acc_DarkEyeCircles", new Vector3(0f, 0.15f, 0.118f), new Vector3(0.16f, 0.03f, 0.015f),
                    new Color32(0x58, 0x46, 0x42, 0xFF));
                AddAccBox(head, "Acc_MessyFringe", new Vector3(0f, 0.22f, 0.11f), new Vector3(0.22f, 0.07f, 0.06f),
                    new Color32(0x1C, 0x1A, 0x1E, 0xFF));
            }
            if (armL != null)
            {
                // Small portable broken radio / screwdriver prop (Tí's dream of radio repair)
                AddAccBox(armL, "Acc_MiniRadio", new Vector3(-0.02f, -0.44f, 0.08f), new Vector3(0.08f, 0.12f, 0.18f),
                    new Color32(0x9E, 0xA4, 0xAA, 0xFF));
            }
        }

        public static void AddChuTamSignatureDetails(Transform visChuTam)
        {
            if (visChuTam == null) return;
            Transform torso = FindSub(visChuTam, "TorsoPivot");
            Transform head = FindSub(visChuTam, "HeadPivot");
            // White ribbed tank-top exposes bare skin upper arms!
            Material skin = GetMat("Skin2004", new Color32(0xE0, 0xB1, 0x8A, 0xFF));
            SetMat(FindSub(visChuTam, "UpperSleeveL"), skin);
            SetMat(FindSub(visChuTam, "UpperSleeveR"), skin);

            if (torso != null)
            {
                AddAccSphere(torso, "Acc_RoundBelly", new Vector3(0f, 0.16f, 0.08f), new Vector3(0.38f, 0.34f, 0.26f),
                    new Color32(0xF0, 0xEE, 0xE6, 0xFF));
                AddAccBox(torso, "Acc_LeatherBelt", new Vector3(0f, 0.02f, 0.02f), new Vector3(0.44f, 0.05f, 0.27f),
                    new Color32(0x3A, 0x24, 0x16, 0xFF));
            }
            if (head != null)
            {
                AddAccBox(head, "Acc_LowReadingGlasses", new Vector3(0f, 0.125f, 0.126f), new Vector3(0.18f, 0.035f, 0.02f),
                    new Color32(0x28, 0x24, 0x20, 0xFF));
            }
        }

        private static void ApplyBodyScaleAndColors(
            Transform visRoot,
            float heightMeters,
            float widthScale,
            Color32 shirt,
            Color32 pants,
            Color32 hair,
            Color32? shoes = null)
        {
            float sy = heightMeters / 1.73f;
            visRoot.localScale = new Vector3(widthScale, sy, widthScale);

            Material shirtMat = GetMat($"Sh_{shirt.r}_{shirt.g}_{shirt.b}", shirt);
            Material pantsMat = GetMat($"Pa_{pants.r}_{pants.g}_{pants.b}", pants);
            Material hairMat = GetMat($"Ha_{hair.r}_{hair.g}_{hair.b}", hair);

            SetMat(FindSub(visRoot, "TorsoMesh"), shirtMat);
            SetMat(FindSub(visRoot, "UpperSleeveL"), shirtMat);
            SetMat(FindSub(visRoot, "UpperSleeveR"), shirtMat);
            SetMat(FindSub(visRoot, "PantL"), pantsMat);
            SetMat(FindSub(visRoot, "PantR"), pantsMat);
            SetMat(FindSub(visRoot, "HairCap"), hairMat);
            SetMat(FindSub(visRoot, "HairBun"), hairMat);

            if (shoes.HasValue)
            {
                Color32 sc = shoes.Value;
                Material shoeMat = GetMat($"So_{sc.r}_{sc.g}_{sc.b}", sc);
                SetMat(FindSub(visRoot, "ShoeL"), shoeMat);
                SetMat(FindSub(visRoot, "ShoeR"), shoeMat);
            }
        }

        private static void ClearTempAcc(Transform root)
        {
            var toDelete = new List<GameObject>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t != root && t.name.StartsWith("Acc_", StringComparison.Ordinal))
                {
                    toDelete.Add(t.gameObject);
                }
            }
            foreach (GameObject go in toDelete)
            {
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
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

        private static void SetMat(Transform t, Material mat)
        {
            if (t == null || mat == null) return;
            var r = t.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
        }

        private static GameObject AddAccBox(Transform parent, string name, Vector3 pos, Vector3 scale, Color32 col)
            => CreateBox(parent, name, pos, scale, GetMat($"Acc_{col.r}_{col.g}_{col.b}", col), solid: false);

        private static GameObject AddAccSphere(Transform parent, string name, Vector3 pos, Vector3 scale, Color32 col)
            => CreateSphere(parent, name, pos, scale, GetMat($"Acc_{col.r}_{col.g}_{col.b}", col));

        private static GameObject AddAccCylinder(Transform parent, string name, Vector3 pos, Vector3 scale, Color32 col)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = GetMat($"Acc_{col.r}_{col.g}_{col.b}", col);
            return go;
        }

        private static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool solid)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateSphere(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void EnsureMatDir()
        {
            if (!Directory.Exists(MatFolder))
            {
                Directory.CreateDirectory(MatFolder);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
        }

        public static Material GetMat(string key, Color32 col)
        {
            if (MatCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            EnsureMatDir();
            string path = $"{MatFolder}/Mat_{key}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.14f);
            EditorUtility.SetDirty(mat);
            MatCache[key] = mat;
            return mat;
        }
    }
}
