using System;
using System.Collections.Generic;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// T19: InspectCanvas (Sorting Order 40) per UNITY_UI_DESIGN.md §4.2, §4.3, §5.5.
    /// Displays 2004 paper documents/flyers over Backdrop_Dim (#120E0AA6), supports [T] printed transcript
    /// toggle for handwritten notes, opens from either 3D world (F/E) or NotebookCanvas (Tab),
    /// and closes cleanly via F, E, Esc, Close button, or clicking outside the paper sheet.
    /// </summary>
    public sealed class InspectCanvasController : MonoBehaviour
    {
        private const float AnimDuration = 0.16f;

        public readonly struct DocumentContent
        {
            public readonly string Id;
            public readonly string BadgeVi;
            public readonly string TitleVi;
            public readonly string PaperBodyVi;
            public readonly string PrintedTranscriptVi;
            public readonly bool IsHandwritten;
            public readonly Color32 PaperColor;

            public DocumentContent(
                string id,
                string badgeVi,
                string titleVi,
                string paperBodyVi,
                string printedTranscriptVi,
                bool isHandwritten,
                Color32 paperColor)
            {
                Id = id;
                BadgeVi = badgeVi;
                TitleVi = titleVi;
                PaperBodyVi = paperBodyVi;
                PrintedTranscriptVi = printedTranscriptVi;
                IsHandwritten = isHandwritten;
                PaperColor = paperColor;
            }
        }

        private static readonly Dictionary<string, DocumentContent> Documents =
            new Dictionary<string, DocumentContent>(StringComparer.Ordinal)
            {
                {
                    "item_address_note",
                    new DocumentContent(
                        "item_address_note",
                        "MẨU GIẤY VIẾT TAY · CHỮ BỐ",
                        "Tờ giấy địa chỉ bố đưa ở bến Mỹ Đình",
                        "Ngõ 199 (189? 799?) — gần Lò Thầy Chín\n" +
                        "Vào xóm hỏi thằng Tí (con bác Bảy)\n\n" +
                        "-----------------------------------\n" +
                        "Mặt sau: ĐT nhà bác Bảy 0350.862.419\n" +
                        "Tối Chủ nhật gọi về — đừng gọi giờ Thời sự 19h!",
                        "Bản dịch chữ in: \"Ngõ 199 (nét chữ bố dễ nhầm 189 / 799), gần Lò Thầy Chín — hỏi thằng Tí. Mặt sau: Số ĐT nhà bác Bảy, hẹn gọi tối Chủ nhật (tránh giờ Thời sự 19:00).\"",
                        isHandwritten: true,
                        new Color32(0xF4, 0xEB, 0xD9, 0xFF))
                },
                {
                    "item_flyer_room",
                    new DocumentContent(
                        "item_flyer_room",
                        "TỜ RƠI PHOTO · CỘT ĐIỆN NGÕ 199",
                        "CHO THUÊ PHÒNG TRỌ SĨ TỬ",
                        "\"PHÒNG RỘNG THOÁNG, CỬA SỔ THOÁNG MÁT,\n" +
                        "GẦN LÒ LUYỆN THI ĐẠI HỌC.\n\n" +
                        "GIÁ: 300.000Đ / THÁNG\n" +
                        "LIÊN HỆ: BÀ SÁU CUỐI NGÕ 199 (QUA BIỂN SƠN ĐỎ)\"",
                        string.Empty,
                        isHandwritten: false,
                        new Color32(0xF6, 0xE7, 0xC1, 0xFF))
                },
                {
                    "item_flyer_lo99",
                    new DocumentContent(
                        "item_flyer_lo99",
                        "TỜ RƠI QUẢNG CÁO · HÈ 2004",
                        "LÒ LUYỆN THI CẤP TỐC THẦY CHÍN",
                        "\"CAM KẾT ĐẬU ĐẠI HỌC 99%!\n\n" +
                        "Chuyên Toán – Lý – Hóa khối A\n" +
                        "Ca sáng 5:30 · Chép đề cương tại chỗ · Không đậu không về!\"",
                        string.Empty,
                        isHandwritten: false,
                        new Color32(0xFC, 0xE4, 0xB6, 0xFF))
                },
                {
                    "doc_rules_xomtro",
                    new DocumentContent(
                        "doc_rules_xomtro",
                        "BIỂN SƠN ĐỎ · CỔNG XÓM TRỌ BÀ SÁU",
                        "NỘI QUY XÓM TRỌ",
                        "1. KHÔNG NẤU ĂN TRONG PHÒNG.\n" +
                        "2. KHÔNG CẮM ĐIỆN QUÁ TẢI.\n" +
                        "3. KHÔNG ĐƯA NGƯỜI LẠ VỀ.\n\n" +
                        "(Vi phạm cắt điện, phạt thẳng vào tiền cọc!)",
                        string.Empty,
                        isHandwritten: false,
                        new Color32(0xF2, 0xE5, 0xD0, 0xFF))
                },
                {
                    "item_math_test",
                    new DocumentContent(
                        "item_math_test",
                        "GIẤY KIỂM TRA NHÀU NÁT · PHÒNG 404",
                        "Bài kiểm tra Toán thử — Lò Thầy Chín",
                        "Họ và tên: Bùi Văn Tiến\n" +
                        "Điểm:  3 / 10   (Khoanh đỏ góc trang)\n\n" +
                        "Lời phê: \"Mất gốc tích phân, ngủ gật trong giờ!\"",
                        "Bản dịch chữ in: Bài kiểm tra Toán thử tại Lò Thầy Chín của Bùi Văn Tiến (phòng 404) — Điểm: 3/10.",
                        isHandwritten: true,
                        new Color32(0xF1, 0xE6, 0xD2, 0xFF))
                },
                {
                    "item_letter",
                    new DocumentContent(
                        "item_letter",
                        "THƯ VIẾT DỞ TRÊN BÀN · PHÒNG 404",
                        "Lá thư gửi về quê chưa dán tem",
                        "\"Bố mẹ ơi, trên Hà Nội phòng con mát lắm,\n" +
                        "cửa sổ nhìn thẳng ra hồ, tối nào con cũng học đến 12 giờ đêm...\n" +
                        "(Dòng dưới gạch xóa nhòe mực) Con xin lỗi bố...\"",
                        "Bản dịch chữ in: Thư viết dở của Tí gửi bố mẹ — nửa trên chép y nguyên lời khoe 'cửa sổ nhìn ra hồ, học đến 12h đêm', nửa dưới gạch xóa dở câu 'Con xin lỗi bố...'.",
                        isHandwritten: true,
                        new Color32(0xF4, 0xEB, 0xD9, 0xFF))
                }
            };

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;
        [SerializeField] private NotebookUIController notebookController;

        [Header("Inspect UI")]
        [SerializeField] private GameObject inspectRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform paperSheetRect;
        [SerializeField] private UnityEngine.UI.Image paperBackgroundImage;
        [SerializeField] private UnityEngine.UI.Button backdropCloseButton;
        [SerializeField] private UnityEngine.UI.Button headerCloseButton;
        [SerializeField] private TMP_Text badgeText;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_FontAsset handwrittenFont;
        [SerializeField] private TMP_FontAsset printedFont;

        [Header("Transcript Assist ([T])")]
        [SerializeField] private GameObject transcriptToggleHintRoot;
        [SerializeField] private UnityEngine.UI.Button transcriptToggleButton;
        [SerializeField] private GameObject transcriptBoxRoot;
        [SerializeField] private TMP_Text transcriptText;

        private InputAction _closeKeyAction;
        private InputAction _toggleTranscriptAction;

        private bool _isOpen;
        private string _currentDocumentId;
        private bool _hasHandwrittenTranscript;
        private bool _showTranscript = true;
        private bool _returnToNotebookOnClose;
        private Action _onClosedCallback;
        private float _animProgress;
        private int _blockInputUntilFrame;

        public bool IsOpen => _isOpen;
        public string CurrentDocumentId => _currentDocumentId;
        public bool IsTranscriptVisible => _hasHandwrittenTranscript && _showTranscript;

        public static bool CanInspectItem(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && Documents.ContainsKey(itemId);
        }

        private void Awake()
        {
            _closeKeyAction = new InputAction("CloseInspect", InputActionType.Button);
            _closeKeyAction.AddBinding("<Keyboard>/f");
            _closeKeyAction.AddBinding("<Keyboard>/e");
            _closeKeyAction.AddBinding("<Keyboard>/escape");

            _toggleTranscriptAction = new InputAction("ToggleTranscript", InputActionType.Button, "<Keyboard>/t");

            if (backdropCloseButton != null) backdropCloseButton.onClick.AddListener(Close);
            if (headerCloseButton != null) headerCloseButton.onClick.AddListener(Close);
            if (transcriptToggleButton != null) transcriptToggleButton.onClick.AddListener(ToggleTranscript);

            if (inspectRoot != null) inspectRoot.SetActive(false);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private void OnEnable()
        {
            _closeKeyAction.Enable();
            _toggleTranscriptAction.Enable();
            _closeKeyAction.performed += HandleCloseKey;
            _toggleTranscriptAction.performed += HandleToggleTranscriptKey;
        }

        private void OnDisable()
        {
            _closeKeyAction.performed -= HandleCloseKey;
            _toggleTranscriptAction.performed -= HandleToggleTranscriptKey;
            _closeKeyAction.Disable();
            _toggleTranscriptAction.Disable();
        }

        private void OnDestroy()
        {
            if (backdropCloseButton != null) backdropCloseButton.onClick.RemoveListener(Close);
            if (headerCloseButton != null) headerCloseButton.onClick.RemoveListener(Close);
            if (transcriptToggleButton != null) transcriptToggleButton.onClick.RemoveListener(ToggleTranscript);

            _closeKeyAction?.Dispose();
            _toggleTranscriptAction?.Dispose();
        }

        private void Update()
        {
            float target = _isOpen ? 1f : 0f;
            if (!Mathf.Approximately(_animProgress, target))
            {
                _animProgress = Mathf.MoveTowards(_animProgress, target, Time.unscaledDeltaTime / AnimDuration);
                ApplyAnim(_animProgress);

                if (!_isOpen && _animProgress <= 0f && inspectRoot != null)
                {
                    inspectRoot.SetActive(false);
                }
            }
        }

        public bool ShowDocument(string documentId, bool returnToNotebook = false, Action onClosed = null, bool instant = false)
        {
            if (string.IsNullOrEmpty(documentId) || !Documents.TryGetValue(documentId, out DocumentContent doc))
            {
                return false;
            }

            if (gameStateHost != null && gameStateHost.Runner.IsRunning)
            {
                return false;
            }

            _currentDocumentId = documentId;
            _returnToNotebookOnClose = returnToNotebook;
            _onClosedCallback = onClosed;
            _hasHandwrittenTranscript = doc.IsHandwritten && !string.IsNullOrEmpty(doc.PrintedTranscriptVi);
            _showTranscript = _hasHandwrittenTranscript;
            _blockInputUntilFrame = Time.frameCount + 1;
            _isOpen = true;

            if (paperBackgroundImage != null) paperBackgroundImage.color = doc.PaperColor;
            if (badgeText != null) badgeText.text = doc.BadgeVi;
            if (titleText != null) titleText.text = doc.TitleVi;
            if (bodyText != null)
            {
                if (doc.IsHandwritten && handwrittenFont != null) bodyText.font = handwrittenFont;
                else if (!doc.IsHandwritten && printedFont != null) bodyText.font = printedFont;
                bodyText.fontSize = doc.IsHandwritten ? 30f : 25f;
                bodyText.text = doc.PaperBodyVi;
            }

            if (transcriptToggleHintRoot != null) transcriptToggleHintRoot.SetActive(_hasHandwrittenTranscript);
            if (transcriptText != null) transcriptText.text = doc.PrintedTranscriptVi;
            RefreshTranscriptVisibility();

            if (inspectRoot != null) inspectRoot.SetActive(true);
            if (instant)
            {
                _animProgress = 1f;
                ApplyAnim(1f);
            }

            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);

            return true;
        }

        public void ToggleTranscript()
        {
            if (!_isOpen || !_hasHandwrittenTranscript) return;
            _showTranscript = !_showTranscript;
            RefreshTranscriptVisibility();
        }

        public void Close()
        {
            if (!_isOpen) return;

            _isOpen = false;
            _currentDocumentId = null;

            bool reopenNotebook = _returnToNotebookOnClose;
            _returnToNotebookOnClose = false;

            Action callback = _onClosedCallback;
            _onClosedCallback = null;

            // Fire any narrative follow-up first (e.g. D01_INTRO after reading Father's address note at spawn)
            callback?.Invoke();

            bool dialogueStarted = gameStateHost != null && gameStateHost.Runner.IsRunning;
            if (dialogueStarted)
            {
                _animProgress = 0f;
                ApplyAnim(0f);
                if (inspectRoot != null) inspectRoot.SetActive(false);
                return;
            }

            if (reopenNotebook && notebookController != null)
            {
                _animProgress = 0f;
                ApplyAnim(0f);
                if (inspectRoot != null) inspectRoot.SetActive(false);
                notebookController.SetOpen(true, instant: true);
                return;
            }

            if (playerController != null)
            {
                playerController.IsMovementLocked = false;
                playerController.SetCursorLocked(true);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = false;
            if (hudController != null) hudController.SetCrosshairVisible(true);
        }

        private void HandleCloseKey(InputAction.CallbackContext _)
        {
            if (!_isOpen || Time.frameCount < _blockInputUntilFrame) return;
            Close();
        }

        private void HandleToggleTranscriptKey(InputAction.CallbackContext _)
        {
            if (!_isOpen || Time.frameCount < _blockInputUntilFrame) return;
            ToggleTranscript();
        }

        private void RefreshTranscriptVisibility()
        {
            if (transcriptBoxRoot != null)
            {
                transcriptBoxRoot.SetActive(_hasHandwrittenTranscript && _showTranscript);
            }
        }

        private void ApplyAnim(float t)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = t;
            }
            if (paperSheetRect != null)
            {
                float s = Mathf.Lerp(0.96f, 1f, t);
                paperSheetRect.localScale = new Vector3(s, s, 1f);
            }
        }
    }
}
