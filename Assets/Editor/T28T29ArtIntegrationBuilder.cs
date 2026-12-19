using System;
using System.IO;
using SiTu8X.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// M4a (T28 & T29) Art Integration Builder (Idempotent):
    /// 1) Configures all 11 T28 Vietnamese 2004 textures (Assets/Art/Textures2004/*.png) and 7 T29 Opening slides
    ///    (Assets/Art/Opening/*.png) as high-clarity Sprites.
    /// 2) Wires all 7 Opening Sprites into OpeningCanvasController.frameSprites in Ngo199.unity.
    /// 3) Adds & wires DocumentImage inside InspectCanvas and binds all 9 inspectable document Sprites into
    ///    InspectCanvasController.documentTextures.
    /// 4) Creates URP textured materials and attaches crisp 3D poster/sign quads on Ngo199 world props
    ///    (Cột điện 3 layers incl. Khoan cắt bê tông, Biển nội quy, Cầm đồ Chú Tám, Sổ nợ Bà Ba, Giấy cầu dao).
    /// </summary>
    public static class T28T29ArtIntegrationBuilder
    {
        private const string ScenePath = "Assets/Scenes/Ngo199.unity";
        private const string OpeningDir = "Assets/Art/Opening";
        private const string Tex2004Dir = "Assets/Art/Textures2004";
        private const string MatDir = "Assets/Materials/Art2004";

        private static readonly string[] OpeningFiles =
        {
            "opening_01_home_lamp.png",
            "opening_02_kitchen_jar.png",
            "opening_03_mydinh_bus.png",
            "opening_04_storm_speaker.png",
            "opening_05_money_note.png",
            "opening_06_sunday_promise.png",
            "opening_07_xeom_circle.png"
        };

        private static readonly (string DocId, string FileName)[] InspectDocumentMappings =
        {
            ("item_address_note", "tex_address_note.png"),
            ("item_flyer_room", "tex_flyer_room.png"),
            ("item_flyer_lo99", "tex_flyer_lo99.png"),
            ("doc_rules_xomtro", "tex_rules_xomtro.png"),
            ("doc_baba_ledger", "tex_baba_ledger.png"),
            ("doc_breaker_note", "tex_breaker_note.png"),
            ("item_math_test", "tex_math_test.png"),
            ("item_letter", "tex_ti_letter.png"),
            ("doc_mom_jar_note", "tex_mom_jar_note.png")
        };

        private static readonly string[] All11TextureFiles =
        {
            "tex_address_note.png",
            "tex_flyer_room.png",
            "tex_flyer_lo99.png",
            "tex_flyer_khoancat.png",
            "tex_rules_xomtro.png",
            "tex_sign_chutam.png",
            "tex_baba_ledger.png",
            "tex_breaker_note.png",
            "tex_math_test.png",
            "tex_ti_letter.png",
            "tex_mom_jar_note.png"
        };

        [MenuItem("SiTu8X/Apply T28 (11 Textures) + T29 (7 Opening Slides)")]
        public static void ApplyAll()
        {
            ConfigureSpriteImporters();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            WireOpeningSlides();
            WireInspectDocuments();
            Attach3DWorldPostersAndSigns();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            VerifyT28AndT29();
            Debug.Log("[T28T29Builder] Wired all 11 T28 Vietnamese 2004 textures + 7 T29 Opening slides into Ngo199.unity cleanly.");
        }

        private static void ConfigureSpriteImporters()
        {
            foreach (string file in OpeningFiles)
            {
                ConfigureSingleSprite($"{OpeningDir}/{file}");
            }
            foreach (string file in All11TextureFiles)
            {
                ConfigureSingleSprite($"{Tex2004Dir}/{file}");
            }
        }

        private static void ConfigureSingleSprite(string assetPath)
        {
            if (!File.Exists(assetPath))
                throw new Exception($"Missing required art asset: {assetPath}");

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; dirty = true; }
            if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
            if (importer.maxTextureSize < 2048) { importer.maxTextureSize = 2048; dirty = true; }
            if (importer.textureCompression != TextureImporterCompression.CompressedHQ)
            {
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                dirty = true;
            }
            if (dirty)
            {
                importer.SaveAndReimport();
            }
        }

        private static void WireOpeningSlides()
        {
            var opening = UnityEngine.Object.FindAnyObjectByType<OpeningCanvasController>();
            if (opening == null) throw new Exception("OpeningCanvasController not found in Ngo199.unity!");

            var so = new SerializedObject(opening);
            var spritesProp = so.FindProperty("frameSprites");
            if (spritesProp == null) throw new Exception("OpeningCanvasController.frameSprites property missing!");

            spritesProp.arraySize = OpeningFiles.Length;
            for (int i = 0; i < OpeningFiles.Length; i++)
            {
                string path = $"{OpeningDir}/{OpeningFiles[i]}";
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sp == null) throw new Exception($"Failed to load Opening Sprite at {path}");
                spritesProp.GetArrayElementAtIndex(i).objectReferenceValue = sp;
            }

            // Ensure frameArtBackground preserves 16:9 aspect cleanly
            var bgImg = so.FindProperty("frameArtBackground")?.objectReferenceValue as Image;
            if (bgImg != null)
            {
                bgImg.preserveAspect = true;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireInspectDocuments()
        {
            var inspect = UnityEngine.Object.FindAnyObjectByType<InspectCanvasController>();
            if (inspect == null) throw new Exception("InspectCanvasController not found in Ngo199.unity!");

            var so = new SerializedObject(inspect);
            var sheetRect = so.FindProperty("paperSheetRect")?.objectReferenceValue as RectTransform;
            if (sheetRect == null) throw new Exception("InspectCanvasController.paperSheetRect is null!");

            // Create or reuse DocumentImage inside paperSheetRect (below header badge/close button, above transcript box)
            Transform existingImg = sheetRect.Find("DocumentImage");
            GameObject imgGo;
            if (existingImg != null)
            {
                imgGo = existingImg.gameObject;
            }
            else
            {
                imgGo = new GameObject("DocumentImage", typeof(RectTransform), typeof(Image));
                imgGo.transform.SetParent(sheetRect, false);
            }

            var rt = imgGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(24f, 118f);   // Leave bottom clearance for optional [T] transcript box
            rt.offsetMax = new Vector2(-24f, -64f);  // Leave top clearance for header badge & [Esc] Đóng

            var docImg = imgGo.GetComponent<Image>();
            docImg.preserveAspect = true;
            docImg.raycastTarget = false;
            docImg.color = Color.white;

            // Keep DocumentImage behind header buttons & transcript box if needed, right after paper background
            imgGo.transform.SetSiblingIndex(1);

            so.FindProperty("documentImage").objectReferenceValue = docImg;

            var entriesProp = so.FindProperty("documentTextures");
            entriesProp.arraySize = InspectDocumentMappings.Length;
            for (int i = 0; i < InspectDocumentMappings.Length; i++)
            {
                string path = $"{Tex2004Dir}/{InspectDocumentMappings[i].FileName}";
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sp == null) throw new Exception($"Failed to load Inspect Sprite at {path}");

                SerializedProperty elem = entriesProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("documentId").stringValue = InspectDocumentMappings[i].DocId;
                elem.FindPropertyRelative("sprite").objectReferenceValue = sp;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Attach3DWorldPostersAndSigns()
        {
            if (!Directory.Exists(MatDir))
            {
                Directory.CreateDirectory(MatDir);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            if (world == null) return;

            Transform zone1 = world.transform.Find("Zone1_Ngo199");
            Transform zone4 = world.transform.Find("Zone4_Room404_CleanAndNight");

            // 1. Electric Pole (Prop_CotDien_ToRoi): 3 classic 2004 layered flyers (Khoan cắt bê tông, Phòng 300k, Lò đậu 99%)
            Transform pole = zone1 != null ? zone1.Find("Prop_CotDien_ToRoi") : null;
            if (pole != null)
            {
                AttachWorldQuad(pole, "Poster_KhoanCatBeTong", "tex_flyer_khoancat.png",
                    new Vector3(0.24f, 0.22f, -0.24f), new Vector3(0f, -35f, 0f), new Vector3(0.46f, 0.31f, 1f));
                AttachWorldQuad(pole, "Poster_PhongTro300k", "tex_flyer_room.png",
                    new Vector3(0.26f, -0.08f, -0.22f), new Vector3(0f, -45f, 2f), new Vector3(0.32f, 0.43f, 1f));
                AttachWorldQuad(pole, "Poster_LoDau99", "tex_flyer_lo99.png",
                    new Vector3(0.10f, -0.05f, -0.27f), new Vector3(0f, -15f, -3f), new Vector3(0.30f, 0.40f, 1f));
            }

            // 2. Xóm Trọ Rules Board (Prop_BangNoiQuy_Cong): Red-painted tin rules sign
            Transform rulesBoard = zone1 != null ? zone1.Find("Prop_BangNoiQuy_Cong") : null;
            if (rulesBoard != null)
            {
                AttachWorldQuad(rulesBoard, "Decal_NoiQuyXomTro", "tex_rules_xomtro.png",
                    new Vector3(0f, 0f, -0.12f), Vector3.zero, new Vector3(0.92f, 1.12f, 1f));
            }

            // 3. Chú Tám Pawnshop (Prop_Shop_ChuTam): Blue-and-gold 2004 tin signboard ("Lãi suất tình cảm")
            Transform chuTam = zone1 != null ? zone1.Find("Prop_Shop_ChuTam") : null;
            if (chuTam != null)
            {
                AttachWorldQuad(chuTam, "Board_CamDoChuTam", "tex_sign_chutam.png",
                    new Vector3(0.62f, 0.35f, 0f), new Vector3(0f, -90f, 0f), new Vector3(1.85f, 0.92f, 1f));
            }

            // 4. Bà Ba Tea Stall (NPC_BaBa_TraDa): Open debt ledger resting beside tea stall
            Transform baBa = zone1 != null ? zone1.Find("NPC_BaBa_TraDa") : null;
            if (baBa != null)
            {
                AttachWorldQuad(baBa, "Prop_SoNoBaBa", "tex_baba_ledger.png",
                    new Vector3(0.68f, -0.18f, -0.35f), new Vector3(68f, -35f, 0f), new Vector3(0.42f, 0.50f, 1f));
            }

            // 5. Room 404 Coil Stove (Use_CoilStove): Tí's breaker warning note taped on wall right above stove
            Transform stove = FindDescendant(zone4, "Use_CoilStove");
            if (stove != null)
            {
                AttachWorldQuad(stove, "Decal_GiayCauDao404", "tex_breaker_note.png",
                    new Vector3(0f, 0.72f, 0.35f), new Vector3(0f, 180f, 0f), new Vector3(0.56f, 0.40f, 1f));
            }
        }

        private static Transform FindDescendant(Transform root, string exactName)
        {
            if (root == null) return null;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform c = root.GetChild(i);
                if (c.name == exactName) return c;
                Transform nested = FindDescendant(c, exactName);
                if (nested != null) return nested;
            }
            return null;
        }

        private static void AttachWorldQuad(Transform parent, string name, string texFileName, Vector3 localPos, Vector3 localEuler, Vector3 worldSize)
        {
            Material mat = CreateOrUpdateArtMaterial(texFileName);

            Transform existing = parent.Find(name);
            GameObject quad;
            if (existing != null)
            {
                quad = existing.gameObject;
            }
            else
            {
                quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = name;
                quad.transform.SetParent(parent, false);
                var col = quad.GetComponent<Collider>();
                if (col != null) UnityEngine.Object.DestroyImmediate(col);
            }

            // Compensate for parent's non-unit localScale so poster dimensions match worldSize accurately
            Vector3 ps = parent.lossyScale;
            float sx = Mathf.Approximately(ps.x, 0f) ? worldSize.x : worldSize.x / ps.x;
            float sy = Mathf.Approximately(ps.y, 0f) ? worldSize.y : worldSize.y / ps.y;
            float sz = Mathf.Approximately(ps.z, 0f) ? 1f : 1f / ps.z;

            quad.transform.localPosition = new Vector3(
                Mathf.Approximately(ps.x, 0f) ? localPos.x : localPos.x / ps.x,
                Mathf.Approximately(ps.y, 0f) ? localPos.y : localPos.y / ps.y,
                Mathf.Approximately(ps.z, 0f) ? localPos.z : localPos.z / ps.z);
            quad.transform.localEulerAngles = localEuler;
            quad.transform.localScale = new Vector3(sx, sy, sz);

            var rend = quad.GetComponent<Renderer>();
            if (rend != null) rend.sharedMaterial = mat;
        }

        private static Material CreateOrUpdateArtMaterial(string texFileName)
        {
            string texPath = $"{Tex2004Dir}/{texFileName}";
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex == null) throw new Exception($"Failed to load Texture2D at {texPath}");

            string matName = "Mat_" + Path.GetFileNameWithoutExtension(texFileName);
            string matPath = $"{MatDir}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                                ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                                ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }

            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.12f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void VerifyT28AndT29()
        {
            // Verify all 11 T28 texture files exist and load cleanly
            foreach (string file in All11TextureFiles)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{Tex2004Dir}/{file}");
                if (sp == null) throw new Exception($"T28 texture sprite missing: {file}");
            }

            // Verify OpeningCanvasController has all 7 Sprites wired
            var opening = UnityEngine.Object.FindAnyObjectByType<OpeningCanvasController>();
            var opSo = new SerializedObject(opening);
            var framesProp = opSo.FindProperty("frameSprites");
            if (framesProp == null || framesProp.arraySize != 7)
                throw new Exception($"Expected 7 Opening frameSprites, got {framesProp?.arraySize}");
            for (int i = 0; i < 7; i++)
            {
                if (framesProp.GetArrayElementAtIndex(i).objectReferenceValue == null)
                    throw new Exception($"Opening frameSprites[{i}] is null!");
            }

            // Verify InspectCanvasController has DocumentImage + all 9 document Sprites wired
            var inspect = UnityEngine.Object.FindAnyObjectByType<InspectCanvasController>();
            var inSo = new SerializedObject(inspect);
            if (inSo.FindProperty("documentImage")?.objectReferenceValue == null)
                throw new Exception("InspectCanvasController.documentImage is null!");
            var docsProp = inSo.FindProperty("documentTextures");
            if (docsProp == null || docsProp.arraySize != 9)
                throw new Exception($"Expected 9 Inspect documentTextures, got {docsProp?.arraySize}");
            for (int i = 0; i < 9; i++)
            {
                if (docsProp.GetArrayElementAtIndex(i).FindPropertyRelative("sprite").objectReferenceValue == null)
                    throw new Exception($"Inspect documentTextures[{i}].sprite is null!");
            }

            // Verify 3D poster & sign quads exist
            GameObject world = GameObject.Find("World_Ngo199_Greybox");
            string[] expectedQuadNames =
            {
                "Poster_KhoanCatBeTong",
                "Poster_PhongTro300k",
                "Poster_LoDau99",
                "Decal_NoiQuyXomTro",
                "Board_CamDoChuTam",
                "Prop_SoNoBaBa",
                "Decal_GiayCauDao404"
            };
            foreach (string qName in expectedQuadNames)
            {
                Transform t = FindDescendant(world.transform, qName);
                if (t == null || t.GetComponent<Renderer>()?.sharedMaterial == null)
                    throw new Exception($"Missing 3D textured poster/sign quad or material: {qName}");
            }

            Debug.Log("[T28T29Verify] PASS — 11/11 T28 2004 Vietnamese textures (9 Inspect + 7 world poster/sign quads incl. Khoan cắt bê tông & Cầm đồ Chú Tám) + 7/7 T29 Opening slides verified.");
        }
    }
}
