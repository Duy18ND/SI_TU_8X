using System;
using System.Collections.Generic;
using System.IO;
using SiTu8X.LivingWorld;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// Builds 7 nostalgic 2004 Hanoi Kids' Street Games & University Students' Pastimes using clean blocky placeholder
    /// primitives (wrapped in MeshySlot_* roots for effortless 1:1 Meshy AI replacement later) + zero-GC live animations
    /// and [E] memory flavor interactions:
    /// 1) Sạp thuê truyện tranh 500đ/cuốn (truyện tranh và báo tuổi học trò, tên nhại)
    /// 2) Quán Điện tử PS1 & Nét cỏ CRT (Đế Chế AOE, Half-Life 1.1, Bóng đá Nhật 3 — 2.000đ/tiếng)
    /// 3) Trẻ con đá cầu chinh qua lại ở đầu Ngách 199/12
    /// 4) Trẻ con nhảy lò cò (vẽ phấn 1..7 TRỜI) + ngồi chơi Ô ăn quan & Bắn bi ve giữa sân Khu Tập Thể
    /// 5) Trẻ con chơi Trốn tìm ("Năm, mười, mười lăm...") bên gốc bàng sân tập thể
    /// 6) Sinh viên đánh cầu lông không lưới chiều hè trong sân Khu Tập Thể
    /// 7) Sinh viên ôm đàn Guitar thùng hát tình ca & vỗ tay trên bậc cầu thang tập thể
    /// </summary>
    public static class NostalgicActivities2004Builder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string TexDir = "Assets/Art/Textures_TapThe2004";
        private const string MatDir = "Assets/Materials/Nostalgia2004";

        private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        [MenuItem("SiTu8X/Add 2004 Kids Games & Student Activities (Blocky Placeholders)")]
        public static void ApplyAll()
        {
            Mats.Clear();
            if (!Directory.Exists(MatDir)) Directory.CreateDirectory(MatDir);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureSignAndChalkTextures();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) throw new Exception("World_Ngo199_Greybox missing!");

            Transform oldRoot = world.transform.Find("NostalgicActivities2004_Root");
            if (oldRoot != null) UnityEngine.Object.DestroyImmediate(oldRoot.gameObject);

            GameObject root = new GameObject("NostalgicActivities2004_Root");
            root.transform.SetParent(world.transform, false);
            var sharedAnimDriver = root.AddComponent<StudentGuitarAndClapLoop>();

            var crtGlows = new List<Transform>();
            var clapperLArms = new List<Transform>();
            var clapperRArms = new List<Transform>();

            // 1. Sạp Thuê Truyện Tranh 500đ/cuốn (Right sidewalk across from Bà Ba, z = 25.8m)
            BuildComicRentalStall(root.transform, new Vector3(4.95f, 0f, 25.8f));

            // 2. Quán Nét Cỏ CRT & Điện Tử Đĩa Vuông PS1 (Left storefront across from Cô Tư, z = 43.2m)
            BuildNetCoAndPs1Den(root.transform, new Vector3(-5.15f, 0f, 43.2f), crtGlows);

            // 3. Trẻ Con Đá Cầu Chinh Đầu Ngách 199/12 (x = 7.4f, z = 54.8..58.2m — safe off motorbike center line)
            BuildKidsShuttlecockKick(root.transform, new Vector3(7.4f, 0f, 56.5f));

            // 4. Trẻ Con Nhảy Lò Cò & Chơi Ô Ăn Quan / Bắn Bi Ve (West Courtyard sunny concrete patch, x = -7.2f, z = 95.0m)
            BuildKidsHopscotchAndOAnQuan(root.transform, new Vector3(-7.2f, 0f, 95.0f));

            // 5. Trẻ Con Trốn Tìm Gốc Bàng ("Năm, mười, mười lăm...")
            BuildKidsHideAndSeek(root.transform, new Vector3(1.45f, 0f, 96.8f), new Vector3(8.35f, 0f, 105.4f));

            // 6. Sinh Viên Đánh Cầu Lông Chiều Hè Không Lưới (East-South Courtyard open space, x = 3.2f, z = 89.8m)
            BuildStudentsBadminton(root.transform, new Vector3(3.2f, 0f, 89.8f));

            // 7. Sinh Viên Ôm Đàn Guitar Thùng Hát Bậc Tam Cấp Tập Thể (East veranda steps in full courtyard view, >= 6m clear of Door 404!)
            BuildStudentsStaircaseGuitar(root.transform, new Vector3(8.15f, 0f, 94.0f), sharedAnimDriver, clapperLArms, clapperRArms, crtGlows);

            // 8. Xích Lô Hà Nội Mui Bạt Đỗ Chờ Khách Đầu Ngõ 199 (Right sidewalk shade near alley entrance, x = 4.55f, z = 18.8f)
            BuildParkedHanoiCycloSpot(root.transform, new Vector3(4.55f, 0f, 18.8f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[NostalgicActivities2004Builder] Built all 7 blocky 2004 Hanoi kids' street games & university student hangouts cleanly.");
        }

        // ========================================================================================================
        // 1. SẠP THUÊ TRUYỆN TRANH 500Đ (7 VIÊN NGỌC RỒNG · ĐÔ-RÊ-MON · HOA HỌC TRÒ)
        // ========================================================================================================

        private static void BuildComicRentalStall(Transform parent, Vector3 pos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot1_SapTruyenTranh500d", pos, new Vector3(1.8f, 2.2f, 2.4f),
                "Sạp thuê truyện tranh 500đ/cuốn", "Xem truyện tranh",
                new[]
                {
                    "Toàn Bảy Viên Bi Rồng, Mèo Máy Tương Lai với báo Tuổi Học Trò 500đ/cuốn! Thi xong nhất định thuê nguyên chồng đọc bù.",
                    "Cậu học sinh cạnh sạp đang đứng đọc ké tập có đoạn biến hình tóc vàng dựng đứng, cười tít cả mắt."
                });

            Material wood = ColorMat("WoodRack", new Color32(0x6E, 0x4A, 0x2E, 0xFF));
            Material signMat = TexMat("SignTruyenTranh", "tex_sign_truyentranh.png", alphaBlend: false);
            Color32[] bookCols =
            {
                new Color32(0xE0, 0x48, 0x38, 0xFF),
                new Color32(0x38, 0x82, 0xC4, 0xFF),
                new Color32(0xE8, 0xC2, 0x42, 0xFF),
                new Color32(0x46, 0x9E, 0x58, 0xFF)
            };

            Transform rackSlot = new GameObject("MeshySlot_ComicBookRack").transform;
            rackSlot.SetParent(spot.transform, false);
            VisBox(rackSlot, "RackBack", new Vector3(0.35f, 1.0f, 0f), new Vector3(0.12f, 2.0f, 1.8f), wood);

            for (int row = 0; row < 3; row++)
            {
                float ry = 0.48f + row * 0.52f;
                VisBox(rackSlot, $"Shelf_{row}", new Vector3(0.20f, ry, 0f), new Vector3(0.32f, 0.06f, 1.76f), wood);
                for (int b = 0; b < 5; b++)
                {
                    float bz = -0.68f + b * 0.34f;
                    VisBox(rackSlot, $"ComicStack_{row}_{b}", new Vector3(0.16f, ry + 0.16f, bz), new Vector3(0.18f, 0.26f, 0.24f),
                        ColorMat($"BookCol_{(row + b) % 4}", bookCols[(row + b) % 4]));
                }
            }

            // Overhead signboard facing into Ngõ 199 (-X)
            VisQuad(spot.transform, "Sign_TruyenTranh500d", new Vector3(0.12f, 2.32f, 0f), new Vector3(0f, 90f, 0f), new Vector3(1.85f, 0.80f, 1f), signMat);

            // Student standing reading a comic book in hands
            BlockyBody reader = CreateBlockyPerson(spot.transform, "MeshySlot_StudentReadingComic", new Vector3(-0.55f, 0f, 0.25f), 65f, 0.92f,
                new Color32(0xEC, 0xEA, 0xE2, 0xFF), new Color32(0x28, 0x38, 0x54, 0xFF));
            reader.armL.localRotation = Quaternion.Euler(-55f, 18f, 0f);
            reader.armR.localRotation = Quaternion.Euler(-55f, -18f, 0f);
            VisBox(reader.armR, "OpenMangaBook", new Vector3(-0.14f, -0.34f, 0.12f), new Vector3(0.24f, 0.18f, 0.04f),
                ColorMat("BookCol_2", bookCols[2]));
        }

        // ========================================================================================================
        // 2. QUÁN NÉT CỎ CRT & ĐIỆN TỬ PS1 (ĐẾ CHẾ · HALF-LIFE · BÓNG ĐÁ NHẬT 3 — 2.000Đ/H)
        // ========================================================================================================

        private static void BuildNetCoAndPs1Den(Transform parent, Vector3 pos, List<Transform> crtGlowsOut)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot2_QuanNetCo_AOE_PS1", pos, new Vector3(2.4f, 2.4f, 4.2f),
                "Quán Nét Cỏ & PS1 (2.000đ/tiếng)", "Ngó quán Đế Chế",
                new[]
                {
                    "Trong quán rền vang tiếng hò: \"Hốc gỗ đi! Bơm thực cho tao lên đời 3!\" — mùi máy tính CRT nóng hầm hập đúng chất hè 2004.",
                    "Góc trong có hai anh đang đá Bóng Đá Nhật 3 trên đầu PS1: \"Cấm chơi Roberto Carlos sút phạt đấy nhé!\""
                });

            Material deskWood = ColorMat("DeskWood", new Color32(0x5A, 0x3E, 0x28, 0xFF));
            Material crtBeige = ColorMat("CrtBeige2004", new Color32(0xD8, 0xD2, 0xC2, 0xFF));
            Material screenAoe = ColorMat("ScreenAoeGreen", new Color32(0x3A, 0x8C, 0x4E, 0xFF));
            Material screenCs = ColorMat("ScreenHalfLifeAmber", new Color32(0xC6, 0x8E, 0x3E, 0xFF));
            Material stoolRed = ColorMat("PlasticRed", new Color32(0xC8, 0x32, 0x2C, 0xFF));
            Material awningGreen = ColorMat("NetAwningGreen", new Color32(0x2B, 0x62, 0x44, 0xFF));
            Material signMat = TexMat("SignNetCo", "tex_sign_netco_ps1.png", alphaBlend: false);

            VisBox(spot.transform, "NetAwning", new Vector3(0.6f, 2.86f, 0f), new Vector3(2.4f, 0.10f, 4.4f), awningGreen);
            VisQuad(spot.transform, "Sign_NetCoPS1", new Vector3(0.85f, 2.20f, 0f), new Vector3(0f, -90f, 0f), new Vector3(2.55f, 1.04f, 1f), signMat);

            // Long wooden table with 3 chunky 2004 CRT monitors + 3 seated student gamers
            SolidBox(spot.transform, "NetLongDesk", new Vector3(-0.15f, 0.38f, 0f), new Vector3(0.75f, 0.76f, 3.6f), deskWood);

            Color32[] gamerShirts =
            {
                new Color32(0x38, 0x5E, 0x88, 0xFF),
                new Color32(0x8E, 0x3A, 0x34, 0xFF),
                new Color32(0x52, 0x6E, 0x54, 0xFF)
            };

            for (int i = 0; i < 3; i++)
            {
                float oz = -1.15f + i * 1.15f;
                Transform pcSlot = new GameObject($"MeshySlot_CrtPcStation_{i}").transform;
                pcSlot.SetParent(spot.transform, false);
                pcSlot.localPosition = new Vector3(-0.20f, 0.76f, oz);

                // Chunky CRT monitor front bezel + rear cathode tube hump + beige PC case + keyboard
                VisBox(pcSlot, "CrtFront", new Vector3(0.08f, 0.22f, 0f), new Vector3(0.18f, 0.40f, 0.44f), crtBeige);
                VisBox(pcSlot, "CrtTubeBack", new Vector3(-0.14f, 0.20f, 0f), new Vector3(0.28f, 0.30f, 0.32f), crtBeige);
                GameObject scr = VisBox(pcSlot, "CrtScreenGlow", new Vector3(0.175f, 0.22f, 0f), new Vector3(0.02f, 0.28f, 0.38f),
                    i == 1 ? screenCs : screenAoe);
                scr.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
                crtGlowsOut.Add(scr.transform);

                VisBox(pcSlot, "Keyboard2004", new Vector3(0.28f, 0.02f, 0f), new Vector3(0.16f, 0.03f, 0.38f), crtBeige);
                VisBox(pcSlot, "TowerCase", new Vector3(0.02f, 0.22f, 0.36f), new Vector3(0.38f, 0.42f, 0.16f), crtBeige);

                // Plastic stool + seated blocky gamer leaning intensely into AOE / Half-Life
                VisBox(spot.transform, $"GamerStool_{i}", new Vector3(0.55f, 0.22f, oz), new Vector3(0.34f, 0.44f, 0.34f), stoolRed);
                BlockyBody gamer = CreateBlockyPerson(spot.transform, $"MeshySlot_StudentGamer_{i}", new Vector3(0.55f, -0.32f, oz), -90f, 0.96f,
                    gamerShirts[i], new Color32(0x26, 0x2C, 0x38, 0xFF));
                gamer.legL.localRotation = Quaternion.Euler(-78f, 0f, 0f);
                gamer.legR.localRotation = Quaternion.Euler(-78f, 0f, 0f);
                gamer.armL.localRotation = Quaternion.Euler(-62f, 10f, 0f);
                gamer.armR.localRotation = Quaternion.Euler(-62f, -10f, 0f);
            }
        }

        // ========================================================================================================
        // 3. TRẺ CON ĐÁ CẦU CHINH / BÓNG NHỰA ĐẦU NGÁCH 199/12
        // ========================================================================================================

        private static void BuildKidsShuttlecockKick(Transform parent, Vector3 centerPos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot3_TreConDaCau_Ngach12", centerPos, new Vector3(2.2f, 1.8f, 4.2f),
                "Lũ trẻ đá cầu chinh đầu ngách", "Xem đá cầu",
                new[]
                {
                    "Hai đứa nhỏ tâng quả cầu chinh cắt từ đế dép cao su nảy tanh tách giữa ngách tập thể.",
                    "\"Đỡ quả quét vỉa này!\" — Thằng cu quần đùi đỏ vung chân móc cầu điệu nghệ."
                });

            BlockyBody kidA = CreateBlockyPerson(spot.transform, "MeshySlot_KidDaCau_A", new Vector3(0f, 0f, -1.7f), 0f, 0.70f,
                new Color32(0xE6, 0x52, 0x3B, 0xFF), new Color32(0x28, 0x46, 0x7A, 0xFF));
            BlockyBody kidB = CreateBlockyPerson(spot.transform, "MeshySlot_KidDaCau_B", new Vector3(0f, 0f, 1.7f), 180f, 0.72f,
                new Color32(0x46, 0x9E, 0x5A, 0xFF), new Color32(0x32, 0x36, 0x42, 0xFF));

            // Blocky feathered shuttlecock ("Quả cầu chinh")
            Transform shuttle = new GameObject("MeshySlot_QuaCauChinh").transform;
            shuttle.SetParent(spot.transform, false);
            VisBox(shuttle, "RubberBase", Vector3.zero, new Vector3(0.11f, 0.05f, 0.11f), ColorMat("RubberDark", new Color32(0x24, 0x24, 0x28, 0xFF)));
            VisBox(shuttle, "Feathers", new Vector3(0f, 0.09f, 0f), new Vector3(0.14f, 0.16f, 0.14f), ColorMat("FeatherWhite", new Color32(0xF6, 0xEE, 0x5E, 0xFF)));

            var volley = spot.AddComponent<ParabolicVolleyLoop>();
            volley.Configure(
                shuttle,
                kidA.legR,
                kidB.legR,
                centerPos + new Vector3(0f, 0.55f, -1.45f),
                centerPos + new Vector3(0f, 0.55f, 1.45f),
                height: 1.45f,
                duration: 0.95f,
                footKick: true);
        }

        // ========================================================================================================
        // 4. TRẺ CON NHẢY LÒ CÒ (PHẤN VẼ) + CHƠI Ô ĂN QUAN & BẮN BI VE GIỮA SÂN TẬP THỂ
        // ========================================================================================================

        private static void BuildKidsHopscotchAndOAnQuan(Transform parent, Vector3 centerPos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot4_TreConLoCo_OAnQuan_BanBi", centerPos, new Vector3(4.2f, 1.6f, 4.8f),
                "Lũ trẻ nhảy lò cò & chơi ô ăn quan", "Xem trò trẻ con",
                new[]
                {
                    "Phấn trắng vẽ ô lò cò với bàn ô ăn quan kín góc sân tập thể — y hệt sân trường làng mình hồi tiểu học.",
                    "Hai đứa nhỏ chụm đầu búng bi ve cạch một tiếng giòn tan: \"Ăn bi chủ nhé! Cấm xê dịch tay!\""
                });

            // Flat chalk Hopscotch decal on courtyard concrete
            Material matHop = TexMat("ChalkHopscotch", "tex_chalk_hopscotch.png", alphaBlend: true);
            VisQuad(spot.transform, "Chalk_LoCo_Grid", new Vector3(-0.85f, 0.018f, 0f), new Vector3(90f, 0f, 0f), new Vector3(1.65f, 3.3f, 1f), matHop);

            // Little girl hopping joyfully from square 1 to TRỜI
            BlockyBody hopper = CreateBlockyPerson(spot.transform, "MeshySlot_KidHopscotch", new Vector3(-0.85f, 0f, -1.2f), 0f, 0.65f,
                new Color32(0xE8, 0x7A, 0x90, 0xFF), new Color32(0x2D, 0x4A, 0x78, 0xFF));
            var hopLoop = hopper.root.gameObject.AddComponent<KidHopscotchLoop>();
            hopLoop.Configure(
                new[]
                {
                    centerPos + new Vector3(-0.85f, 0f, -1.25f),
                    centerPos + new Vector3(-0.85f, 0f, -0.70f),
                    centerPos + new Vector3(-0.85f, 0f, -0.15f),
                    centerPos + new Vector3(-0.85f, 0f, 0.40f),
                    centerPos + new Vector3(-0.85f, 0f, 0.95f)
                },
                hopper.armL, hopper.armR, hopper.legL);

            // Chalk Ô Ăn Quan board + colorful blocky pebbles/marbles + 2 crouching kids
            Material matOaq = TexMat("ChalkOAnQuan", "tex_chalk_oanquan.png", alphaBlend: true);
            VisQuad(spot.transform, "Chalk_OAnQuan_Board", new Vector3(1.05f, 0.018f, 0.1f), new Vector3(90f, 0f, 0f), new Vector3(1.5f, 0.75f, 1f), matOaq);

            Material marbleBlue = ColorMat("MarbleGlassBlue", new Color32(0x38, 0xA8, 0xD8, 0xFF));
            Material marbleRed = ColorMat("MarbleStoneRed", new Color32(0xD8, 0x52, 0x38, 0xFF));
            for (int m = 0; m < 6; m++)
            {
                VisBox(spot.transform, $"Pebble_{m}", new Vector3(0.68f + m * 0.15f, 0.03f, 0.08f + (m % 2) * 0.10f),
                    new Vector3(0.05f, 0.04f, 0.05f), m % 2 == 0 ? marbleBlue : marbleRed);
            }

            BlockyBody squatA = CreateBlockyPerson(spot.transform, "MeshySlot_KidOAnQuan_A", new Vector3(1.05f, -0.22f, -0.58f), 0f, 0.66f,
                new Color32(0xEC, 0xC8, 0x46, 0xFF), new Color32(0x36, 0x44, 0x58, 0xFF));
            squatA.legL.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            squatA.legR.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            squatA.armR.localRotation = Quaternion.Euler(-48f, 0f, 0f);

            BlockyBody squatB = CreateBlockyPerson(spot.transform, "MeshySlot_KidOAnQuan_B", new Vector3(1.05f, -0.22f, 0.78f), 180f, 0.66f,
                new Color32(0x52, 0x98, 0xC8, 0xFF), new Color32(0x2E, 0x34, 0x40, 0xFF));
            squatB.legL.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            squatB.legR.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            squatB.armR.localRotation = Quaternion.Euler(-48f, 0f, 0f);
        }

        // ========================================================================================================
        // 5. TRẺ CON CHƠI TRỐN TÌM GỐC BÀNG ("NĂM, MƯỜI, MƯỜI LĂM, HAI MƯƠI...")
        // ========================================================================================================

        private static void BuildKidsHideAndSeek(Transform parent, Vector3 seekerPos, Vector3 hiderPos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot5_TreConTronTim_GocBang", seekerPos, new Vector3(1.4f, 1.5f, 1.4f),
                "Nhóc úp mặt gốc bàng chơi trốn tìm", "Nghe đếm số",
                new[]
                {
                    "\"Năm, mười, mười lăm, hai mươi... Không trốn kịp là bắt nhé!\" — Một nhóc đang nấp lấp ló sau bể nước đằng kia."
                });

            BlockyBody seeker = CreateBlockyPerson(spot.transform, "MeshySlot_KidSeeker", Vector3.zero, 90f, 0.68f,
                new Color32(0x64, 0xB2, 0x6E, 0xFF), new Color32(0x36, 0x3A, 0x46, 0xFF));
            seeker.armL.localRotation = Quaternion.Euler(-115f, 25f, 0f);
            seeker.armR.localRotation = Quaternion.Euler(-115f, -25f, 0f);

            GameObject hiderWrap = new GameObject("Hider_BehindWaterTank");
            hiderWrap.transform.SetParent(parent, false);
            hiderWrap.transform.position = hiderPos;
            BlockyBody hider = CreateBlockyPerson(hiderWrap.transform, "MeshySlot_KidHider", new Vector3(0f, -0.15f, 0f), -135f, 0.66f,
                new Color32(0xE2, 0x8A, 0x3E, 0xFF), new Color32(0x2C, 0x3E, 0x58, 0xFF));
            hider.legL.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            hider.legR.localRotation = Quaternion.Euler(-45f, 0f, 0f);
        }

        // ========================================================================================================
        // 6. SINH VIÊN ĐÁNH CẦU LÔNG KHÔNG LƯỚI TRONG SÂN TẬP THỂ
        // ========================================================================================================

        private static void BuildStudentsBadminton(Transform parent, Vector3 centerPos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot6_SinhVienCauLong_SanTapThe", centerPos, new Vector3(5.6f, 2.2f, 2.0f),
                "Hai anh sinh viên đánh cầu lông chiều hè", "Xem đánh cầu lông",
                new[]
                {
                    "Chiều hè đứng gió, hai anh sinh viên kẻ vạch phấn đánh cầu lông không lưới: \"Ai làm rơi cầu khao hai cốc trà đá Bà Ba!\"",
                    "Tiếng vợt cầu lông vụt 'vút, bốp!' vang rộn cả góc sân khu tập thể."
                });

            Material racketFrame = ColorMat("RacketSteel", new Color32(0xD6, 0x3A, 0x32, 0xFF));
            Material shuttleWhite = ColorMat("ShuttleWhite", new Color32(0xF6, 0xF6, 0xF2, 0xFF));

            BlockyBody stuA = CreateBlockyPerson(spot.transform, "MeshySlot_StudentBadminton_A", new Vector3(-2.3f, 0f, 0f), 90f, 0.96f,
                new Color32(0xF2, 0xF0, 0xE8, 0xFF), new Color32(0x26, 0x3C, 0x5E, 0xFF));
            AttachBlockyRacket(stuA.armR, racketFrame, shuttleWhite);

            BlockyBody stuB = CreateBlockyPerson(spot.transform, "MeshySlot_StudentBadminton_B", new Vector3(2.3f, 0f, 0f), -90f, 0.96f,
                new Color32(0x3E, 0x7A, 0xA8, 0xFF), new Color32(0x2A, 0x2E, 0x36, 0xFF));
            AttachBlockyRacket(stuB.armR, racketFrame, shuttleWhite);

            Transform birdie = new GameObject("MeshySlot_QuaCauLong").transform;
            birdie.SetParent(spot.transform, false);
            VisBox(birdie, "Cork", Vector3.zero, new Vector3(0.07f, 0.07f, 0.07f), racketFrame);
            VisBox(birdie, "Skirt", new Vector3(0f, 0.07f, 0f), new Vector3(0.11f, 0.11f, 0.11f), shuttleWhite);

            var volley = spot.AddComponent<ParabolicVolleyLoop>();
            volley.Configure(
                birdie,
                stuA.armR,
                stuB.armR,
                centerPos + new Vector3(-1.95f, 1.55f, 0f),
                centerPos + new Vector3(1.95f, 1.55f, 0f),
                height: 1.50f,
                duration: 1.15f,
                footKick: false);
        }

        private static void AttachBlockyRacket(Transform rightArm, Material frameMat, Material netMat)
        {
            Transform r = new GameObject("MeshySlot_BadmintonRacket").transform;
            r.SetParent(rightArm, false);
            r.localPosition = new Vector3(0f, -0.44f, 0.14f);
            r.localEulerAngles = new Vector3(65f, 0f, 0f);
            VisBox(r, "Shaft", new Vector3(0f, 0.14f, 0f), new Vector3(0.025f, 0.30f, 0.025f), frameMat);
            VisBox(r, "HeadRim", new Vector3(0f, 0.38f, 0f), new Vector3(0.20f, 0.24f, 0.025f), frameMat);
            VisBox(r, "Strings", new Vector3(0f, 0.38f, 0f), new Vector3(0.15f, 0.19f, 0.03f), netMat);
        }

        // ========================================================================================================
        // 7. SINH VIÊN ÔM ĐÀN GUITAR THÙNG HÁT BẬC CẦU THANG TẬP THỂ
        // ========================================================================================================

        private static void BuildStudentsStaircaseGuitar(
            Transform parent,
            Vector3 basePos,
            StudentGuitarAndClapLoop driver,
            List<Transform> clapperLArms,
            List<Transform> clapperRArms,
            List<Transform> crtGlows)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot7_SinhVienDanGuitar_CauThang", basePos, new Vector3(2.4f, 2.0f, 2.8f),
                "Nhóm sinh viên đàn Guitar bậc cầu thang", "Nghe đàn hát",
                new[]
                {
                    "Tiếng guitar thùng gỗ ngân vang một bài rock sinh viên giữa chiều hè khu tập thể.",
                    "Cả nhóm vỗ tay hát đồng thanh, sai nhịp nhưng rất to."
                });

            Material guitarWood = ColorMat("GuitarSpruce", new Color32(0xC6, 0x82, 0x3A, 0xFF));
            Material guitarDark = ColorMat("GuitarNeck", new Color32(0x3E, 0x26, 0x18, 0xFF));
            Material stepCement = ColorMat("GuitarStepCement", new Color32(0x8C, 0x88, 0x7E, 0xFF));

            // 2-tier concrete porch steps ("Bậc tam cấp đá mài tập thể") so the trio sits unobstructed facing the courtyard
            SolidBox(spot.transform, "PorchStep_Lower", new Vector3(0.05f, 0.12f, 0f), new Vector3(1.15f, 0.24f, 2.25f), stepCement);
            SolidBox(spot.transform, "PorchStep_Upper", new Vector3(0.38f, 0.26f, 0f), new Vector3(0.55f, 0.52f, 2.25f), stepCement);

            // Guitarist sitting on upper step
            BlockyBody guitarist = CreateBlockyPerson(spot.transform, "MeshySlot_StudentGuitarist", new Vector3(0.32f, -0.04f, 0f), -95f, 0.96f,
                new Color32(0x8E, 0x3E, 0x36, 0xFF), new Color32(0x2D, 0x46, 0x6A, 0xFF));
            guitarist.legL.localRotation = Quaternion.Euler(-76f, -8f, 0f);
            guitarist.legR.localRotation = Quaternion.Euler(-76f, 8f, 0f);
            guitarist.armL.localRotation = Quaternion.Euler(-48f, -22f, 18f);

            // Blocky Acoustic Guitar across torso
            Transform guitar = new GameObject("MeshySlot_AcousticGuitar").transform;
            guitar.SetParent(guitarist.torso, false);
            guitar.localPosition = new Vector3(0.05f, 0.14f, 0.17f);
            guitar.localEulerAngles = new Vector3(0f, 0f, -18f);
            VisBox(guitar, "BodyLower", new Vector3(-0.10f, 0f, 0f), new Vector3(0.28f, 0.24f, 0.09f), guitarWood);
            VisBox(guitar, "BodyUpper", new Vector3(0.08f, 0.02f, 0f), new Vector3(0.20f, 0.19f, 0.08f), guitarWood);
            VisBox(guitar, "SoundHole", new Vector3(0.03f, 0.01f, 0.045f), new Vector3(0.08f, 0.08f, 0.02f), guitarDark);
            VisBox(guitar, "FretNeck", new Vector3(0.34f, 0.03f, 0.01f), new Vector3(0.38f, 0.055f, 0.035f), guitarDark);

            // Two student friends sitting on lower step beside guitarist clapping along
            BlockyBody friend1 = CreateBlockyPerson(spot.transform, "MeshySlot_StudentSinger_1", new Vector3(-0.18f, -0.26f, -0.72f), -72f, 0.94f,
                new Color32(0xE8, 0xD8, 0x92, 0xFF), new Color32(0x28, 0x36, 0x52, 0xFF));
            friend1.legL.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            friend1.legR.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            clapperLArms.Add(friend1.armL);
            clapperRArms.Add(friend1.armR);

            BlockyBody friend2 = CreateBlockyPerson(spot.transform, "MeshySlot_StudentSinger_2", new Vector3(-0.18f, -0.26f, 0.72f), -118f, 0.95f,
                new Color32(0x52, 0x82, 0x72, 0xFF), new Color32(0x2C, 0x2E, 0x38, 0xFF));
            friend2.legL.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            friend2.legR.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            clapperLArms.Add(friend2.armL);
            clapperRArms.Add(friend2.armR);

            // Bind shared zero-GC animation driver
            var so = new SerializedObject(driver);
            so.FindProperty("guitaristStrumArm").objectReferenceValue = guitarist.armR;
            so.FindProperty("guitaristHead").objectReferenceValue = guitarist.head;
            SetObjectArray(so.FindProperty("clapperLeftArms"), clapperLArms);
            SetObjectArray(so.FindProperty("clapperRightArms"), clapperRArms);
            SetObjectArray(so.FindProperty("crtScreenGlows"), crtGlows);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ========================================================================================================
        // 8. XÍCH LÔ HÀ NỘI ĐỖ CHỜ KHÁCH ĐẦU NGÕ 199 (BLOCKY PLACEHOLDER)
        // ========================================================================================================

        private static void BuildParkedHanoiCycloSpot(Transform parent, Vector3 pos)
        {
            GameObject spot = CreateFlavorRoot(parent, "Spot8_XichLoHaNoi_DauNgo", pos, new Vector3(1.8f, 1.8f, 2.5f),
                "Xe xích lô Hà Nội đỗ chờ khách", "Ngó xe xích lô",
                new[]
                {
                    "Chiếc xích lô 3 bánh mui bạt đỗ dưới bóng râm đầu Ngõ 199 — bác tài đang ngồi bên quán Bà Ba làm cốc trà đá 500đ.",
                    "Lúc xuống bến Mỹ Đình mấy bác xích lô vẫy rối rít mà Tùng tiếc mấy nghìn bạc lẻ, đeo balo cuốc bộ luôn."
                });
            spot.transform.eulerAngles = new Vector3(0f, -165f, 0f);

            Transform cyclo = new GameObject("MeshySlot_ParkedHanoiCyclo").transform;
            cyclo.SetParent(spot.transform, false);

            Material seatRed = ColorMat("CycloMaroon", new Color32(0x8E, 0x2C, 0x2A, 0xFF));
            Material frameGreen = ColorMat("NetAwningGreen", new Color32(0x2B, 0x62, 0x44, 0xFF));
            Material hoodBeige = ColorMat("CrtBeige2004", new Color32(0xD8, 0xD2, 0xC2, 0xFF));
            Material tireDark = ColorMat("RubberDark", new Color32(0x24, 0x24, 0x28, 0xFF));
            Material steel = ColorMat("CycloChrome", new Color32(0xB8, 0xBE, 0xC4, 0xFF));

            SolidBox(cyclo, "FootPlatform", new Vector3(0f, 0.22f, 0.70f), new Vector3(0.88f, 0.06f, 0.48f), frameGreen);
            SolidBox(cyclo, "SeatCushion", new Vector3(0f, 0.44f, 0.32f), new Vector3(0.86f, 0.14f, 0.46f), seatRed);
            SolidBox(cyclo, "SeatBackrest", new Vector3(0f, 0.76f, 0.08f), new Vector3(0.86f, 0.54f, 0.12f), seatRed);
            VisBox(cyclo, "SideArmL", new Vector3(-0.45f, 0.58f, 0.36f), new Vector3(0.06f, 0.32f, 0.56f), frameGreen);
            VisBox(cyclo, "SideArmR", new Vector3(0.45f, 0.58f, 0.36f), new Vector3(0.06f, 0.32f, 0.56f), frameGreen);

            VisBox(cyclo, "HoodStrutL", new Vector3(-0.44f, 1.06f, 0.10f), new Vector3(0.04f, 0.68f, 0.04f), steel);
            VisBox(cyclo, "HoodStrutR", new Vector3(0.44f, 1.06f, 0.10f), new Vector3(0.04f, 0.68f, 0.04f), steel);
            VisBox(cyclo, "SunHoodCanvas", new Vector3(0f, 1.38f, 0.26f), new Vector3(0.94f, 0.08f, 0.76f), hoodBeige);

            VisBox(cyclo, "RearFrame", new Vector3(0f, 0.48f, -0.46f), new Vector3(0.09f, 0.10f, 1.06f), frameGreen);
            VisBox(cyclo, "SteeringBar", new Vector3(0f, 0.96f, -0.14f), new Vector3(0.74f, 0.045f, 0.045f), steel);
            VisBox(cyclo, "DriverSaddle", new Vector3(0f, 0.86f, -0.60f), new Vector3(0.16f, 0.06f, 0.24f), tireDark);

            VisBox(cyclo, "WheelFL", new Vector3(-0.54f, 0.32f, 0.44f), new Vector3(0.06f, 0.62f, 0.62f), tireDark);
            VisBox(cyclo, "WheelFR", new Vector3(0.54f, 0.32f, 0.44f), new Vector3(0.06f, 0.62f, 0.62f), tireDark);
            VisBox(cyclo, "WheelRear", new Vector3(0f, 0.32f, -0.96f), new Vector3(0.06f, 0.62f, 0.62f), tireDark);
        }

        // ========================================================================================================
        // BLOCKY PLACEHOLDER CHARACTER & PRIMITIVE HELPERS
        // ========================================================================================================

        private struct BlockyBody
        {
            public Transform root;
            public Transform torso;
            public Transform head;
            public Transform armL;
            public Transform armR;
            public Transform legL;
            public Transform legR;
        }

        private static BlockyBody CreateBlockyPerson(
            Transform parent,
            string name,
            Vector3 localPos,
            float yaw,
            float scale,
            Color32 shirtCol,
            Color32 pantsCol)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
            root.transform.localScale = new Vector3(scale, scale, scale);

            Material skin = ColorMat("BlockySkin", new Color32(0xE0, 0xB0, 0x88, 0xFF));
            Material hair = ColorMat("BlockyHair", new Color32(0x20, 0x1E, 0x22, 0xFF));
            Material shirt = ColorMat($"Shirt_{shirtCol.r}_{shirtCol.g}_{shirtCol.b}", shirtCol);
            Material pants = ColorMat($"Pants_{pantsCol.r}_{pantsCol.g}_{pantsCol.b}", pantsCol);

            Transform pelvis = new GameObject("Pelvis").transform;
            pelvis.SetParent(root.transform, false);
            pelvis.localPosition = new Vector3(0f, 0.85f, 0f);

            Transform torso = new GameObject("Torso").transform;
            torso.SetParent(pelvis, false);
            VisBox(torso, "TorsoCube", new Vector3(0f, 0.27f, 0f), new Vector3(0.40f, 0.52f, 0.22f), shirt);

            Transform head = new GameObject("Head").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, 0.56f, 0f);
            VisBox(head, "HeadCube", new Vector3(0f, 0.13f, 0f), new Vector3(0.24f, 0.25f, 0.24f), skin);
            VisBox(head, "HairCube", new Vector3(0f, 0.23f, -0.01f), new Vector3(0.25f, 0.09f, 0.25f), hair);

            Transform armL = new GameObject("ArmL").transform;
            armL.SetParent(torso, false);
            armL.localPosition = new Vector3(-0.26f, 0.46f, 0f);
            VisBox(armL, "ArmCubeL", new Vector3(0f, -0.22f, 0f), new Vector3(0.11f, 0.44f, 0.11f), skin);

            Transform armR = new GameObject("ArmR").transform;
            armR.SetParent(torso, false);
            armR.localPosition = new Vector3(0.26f, 0.46f, 0f);
            VisBox(armR, "ArmCubeR", new Vector3(0f, -0.22f, 0f), new Vector3(0.11f, 0.44f, 0.11f), skin);

            Transform legL = new GameObject("LegL").transform;
            legL.SetParent(pelvis, false);
            legL.localPosition = new Vector3(-0.11f, 0f, 0f);
            VisBox(legL, "LegCubeL", new Vector3(0f, -0.41f, 0f), new Vector3(0.15f, 0.80f, 0.15f), pants);

            Transform legR = new GameObject("LegR").transform;
            legR.SetParent(pelvis, false);
            legR.localPosition = new Vector3(0.11f, 0f, 0f);
            VisBox(legR, "LegCubeR", new Vector3(0f, -0.41f, 0f), new Vector3(0.15f, 0.80f, 0.15f), pants);

            return new BlockyBody
            {
                root = root.transform,
                torso = torso,
                head = head,
                armL = armL,
                armR = armR,
                legL = legL,
                legR = legR
            };
        }

        private static GameObject CreateFlavorRoot(
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 triggerSize,
            string titleVi,
            string actionVi,
            string[] linesVi)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var bc = go.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.center = new Vector3(0f, triggerSize.y * 0.5f, 0f);
            bc.size = triggerSize;

            var flavor = go.AddComponent<FlavorSpotInteractable>();
            flavor.Configure(titleVi, actionVi, linesVi);
            return go;
        }

        private static void SetObjectArray<T>(SerializedProperty prop, List<T> items) where T : UnityEngine.Object
        {
            prop.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static void ConfigureSignAndChalkTextures()
        {
            string[] files =
            {
                "tex_chalk_hopscotch.png",
                "tex_chalk_oanquan.png",
                "tex_sign_netco_ps1.png",
                "tex_sign_truyentranh.png"
            };
            foreach (string f in files)
            {
                string p = $"{TexDir}/{f}";
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                if (ti != null)
                {
                    ti.textureType = TextureImporterType.Default;
                    ti.alphaIsTransparency = f.Contains("chalk");
                    ti.wrapMode = TextureWrapMode.Clamp;
                    ti.maxTextureSize = 1024;
                    ti.SaveAndReimport();
                }
            }
        }

        private static Material ColorMat(string key, Color32 col)
        {
            if (Mats.TryGetValue(key, out Material cached) && cached != null) return cached;
            string path = $"{MatDir}/Mat_{key}.mat";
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
            Mats[key] = mat;
            return mat;
        }

        private static Material TexMat(string key, string texFile, bool alphaBlend)
        {
            if (Mats.TryGetValue(key, out Material cached) && cached != null) return cached;
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/{texFile}");
            string path = $"{MatDir}/Mat_{key}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = alphaBlend
                    ? (Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default"))
                    : (Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (alphaBlend)
            {
                if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
                if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            EditorUtility.SetDirty(mat);
            Mats[key] = mat;
            return mat;
        }

        private static GameObject SolidBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject VisBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = SolidBox(parent, name, localPos, scale, mat);
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject VisQuad(Transform parent, string name, Vector3 localPos, Vector3 localEuler, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }
    }
}
