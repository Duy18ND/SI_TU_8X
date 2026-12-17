using System.IO;
using TMPro;
using UnityEngine;

namespace SiTu8X.Bootstrap
{
    /// <summary>
    /// M0 smoke check (T03 & T04): verifies Vietnamese TMP rendering and reads CSV files from StreamingAssets/Narrative.
    /// Attach to any GameObject in a test scene and press Play.
    /// </summary>
    public sealed class M0NarrativeSmokeCheck : MonoBehaviour
    {
        private const string VietnameseTestSentence =
            "Cháu nghe nói thằng 404 bỏ trốn tiền điện... Bà bớt cho cháu tí cọc ạ?";

        private static readonly string[] RequiredCsvFiles =
        {
            "dialogues_8x.csv",
            "variables_8x.csv",
            "quests_8x.csv",
            "items_8x.csv",
            "speakers_8x.csv"
        };

        [SerializeField] private TMP_Text vietnamesePreviewText;

        private void Start()
        {
            if (vietnamesePreviewText != null)
            {
                vietnamesePreviewText.text = VietnameseTestSentence;
            }

            VerifyNarrativeCsvFiles();
        }

        private static void VerifyNarrativeCsvFiles()
        {
            string narrativeDir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            if (!Directory.Exists(narrativeDir))
            {
                Debug.LogError($"[M0] Thiếu thư mục Narrative: {narrativeDir}");
                return;
            }

            int okCount = 0;
            foreach (string fileName in RequiredCsvFiles)
            {
                string fullPath = Path.Combine(narrativeDir, fileName);
                if (!File.Exists(fullPath))
                {
                    Debug.LogError($"[M0] Thiếu file CSV: {fullPath}");
                    continue;
                }

                string content = File.ReadAllText(fullPath, System.Text.Encoding.UTF8);
                int lineCount = content.Split('\n').Length;
                Debug.Log($"[M0] OK {fileName} ({content.Length} ký tự, ~{lineCount} dòng)");
                okCount++;
            }

            Debug.Log($"[M0] Hoàn tất kiểm tra CSV: {okCount}/{RequiredCsvFiles.Length} file đọc thành công.");
        }
    }
}
