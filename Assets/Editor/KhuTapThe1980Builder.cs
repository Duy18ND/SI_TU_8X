using System;
using System.Collections.Generic;
using System.IO;
using SiTu8X.Core;
using SiTu8X.LivingWorld;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// Authentic 1980s–2004 Hanoi "Khu Tập Thể" (Soviet-style collective apartment courtyard) Builder (Idempotent):
    /// Imports & assembles the 6 Blender 5.2 FBX models (KTT_ChuongCop_Cage, KTT_OutdoorStaircase, KTT_CorrugatedAwning,
    /// KTT_ShutterWindow, KTT_BreezeBlockGrille, KTT_BepThanToOng) and 4 weathered 2004 Hanoi textures (lime-washed
    /// rain-streaked plaster, mossy concrete courtyard slabs, rusted fibro-cement roofs, and Tổ Dân Phố chalkboard)
    /// into Sân Xóm Trọ Bà Sáu & upper floors of Ngõ 199 without breaking any Room 404/405 doorways or triggers.
    /// </summary>
    public static class KhuTapThe1980Builder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string ModelDir = "Assets/Art/Models_TapThe2004";
        private const string TexDir = "Assets/Art/Textures_TapThe2004";
        private const string MatDir = "Assets/Materials/TapThe2004";

        private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        [MenuItem("SiTu8X/Assemble Hanoi Khu Tập Thể 1980s-2004 Architecture")]
        public static void ApplyAll()
        {
            Mats.Clear();
            EnsureDirectory(MatDir);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureTexturesAndModels();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) throw new Exception("World_Ngo199_Greybox missing!");

            var host = UnityEngine.Object.FindAnyObjectByType<GameStateHost>();
            GameObject playerGo = GameObject.Find("Player");
            Transform playerTf = playerGo != null ? playerGo.transform : null;

            // Remove old KTT assembly root for 100% idempotent rebuild
            Transform oldKtt = world.transform.Find("KhuTapThe2004_Root");
            if (oldKtt != null) UnityEngine.Object.DestroyImmediate(oldKtt.gameObject);

            // Hide legacy simple upper wings from Ngo199LivingCityBuilder so our detailed 3-story Khu Tập Thể takes over cleanly
            HideIfFound(world.transform, "LivingCity2004_Root/Architecture_Hanoi2004/XomTro_WestUpperWing");
            HideIfFound(world.transform, "LivingCity2004_Root/Architecture_Hanoi2004/XomTro_WestRoofTin");
            HideIfFound(world.transform, "LivingCity2004_Root/Architecture_Hanoi2004/XomTro_EastUpperWing");
            HideIfFound(world.transform, "LivingCity2004_Root/Architecture_Hanoi2004/XomTro_EastRoofTin");

            GameObject kttRoot = new GameObject("KhuTapThe2004_Root");
            kttRoot.transform.SetParent(world.transform, false);

            // Build URP textured materials
            Material matLimeWall = BuildTexturedMat("KTT_WeatheredLimeWall", "tex_ktt_limewall_stained.png", new Vector2(3f, 1.4f), 0.08f);
            Material matLimeUpper = BuildTexturedMat("KTT_WeatheredLimeUpper", "tex_ktt_limewall_stained.png", new Vector2(5f, 2f), 0.08f);
            Material matConcreteFloor = BuildTexturedMat("KTT_CourtyardConcrete", "tex_ktt_courtyard_concrete.png", new Vector2(9f, 9f), 0.12f);
            Material matFibroRoof = BuildTexturedMat("KTT_FibroRustedRoof", "tex_ktt_fibro_roof.png", new Vector2(3f, 2f), 0.10f);
            Material matChalkboard = BuildTexturedMat("KTT_ChalkboardToDanPho", "tex_ktt_chalkboard_todanpho.png", Vector2.one, 0.15f);

            Material matIronCage = BuildColorMat("KTT_IronBlueRust", new Color32(0x3A, 0x5C, 0x6E, 0xFF), 0.28f, 0.35f);
            Material matIronRustAlt = BuildColorMat("KTT_IronGreenRust", new Color32(0x3D, 0x5A, 0x48, 0xFF), 0.25f, 0.30f);
            Material matCementGrey = BuildColorMat("KTT_CementGrey", new Color32(0x8C, 0x88, 0x7E, 0xFF), 0.10f);
            Material matWoodDoor = BuildColorMat("KTT_OldGreenWoodDoor", new Color32(0x2B, 0x5C, 0x42, 0xFF), 0.20f);
            Material matWoodFrame = BuildColorMat("KTT_DarkWoodFrame", new Color32(0x42, 0x2E, 0x1E, 0xFF), 0.18f);
            Material matBrickOld = BuildColorMat("KTT_MossyRedBrick", new Color32(0x8E, 0x4A, 0x36, 0xFF), 0.12f);
            Material matTerracotta = BuildColorMat("KTT_TerracottaPot", new Color32(0xA6, 0x4E, 0x34, 0xFF), 0.16f);
            Material matFoliage = BuildColorMat("KTT_FoliageGreen", new Color32(0x35, 0x66, 0x2E, 0xFF), 0.15f);
            Material matStoveGrey = BuildColorMat("KTT_StoveMetal", new Color32(0x5A, 0x66, 0x6A, 0xFF), 0.32f, 0.4f);
            Material matCoalClay = BuildColorMat("KTT_CoalBriquette", new Color32(0x6E, 0x4A, 0x38, 0xFF), 0.05f);
            Material matAluminum = BuildColorMat("KTT_AluminumKettle", new Color32(0xC6, 0xCC, 0xD0, 0xFF), 0.58f, 0.75f);
            Material matEmber = BuildColorMat("KTT_EmberGlow", new Color32(0xE8, 0x4E, 0x18, 0xFF), 0.3f);
            Material matBasinRed = BuildColorMat("KTT_PlasticRed", new Color32(0xC4, 0x32, 0x2C, 0xFF), 0.35f);
            Material matBasinBlue = BuildColorMat("KTT_PlasticBlue", new Color32(0x28, 0x60, 0x9E, 0xFF), 0.35f);

            // 1. Apply Weathered Mossy Concrete & Stained Lime-Plaster to Zone 2 Courtyard Floor & Walls
            Transform zone2 = world.transform.Find("Zone2_SanXomTro");
            if (zone2 != null)
            {
                ApplyMatToChild(zone2, "Ground_Courtyard", matConcreteFloor);
                string[] courtWalls =
                {
                    "Wall_CourtFrontL", "Wall_CourtFrontR",
                    "Wall_CourtLeft_A", "Wall_CourtLeft_B", "Wall_CourtLeft_Lintel",
                    "Wall_CourtRight_A", "Wall_CourtRight_B", "Wall_CourtRight_Lintel",
                    "Wall_CourtBack"
                };
                foreach (string wn in courtWalls) ApplyMatToChild(zone2, wn, matLimeWall);
            }

            // Load our 6 Blender 5.2 FBX prefabs
            GameObject pChuongCop = LoadModel("KTT_ChuongCop_Cage.fbx");
            GameObject pStaircase = LoadModel("KTT_OutdoorStaircase.fbx");
            GameObject pAwning = LoadModel("KTT_CorrugatedAwning.fbx");
            GameObject pWindow = LoadModel("KTT_ShutterWindow.fbx");
            GameObject pBreeze = LoadModel("KTT_BreezeBlockGrille.fbx");
            GameObject pBepThan = LoadModel("KTT_BepThanToOng.fbx");

            // 2. Build 3-Story Soviet-Hanoi Collective Blocks (Dãy A4 Tây, Dãy B4 Đông, Dãy C4 Bắc)
            // West Block A4 (behind x = -12.0, z = 86..112)
            BuildCollectiveWing3F(
                kttRoot.transform, "DayA4_West",
                wingCenter: new Vector3(-15.5f, 0f, 99.0f),
                wingLength: 26.0f,
                facingYaw: 90f, // Faces East (+X) into courtyard
                corridorFrontXOrZ: -10.3f,
                isAlongZ: true,
                matLimeUpper, matCementGrey, matFibroRoof, matIronCage, matIronRustAlt,
                pChuongCop, pWindow, pBreeze);

            // East Block B4 (behind x = +12.0, z = 86..112)
            BuildCollectiveWing3F(
                kttRoot.transform, "DayB4_East",
                wingCenter: new Vector3(15.5f, 0f, 99.0f),
                wingLength: 26.0f,
                facingYaw: -90f, // Faces West (-X) into courtyard
                corridorFrontXOrZ: 10.3f,
                isAlongZ: true,
                matLimeUpper, matCementGrey, matFibroRoof, matIronRustAlt, matIronCage,
                pChuongCop, pWindow, pBreeze);

            // North Block C4 (behind z = 112.0, x = -12..+12)
            BuildCollectiveWing3F(
                kttRoot.transform, "DayC4_North",
                wingCenter: new Vector3(0f, 0f, 115.6f),
                wingLength: 24.4f,
                facingYaw: 180f, // Faces South (-Z) into courtyard
                corridorFrontXOrZ: 110.3f,
                isAlongZ: false,
                matLimeUpper, matCementGrey, matFibroRoof, matIronCage, matIronRustAlt,
                pChuongCop, pWindow, pBreeze);

            // 3. Place 2 Authentic Exterior Concrete Staircases ("Cầu thang bộ tập thể đá mài")
            PlaceModel(kttRoot.transform, pStaircase, "Staircase_NW_BlockA4",
                new Vector3(-9.35f, 0f, 106.6f), 0f, Vector3.one,
                new[] { matLimeWall, matCementGrey });

            PlaceModel(kttRoot.transform, pStaircase, "Staircase_SE_BlockB4",
                new Vector3(9.35f, 0f, 91.4f), 180f, Vector3.one,
                new[] { matLimeWall, matCementGrey });

            // 4. Ground-Floor Room Doors (P.401, P.402, P.403 Tuấn & Linh, P.404, P.405), Windows & Bếp Than Tổ Ong!
            Material[] windowMats = { matWoodFrame, matWoodDoor, matIronCage, matCementGrey };
            Material[] stoveMats = { matStoveGrey, matCoalClay, matAluminum, matEmber };

            // West veranda rooms: P.401 (z=90.5) & P.405 (open doorway at z=99.0, add shutter window at z=94.5 & z=103.2)
            BuildFalseCollectiveDoor(kttRoot.transform, "Door_P401", "P.401", new Vector3(-11.72f, 0f, 90.2f), 90f, matWoodFrame, matWoodDoor);
            PlaceModel(kttRoot.transform, pWindow, "Win_P401", new Vector3(-11.72f, 1.05f, 92.6f), 90f, Vector3.one, windowMats);
            PlaceModel(kttRoot.transform, pWindow, "Win_P405_Front", new Vector3(-11.72f, 1.05f, 95.8f), 90f, Vector3.one, windowMats);
            PlaceModel(kttRoot.transform, pBepThan, "BepThan_P401", new Vector3(-10.8f, 0f, 91.4f), 70f, Vector3.one, stoveMats);

            // North veranda room: P.402 (Anh 402 kết ấn Naruto! z=111.72, x=-3.2)
            BuildFalseCollectiveDoor(kttRoot.transform, "Door_P402", "P.402", new Vector3(-3.2f, 0f, 111.72f), 180f, matWoodFrame, matWoodDoor);
            PlaceModel(kttRoot.transform, pWindow, "Win_P402", new Vector3(-0.6f, 1.05f, 111.72f), 180f, Vector3.one, windowMats);
            PlaceModel(kttRoot.transform, pBepThan, "BepThan_P402", new Vector3(-4.4f, 0f, 110.8f), 160f, Vector3.one, stoveMats);

            // East veranda rooms: P.403 (Tuấn & Linh's room right next to Tùng's P.404! z=106.2) + P.404 shutter window (z=95.6)
            BuildFalseCollectiveDoor(kttRoot.transform, "Door_P403_TuanLinh", "P.403", new Vector3(11.72f, 0f, 106.2f), -90f, matWoodFrame, matWoodDoor);
            PlaceModel(kttRoot.transform, pWindow, "Win_P403", new Vector3(11.72f, 1.05f, 103.6f), -90f, Vector3.one, windowMats);
            PlaceModel(kttRoot.transform, pWindow, "Win_P404_Front", new Vector3(11.72f, 1.05f, 95.6f), -90f, Vector3.one, windowMats);
            PlaceModel(kttRoot.transform, pBepThan, "BepThan_P403", new Vector3(10.85f, 0f, 104.8f), -110f, Vector3.one, stoveMats);

            // 5. Communal Courtyard Centerpieces:
            // A) Brick-bordered Old Courtyard Banyan Tree + Stone Xiangqi Chess Table & 2 Retired Uncles playing cờ tướng!
            BuildCourtyardTreeAndChessCorner(kttRoot.transform, new Vector3(2.8f, 0f, 96.8f), matBrickOld, matWoodFrame, matFoliage, matCementGrey, host, playerTf);

            // B) Communal Fibro-Roofed Water Tank Shed ("Bể nước tập thể") + Plastic Washbasins
            PlaceModel(kttRoot.transform, pAwning, "WaterTank_FibroRoof", new Vector3(6.8f, 2.35f, 107.2f), 180f, new Vector3(1.05f, 1f, 1.15f),
                new[] { matFibroRoof, matIronCage });
            CreateVisualCylinder(kttRoot.transform, "WashBasin_Red", new Vector3(5.2f, 0.12f, 108.4f), new Vector3(0.58f, 0.12f, 0.58f), matBasinRed);
            CreateVisualCylinder(kttRoot.transform, "WashBasin_Blue", new Vector3(8.6f, 0.10f, 106.4f), new Vector3(0.50f, 0.10f, 0.50f), matBasinBlue);

            // C) Collective Bicycle Shed + "BẢNG TIN TỔ DÂN PHỐ" Chalkboard right inside Courtyard Entrance Left (-6.8, 0, 88.2)
            PlaceModel(kttRoot.transform, pAwning, "BikeShed_FibroRoof", new Vector3(-6.8f, 2.75f, 87.3f), 0f, new Vector3(1.1f, 1f, 1.15f),
                new[] { matFibroRoof, matIronCage });
            GameObject boardQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            boardQuad.name = "BangTin_ToDanPho_Chalkboard";
            boardQuad.transform.SetParent(kttRoot.transform, false);
            boardQuad.transform.position = new Vector3(-6.8f, 1.62f, 86.32f);
            boardQuad.transform.eulerAngles = new Vector3(0f, 180f, 0f); // Faces North (+Z) into courtyard!
            boardQuad.transform.localScale = new Vector3(2.35f, 1.48f, 1f);
            UnityEngine.Object.DestroyImmediate(boardQuad.GetComponent<Collider>());
            boardQuad.GetComponent<Renderer>().sharedMaterial = matChalkboard;

            // Also place a second Chalkboard facing South right beside the entrance gate (z=85.68) so players approaching the gate can read it too!
            GameObject outerBoard = GameObject.CreatePrimitive(PrimitiveType.Quad);
            outerBoard.name = "BangTin_ToDanPho_OuterGate";
            outerBoard.transform.SetParent(kttRoot.transform, false);
            outerBoard.transform.position = new Vector3(4.8f, 1.65f, 85.68f);
            outerBoard.transform.eulerAngles = Vector3.zero; // Faces South (-Z) toward approaching player in Ngõ 199!
            outerBoard.transform.localScale = new Vector3(2.2f, 1.38f, 1f);
            UnityEngine.Object.DestroyImmediate(outerBoard.GetComponent<Collider>());
            outerBoard.GetComponent<Renderer>().sharedMaterial = matChalkboard;

            // D) Courtyard Concrete Drainage Trench Grate ("Rãnh thoát nước sân tập thể")
            for (float z = 88.5f; z <= 109.5f; z += 3.0f)
            {
                CreateVisualBox(kttRoot.transform, $"DrainGrate_{z:F0}", new Vector3(-0.6f, 0.01f, z), new Vector3(0.42f, 0.02f, 2.85f), matIronCage);
            }

            // 6. Add Iconic Protruding "Chuồng Cọp" Cages & Shutter Windows on Upper Floors along Ngõ 199 Too!
            float[] ngoChuongCopZ = { 26f, 40f, 65f, 77f };
            for (int i = 0; i < ngoChuongCopZ.Length; i++)
            {
                float cz = ngoChuongCopZ[i];
                PlaceModel(kttRoot.transform, pChuongCop, $"Ngo_ChuongCop_L_{i}",
                    new Vector3(-6.15f, 3.45f + (i % 2) * 3.1f, cz), 90f, new Vector3(0.92f, 0.92f, 0.92f),
                    new[] { i % 2 == 0 ? matIronCage : matIronRustAlt, matFibroRoof, matCementGrey, matTerracotta, matFoliage });

                PlaceModel(kttRoot.transform, pChuongCop, $"Ngo_ChuongCop_R_{i}",
                    new Vector3(6.15f, 3.55f + ((i + 1) % 2) * 3.1f, cz + 3.5f), -90f, new Vector3(0.92f, 0.92f, 0.92f),
                    new[] { i % 2 == 0 ? matIronRustAlt : matIronCage, matFibroRoof, matCementGrey, matTerracotta, matFoliage });
            }

            // Point SceneView directly into the transformed Hanoi Khu Tập Thể Courtyard
            var sv = SceneView.lastActiveSceneView;
            if (sv != null)
            {
                sv.LookAt(new Vector3(0f, 3.2f, 99f), Quaternion.Euler(14f, -15f, 0f), 18f);
                sv.Repaint();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[KhuTapThe1980Builder] Assembled authentic 3-story Hanoi Khu Tập Thể courtyard (Chuồng Cọp cages, outdoor concrete stairs, breeze blocks, bếp than tổ ong, banyan chess corner & Tổ Dân Phố chalkboard).");
        }

        private static void BuildCollectiveWing3F(
            Transform parent,
            string name,
            Vector3 wingCenter,
            float wingLength,
            float facingYaw,
            float corridorFrontXOrZ,
            bool isAlongZ,
            Material matLimeUpper,
            Material matCement,
            Material matFibro,
            Material matCageA,
            Material matCageB,
            GameObject pChuongCop,
            GameObject pWindow,
            GameObject pBreeze)
        {
            Transform wing = new GameObject(name).transform;
            wing.SetParent(parent, false);

            // Upper 2nd & 3rd floor main apartment block (y = 4.5 .. 10.6m)
            Vector3 blockSize = isAlongZ ? new Vector3(6.6f, 6.2f, wingLength) : new Vector3(wingLength, 6.2f, 6.6f);
            CreateVisualBox(wing, "UpperApartmentMass_2F_3F", new Vector3(wingCenter.x, 7.6f, wingCenter.z), blockSize, matLimeUpper);

            // Sloped fibro-cement roof cap
            Vector3 roofSize = isAlongZ ? new Vector3(7.4f, 0.25f, wingLength + 0.6f) : new Vector3(wingLength + 0.6f, 0.25f, 7.4f);
            CreateVisualBox(wing, "TopRoofSlab", new Vector3(wingCenter.x, 10.8f, wingCenter.z), roofSize, matFibro);

            // 2nd-floor cantilevered concrete walkway slab + ground-floor colonnade pillars + breeze-block parapet!
            Vector3 walkwayPos = isAlongZ
                ? new Vector3((corridorFrontXOrZ + (facingYaw > 0 ? -0.95f : 0.95f)), 3.35f, wingCenter.z)
                : new Vector3(wingCenter.x, 3.35f, corridorFrontXOrZ + 0.95f);
            Vector3 walkwaySize = isAlongZ ? new Vector3(1.9f, 0.22f, wingLength - 0.8f) : new Vector3(wingLength - 0.8f, 0.22f, 1.9f);
            CreateVisualBox(wing, "Corridor2F_Slab", walkwayPos, walkwaySize, matCement);

            // Low concrete railing + breeze-block ventilation grilles along 2F corridor
            Vector3 railPos = isAlongZ
                ? new Vector3(corridorFrontXOrZ, 3.88f, wingCenter.z)
                : new Vector3(wingCenter.x, 3.88f, corridorFrontXOrZ);
            Vector3 railSize = isAlongZ ? new Vector3(0.14f, 0.88f, wingLength - 1.2f) : new Vector3(wingLength - 1.2f, 0.88f, 0.14f);
            CreateVisualBox(wing, "Corridor2F_Parapet", railPos, railSize, matLimeUpper);

            // Colonnade pillars on ground floor (skipping z = 99.0 doorway zone so Rooms 404/405 stay wide open!)
            int numSpans = 5;
            for (int i = 0; i <= numSpans; i++)
            {
                float offset = -wingLength * 0.42f + i * (wingLength * 0.84f / numSpans);
                Vector3 pillarPos = isAlongZ
                    ? new Vector3(corridorFrontXOrZ, 1.65f, wingCenter.z + offset)
                    : new Vector3(wingCenter.x + offset, 1.65f, corridorFrontXOrZ);

                if (isAlongZ && Mathf.Abs(pillarPos.z - 99.0f) < 2.2f) continue; // Keep Room 404/405 entrances clear!
                CreateSolidBox(wing, $"VerandaPillar_{i}", pillarPos, new Vector3(0.32f, 3.3f, 0.32f), matCement);
            }

            // Protruding "Chuồng Cọp" cages on 2nd & 3rd floors (staggered heights & widths for authentic organic Hanoi look!)
            Material matTerracotta = Mats["KTT_TerracottaPot"];
            Material matFoliage = Mats["KTT_FoliageGreen"];
            float[] cageOffsets = { -8.2f, -2.6f, 3.1f, 8.4f };
            for (int c = 0; c < cageOffsets.Length; c++)
            {
                float off = cageOffsets[c];
                if (Mathf.Abs(off) > wingLength * 0.44f) continue;

                // 3rd floor Chuồng Cọp
                float y3 = 7.45f + (c % 2) * 0.12f;
                float frontCoord = isAlongZ
                    ? (corridorFrontXOrZ + (facingYaw > 0 ? -0.35f : 0.35f))
                    : (corridorFrontXOrZ + 0.35f);
                Vector3 cPos3 = isAlongZ
                    ? new Vector3(frontCoord, y3, wingCenter.z + off)
                    : new Vector3(wingCenter.x + off, y3, frontCoord);

                PlaceModel(wing, pChuongCop, $"ChuongCop_3F_{c}", cPos3, facingYaw,
                    new Vector3(0.95f + (c % 2) * 0.12f, 1.0f, 1.0f + (c % 3) * 0.12f),
                    new[] { c % 2 == 0 ? matCageA : matCageB, matFibro, matCement, matTerracotta, matFoliage });

                // Staggered 2nd floor Chuồng Cọp on alternating bays + Breeze-block grilles in between!
                if (c % 2 == 1)
                {
                    Vector3 cPos2 = new Vector3(cPos3.x, 4.35f, cPos3.z);
                    PlaceModel(wing, pChuongCop, $"ChuongCop_2F_{c}", cPos2, facingYaw,
                        new Vector3(0.90f, 0.94f, 0.90f),
                        new[] { matCageB, matFibro, matCement, matTerracotta, matFoliage });
                }
                else if (pBreeze != null)
                {
                    Vector3 bPos = isAlongZ
                        ? new Vector3(corridorFrontXOrZ, 5.25f, wingCenter.z + off)
                        : new Vector3(wingCenter.x + off, 5.25f, corridorFrontXOrZ);
                    PlaceModel(wing, pBreeze, $"BreezeGrille_2F_{c}", bPos, facingYaw, Vector3.one, new[] { matCement });
                }
            }
        }

        private static void BuildFalseCollectiveDoor(
            Transform parent,
            string name,
            string roomCode,
            Vector3 pos,
            float yaw,
            Material frameMat,
            Material doorMat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.eulerAngles = new Vector3(0f, yaw, 0f);

            CreateVisualBox(root.transform, "Frame", new Vector3(0f, 1.12f, 0f), new Vector3(1.12f, 2.24f, 0.10f), frameMat);
            CreateVisualBox(root.transform, "DoorLeaf", new Vector3(0f, 1.08f, 0.03f), new Vector3(0.96f, 2.12f, 0.08f), doorMat);

            // Little red-and-white collective room number plaque ("P.403")
            GameObject plaque = CreateVisualBox(root.transform, "NumberPlaque", new Vector3(0f, 1.78f, 0.08f), new Vector3(0.36f, 0.16f, 0.02f),
                Mats["KTT_PlasticBlue"]);
            GameObject txtGo = new GameObject("RoomNumTMP");
            txtGo.transform.SetParent(plaque.transform, false);
            txtGo.transform.localPosition = new Vector3(0f, 0f, 0.6f);
            txtGo.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            txtGo.transform.localScale = new Vector3(0.28f, 0.62f, 1f);
            var tmp = txtGo.AddComponent<TextMeshPro>();
            tmp.text = roomCode;
            tmp.fontSize = 3.2f;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
        }

        private static void BuildCourtyardTreeAndChessCorner(
            Transform parent,
            Vector3 pos,
            Material brickMat,
            Material trunkMat,
            Material leafMat,
            Material stoneMat,
            GameStateHost host,
            Transform playerTf)
        {
            GameObject corner = new GameObject("KTT_BanyanAndChessCorner");
            corner.transform.SetParent(parent, false);
            corner.transform.position = pos;

            // Low octagonal/square mossy brick planter ring around old banyan tree
            CreateSolidBox(corner.transform, "Planter_N", new Vector3(0f, 0.24f, 1.15f), new Vector3(2.5f, 0.48f, 0.24f), brickMat);
            CreateSolidBox(corner.transform, "Planter_S", new Vector3(0f, 0.24f, -1.15f), new Vector3(2.5f, 0.48f, 0.24f), brickMat);
            CreateSolidBox(corner.transform, "Planter_E", new Vector3(1.15f, 0.24f, 0f), new Vector3(0.24f, 0.48f, 2.06f), brickMat);
            CreateSolidBox(corner.transform, "Planter_W", new Vector3(-1.15f, 0.24f, 0f), new Vector3(0.24f, 0.48f, 2.06f), brickMat);

            // Spreading old tree trunk & lush multi-tiered canopy shading the collective courtyard
            CreateSolidBox(corner.transform, "OldTrunk", new Vector3(0f, 2.2f, 0f), new Vector3(0.62f, 4.4f, 0.62f), trunkMat);
            CreateVisualSphere(corner.transform, "CanopyCenter", new Vector3(0f, 4.8f, 0f), new Vector3(5.8f, 2.6f, 5.8f), leafMat);
            CreateVisualSphere(corner.transform, "CanopyBranch1", new Vector3(1.8f, 4.3f, 1.2f), new Vector3(3.8f, 2.0f, 3.8f), leafMat);
            CreateVisualSphere(corner.transform, "CanopyBranch2", new Vector3(-1.6f, 4.4f, -1.1f), new Vector3(3.6f, 2.0f, 3.6f), leafMat);

            // Terrazzo stone Xiangqi chess table ("Bàn đá mài đánh cờ tướng") + 2 stone stools + 2 retired uncles!
            Vector3 tblPos = pos + new Vector3(2.15f, 0f, -0.4f);
            CreateSolidBox(corner.transform, "StoneChessTable", new Vector3(2.15f, 0.34f, -0.4f), new Vector3(0.85f, 0.68f, 0.85f), stoneMat);
            CreateVisualBox(corner.transform, "StoneStool_A", new Vector3(2.15f, 0.20f, -1.12f), new Vector3(0.36f, 0.40f, 0.36f), stoneMat);
            CreateVisualBox(corner.transform, "StoneStool_B", new Vector3(2.15f, 0.20f, 0.32f), new Vector3(0.36f, 0.40f, 0.36f), stoneMat);

            SpawnSeatedChessUncle(corner.transform, "BacGia_DanhCo_A", tblPos + new Vector3(0f, 0f, -0.72f), 0f,
                new Color32(0xD8, 0xD4, 0xC8, 0xFF), host, playerTf);
            SpawnSeatedChessUncle(corner.transform, "BacGia_DanhCo_B", tblPos + new Vector3(0f, 0f, 0.72f), 180f,
                new Color32(0x5E, 0x6E, 0x58, 0xFF), host, playerTf);
        }

        private static void SpawnSeatedChessUncle(
            Transform parent,
            string name,
            Vector3 worldPos,
            float yaw,
            Color32 shirtColor,
            GameStateHost host,
            Transform playerTf)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.eulerAngles = new Vector3(0f, yaw, 0f);

            Material skin = BuildColorMat("KTT_Skin", new Color32(0xDC, 0xAE, 0x86, 0xFF), 0.15f);
            Material shirt = BuildColorMat($"KTT_UncleShirt_{shirtColor.r}", shirtColor, 0.15f);
            Material pants = BuildColorMat("KTT_UnclePants", new Color32(0x2E, 0x32, 0x3A, 0xFF), 0.15f);
            Material hair = BuildColorMat("KTT_GreyHair", new Color32(0xB4, 0xB4, 0xB8, 0xFF), 0.15f);

            Transform pelvis = new GameObject("Pelvis").transform;
            pelvis.SetParent(go.transform, false);
            pelvis.localPosition = new Vector3(0f, 0.88f, 0f);

            Transform torso = new GameObject("Torso").transform;
            torso.SetParent(pelvis, false);
            CreateVisualBox(torso, "TorsoMesh", new Vector3(0f, 0.28f, 0f), new Vector3(0.40f, 0.52f, 0.24f), shirt);

            Transform head = new GameObject("Head").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, 0.56f, 0f);
            CreateVisualSphere(head, "HeadMesh", new Vector3(0f, 0.14f, 0f), new Vector3(0.24f, 0.26f, 0.24f), skin);
            CreateVisualSphere(head, "HairMesh", new Vector3(0f, 0.20f, -0.02f), new Vector3(0.25f, 0.18f, 0.25f), hair);

            Transform armL = new GameObject("ArmL").transform;
            armL.SetParent(torso, false);
            armL.localPosition = new Vector3(-0.25f, 0.46f, 0f);
            CreateVisualBox(armL, "Mesh", new Vector3(0f, -0.22f, 0f), new Vector3(0.10f, 0.44f, 0.10f), skin);

            Transform armR = new GameObject("ArmR").transform;
            armR.SetParent(torso, false);
            armR.localPosition = new Vector3(0.25f, 0.46f, 0f);
            CreateVisualBox(armR, "Mesh", new Vector3(0f, -0.22f, 0f), new Vector3(0.10f, 0.44f, 0.10f), skin);

            Transform legL = new GameObject("LegL").transform;
            legL.SetParent(pelvis, false);
            legL.localPosition = new Vector3(-0.11f, 0f, 0f);
            CreateVisualBox(legL, "Mesh", new Vector3(0f, -0.38f, 0f), new Vector3(0.15f, 0.74f, 0.15f), pants);

            Transform legR = new GameObject("LegR").transform;
            legR.SetParent(pelvis, false);
            legR.localPosition = new Vector3(0.11f, 0f, 0f);
            CreateVisualBox(legR, "Mesh", new Vector3(0f, -0.38f, 0f), new Vector3(0.15f, 0.74f, 0.15f), pants);

            var rig = go.AddComponent<ArticulatedCharacterRig>();
            rig.BindPivots(pelvis, torso, head, armL, armR, legL, legR, yaw * 0.03f);
            rig.CurrentPose = DailyActivityPose.SittingTea;

            var routine = go.AddComponent<AmbientNpcRoutine>();
            routine.ConfigureRoutine(host, playerTf, rig, new[] { worldPos }, new[] { DailyActivityPose.SittingTea },
                new[] { 12f }, new[] { yaw }, 0f, true, facePlayer: false);
        }

        private static GameObject PlaceModel(
            Transform parent,
            GameObject prefab,
            string instanceName,
            Vector3 pos,
            float yaw,
            Vector3 scale,
            Material[] overrideMats)
        {
            if (prefab == null) return null;
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = instanceName;
            inst.transform.position = pos;
            inst.transform.eulerAngles = new Vector3(0f, yaw, 0f);
            inst.transform.localScale = scale;

            if (overrideMats != null && overrideMats.Length > 0)
            {
                var renderers = inst.GetComponentsInChildren<Renderer>(includeInactive: true);
                foreach (var r in renderers)
                {
                    int slotCount = r.sharedMaterials.Length;
                    var arr = new Material[slotCount];
                    for (int i = 0; i < slotCount; i++)
                    {
                        arr[i] = overrideMats[Mathf.Min(i, overrideMats.Length - 1)];
                    }
                    r.sharedMaterials = arr;
                }
            }
            return inst;
        }

        private static GameObject LoadModel(string fileName)
        {
            string path = $"{ModelDir}/{fileName}";
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null) throw new Exception($"Failed to load Khu Tập Thể FBX model at {path}");
            return asset;
        }

        private static void ConfigureTexturesAndModels()
        {
            string[] texFiles =
            {
                "tex_ktt_limewall_stained.png",
                "tex_ktt_courtyard_concrete.png",
                "tex_ktt_fibro_roof.png",
                "tex_ktt_chalkboard_todanpho.png"
            };
            foreach (string tf in texFiles)
            {
                string p = $"{TexDir}/{tf}";
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                if (ti != null)
                {
                    bool isBoard = tf.Contains("chalkboard");
                    ti.textureType = TextureImporterType.Default;
                    ti.wrapMode = isBoard ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                    ti.maxTextureSize = 1024;
                    ti.SaveAndReimport();
                }
            }

            string[] fbxFiles =
            {
                "KTT_ChuongCop_Cage.fbx",
                "KTT_OutdoorStaircase.fbx",
                "KTT_CorrugatedAwning.fbx",
                "KTT_ShutterWindow.fbx",
                "KTT_BreezeBlockGrille.fbx",
                "KTT_BepThanToOng.fbx"
            };
            foreach (string mf in fbxFiles)
            {
                string p = $"{ModelDir}/{mf}";
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
                var mi = AssetImporter.GetAtPath(p) as ModelImporter;
                if (mi != null)
                {
                    mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                    mi.addCollider = mf.Contains("Staircase"); // Solid walkable stairs!
                    mi.SaveAndReimport();
                }
            }
        }

        private static Material BuildTexturedMat(string name, string texFile, Vector2 tiling, float smoothness)
        {
            if (Mats.TryGetValue(name, out Material cached) && cached != null) return cached;

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/{texFile}");
            string path = $"{MatDir}/Mat_{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", tiling); }
            if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", tex); mat.SetTextureScale("_MainTex", tiling); }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            Mats[name] = mat;
            return mat;
        }

        private static Material BuildColorMat(string name, Color32 col, float smoothness, float metallic = 0f)
        {
            if (Mats.TryGetValue(name, out Material cached) && cached != null) return cached;

            string path = $"{MatDir}/Mat_{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
            Mats[name] = mat;
            return mat;
        }

        private static void ApplyMatToChild(Transform parent, string childName, Material mat)
        {
            Transform t = parent.Find(childName);
            if (t == null) return;
            var r = t.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
        }

        private static void HideIfFound(Transform root, string relPath)
        {
            Transform t = root.Find(relPath);
            if (t != null) t.gameObject.SetActive(false);
        }

        private static GameObject CreateSolidBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateVisualBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = CreateSolidBox(parent, name, localPos, scale, mat);
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject CreateVisualSphere(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateVisualCylinder(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void EnsureDirectory(string dir)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }
    }
}
