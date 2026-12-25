using System.Collections.Generic;
using System.Text;
using SiTu8X.Audio;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using SiTu8X.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SiTu8X.UI
{
    /// <summary>
    /// T14: Sổ Tay 2 trang (NotebookCanvas, Sorting Order 50, phím Tab) per UNITY_UI_DESIGN.md §5.4.
    /// Left page: VIỆC CẦN LÀM (quests + objectives). Right page: VÍ & BALO (money, debt, items, notes).
    /// Animates alpha + scale over 160ms using Time.unscaledDeltaTime.
    /// </summary>
    public sealed class NotebookUIController : MonoBehaviour
    {
        private const float AnimDuration = 0.16f;

        private static readonly string[] DayNamesVi =
        {
            "", "THỨ HAI", "THỨ BA", "THỨ TƯ", "THỨ NĂM", "THỨ SÁU", "THỨ BẢY", "CHỦ NHẬT"
        };

        private static readonly Dictionary<string, string> NotebookNoteLabels = new Dictionary<string, string>
        {
            { "NOTE_SUNDAY_CALL", "Chủ nhật 17:00: ra bốt V-NÉT gọi điện về số bác Bảy." },
            { "NOTE_BREAKER", "Giấy nhắc cầu dao: rút quạt trước khi cắm bếp lò xo." },
            { "PAGE_HONG_CHUYEN", "Đêm đầu cổng xóm trọ: 'Hải! Quay xe!' — cặp phòng 403 cãi nhau bị quay lại." },
            { "CHECKLIST_SUNDAY", "Trước cuộc gọi Chủ nhật: kiểm tra nợ Cô Tư, chuộc đồ, mua thẻ A-Lô." }
        };

        private static readonly Dictionary<string, string> MemeNotebookLabels = new Dictionary<string, string>
        {
            { "MEME_AMERICA_DINH", "America Đình — Bến xe Mỹ Đình nắng 40°C" },
            { "MEME_TAM_CHIEU", "Tấm chiếu mới — Bị xe ôm quần ba vòng" },
            { "MEME_QUAY_XE", "Hải! Quay xe! — Cãi nhau dưới đèn đường buổi tối" },
            { "MEME_AO_THAT", "Ảo thật đấy — Phòng trọ 'nhìn ra hồ'" },
            { "MEME_CAI_NIT", "Còn đúng cái nịt! — Bẫy giữ chỗ 50k" },
            { "MEME_HUAN_DAO_LY", "Giang hồ đạo lý — Có làm mới có ăn, nợ 9.000₫ cơm đậu" },
            { "MEME_CHIEN_THAN_REVIEW", "Chiến thần diễn đàn — Đòi chấm 1 điểm, ăn chổi đót Bà Ba" },
            { "MEME_IDOL_MUA_QUAT", "Vũ công đài cassette — Múa quạt bên bể nước suýt sập cầu dao" },
            { "MEME_CHU_TICH_LUA_GA", "Chủ tịch đa cấp 2004 — Mượn xe đạp Hòa Bình đi họp" },
            { "MEME_PHAP_SU_WIBU", "Sĩ tử phòng 402 — Quấn chăn con công kết ấn Phân thân" }
        };

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;
        [SerializeField] private InspectCanvasController inspectController;

        [Header("Notebook UI")]
        [SerializeField] private GameObject notebookRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform spreadRect;
        [SerializeField] private TMP_Text leftHeaderText;
        [SerializeField] private TMP_Text leftBodyText;
        [SerializeField] private TMP_Text rightBodyText;

        private readonly StringBuilder _sb = new StringBuilder(2048);
        private InputAction _toggleTabAction;
        private InputAction _closeEscAction;

        private bool _isOpen;
        private float _animProgress;
        private bool _dirty = true;

        private DemoEndingUIController _ending;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            _toggleTabAction = new InputAction("ToggleNotebook", InputActionType.Button, "<Keyboard>/tab");
            _closeEscAction = new InputAction("CloseNotebookEsc", InputActionType.Button, "<Keyboard>/escape");

            if (notebookRoot != null) notebookRoot.SetActive(false);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            if (leftBodyText != null) leftBodyText.overflowMode = TextOverflowModes.Truncate;
            if (rightBodyText != null) rightBodyText.overflowMode = TextOverflowModes.Truncate;
        }

        private void OnEnable()
        {
            _toggleTabAction.Enable();
            _closeEscAction.Enable();
            _toggleTabAction.performed += HandleTabPressed;
            _closeEscAction.performed += HandleEscPressed;

            if (gameStateHost != null)
            {
                gameStateHost.QuestLog.OnQuestLogChanged += MarkDirty;
                gameStateHost.State.OnChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            _toggleTabAction.performed -= HandleTabPressed;
            _closeEscAction.performed -= HandleEscPressed;
            _toggleTabAction.Disable();
            _closeEscAction.Disable();

            if (gameStateHost != null)
            {
                gameStateHost.QuestLog.OnQuestLogChanged -= MarkDirty;
                gameStateHost.State.OnChanged -= HandleStateChanged;
            }
        }

        private void OnDestroy()
        {
            _toggleTabAction?.Dispose();
            _closeEscAction?.Dispose();
        }

        private void Update()
        {
            float target = _isOpen ? 1f : 0f;
            if (!Mathf.Approximately(_animProgress, target))
            {
                _animProgress = Mathf.MoveTowards(_animProgress, target, Time.unscaledDeltaTime / AnimDuration);
                ApplyAnim(_animProgress);

                if (!_isOpen && _animProgress <= 0f && notebookRoot != null)
                {
                    notebookRoot.SetActive(false);
                }
            }

            if (_isOpen && _dirty)
            {
                _dirty = false;
                RefreshPages();
            }

            if (_isOpen &&
                rightBodyText != null &&
                inspectController != null &&
                !inspectController.IsOpen &&
                Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                int linkIndex = TMP_TextUtilities.FindIntersectingLink(rightBodyText, Mouse.current.position.ReadValue(), null);
                if (linkIndex >= 0 && linkIndex < rightBodyText.textInfo.linkCount)
                {
                    string clickedItemId = rightBodyText.textInfo.linkInfo[linkIndex].GetLinkID();
                    OpenPaperItem(clickedItemId);
                }
            }
        }

        public bool OpenPaperItem(string itemId)
        {
            if (!_isOpen || inspectController == null || gameStateHost == null) return false;
            if (!gameStateHost.State.HasItem(itemId) || !InspectCanvasController.CanInspectItem(itemId)) return false;

            SetOpen(false, instant: true);
            return inspectController.ShowDocument(itemId, returnToNotebook: true);
        }

        public void SetOpen(bool open, bool instant = false)
        {
            if (open && gameStateHost != null && gameStateHost.Runner.IsRunning)
            {
                return; // Do not open Notebook during active dialogue
            }

            if (_isOpen == open && !instant) return;
            _isOpen = open;
            if (!instant) GameAudio.Play(Sfx.Page);

            if (open)
            {
                _dirty = false;
                RefreshPages();
                if (notebookRoot != null) notebookRoot.SetActive(true);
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
                if (hudController != null)
                {
                    hudController.SetCrosshairVisible(false);
                    hudController.ClearFeedbackToast();
                    hudController.SetHudVisible(false);
                }
            }
            else
            {
                if (instant)
                {
                    _animProgress = 0f;
                    ApplyAnim(0f);
                    if (notebookRoot != null) notebookRoot.SetActive(false);
                }

                if (playerController != null)
                {
                    playerController.IsMovementLocked = false;
                    playerController.SetCursorLocked(true);
                }
                if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = false;
                if (hudController != null)
                {
                    bool keepHudHidden = MainAndPauseMenuController.IsAnyMenuOpen ||
                                         (inspectController != null && inspectController.IsOpen);
                    if (!keepHudHidden)
                    {
                        hudController.SetHudVisible(true);
                    }
                    hudController.SetCrosshairVisible(!keepHudHidden);
                }
            }
        }

        private void HandleTabPressed(InputAction.CallbackContext _)
        {
            if (MainAndPauseMenuController.IsAnyMenuOpen) return;
            if (inspectController != null && inspectController.IsOpen) return;
            if (!_isOpen && IsEndingOpen()) return;
            SetOpen(!_isOpen);
        }

        // Closing the notebook hands control back to the player, which must not happen over the ending screen
        private bool IsEndingOpen()
        {
            if (_ending == null) _ending = FindAnyObjectByType<DemoEndingUIController>();
            return _ending != null && _ending.IsOpen;
        }

        private void HandleEscPressed(InputAction.CallbackContext _)
        {
            if (MainAndPauseMenuController.IsAnyMenuOpen) return;
            if (inspectController != null && inspectController.IsOpen) return;
            if (_isOpen)
            {
                MainAndPauseMenuController.ConsumeEscapeThisFrame();
                SetOpen(false);
            }
        }

        private void HandleStateChanged(string _) => _dirty = true;
        private void MarkDirty() => _dirty = true;

        private void ApplyAnim(float t)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = t;
            }
            if (spreadRect != null)
            {
                float s = Mathf.Lerp(0.96f, 1f, t);
                spreadRect.localScale = new Vector3(s, s, 1f);
            }
        }

        private void RefreshPages()
        {
            if (gameStateHost == null) return;

            GameState state = gameStateHost.State;
            QuestLog questLog = gameStateHost.QuestLog;
            NarrativeDatabase db = gameStateHost.Database;

            // Left Header: THỨ HAI — 15:30
            if (leftHeaderText != null)
            {
                int day = state.GetInt(GameState.Day);
                int clock = state.GetInt(GameState.Clock);
                string dayName = day >= 1 && day < DayNamesVi.Length ? DayNamesVi[day] : $"NGÀY {day}";
                leftHeaderText.text = GameHudState.IsWatchPawned(state)
                    ? dayName
                    : $"{dayName} — {(clock / 60) % 24:00}:{clock % 60:00}";
            }

            // Left Body: VIỆC CẦN LÀM
            if (leftBodyText != null)
            {
                leftBodyText.text = BuildLeftPage(db, state, questLog);
            }

            // Right Body: VÍ & BALO
            if (rightBodyText != null)
            {
                rightBodyText.text = BuildRightPage(db, state);
            }
        }

        private string BuildLeftPage(NarrativeDatabase db, GameState state, QuestLog questLog)
        {
            _sb.Clear();
            _sb.Append("<color=#C8372D><b>VIỆC CẦN LÀM</b></color>\n");

            int shownMain = AppendQuestSection(db, state, questLog, mainOnly: true, activeOnly: true);
            int shownSide = AppendQuestSection(db, state, questLog, mainOnly: false, activeOnly: true);

            if (shownMain == 0 && shownSide == 0)
            {
                _sb.Append("<color=#5C6670>Chưa có việc nào đang mở.</color>\n");
            }

            AppendCompletedQuests(db, state);

            if (state.Album.Count > 0)
            {
                _sb.Append("\n<color=#C8372D><b>KÝ SỰ MEME ĐÃ GẶP (").Append(state.Album.Count).Append('/').Append(MemeCatalog.TotalFor(state.GetInt(GameState.Day))).Append(")</b></color>\n<size=74%><line-height=86%>");
                for (int i = 0; i < state.Album.Count; i++)
                {
                    string memeId = state.Album[i];
                    string label = MemeNotebookLabels.TryGetValue(memeId, out string ml) ? ml : memeId;
                    _sb.Append("• ").Append(label).Append('\n');
                }
                _sb.Append("</line-height></size>");
            }

            return _sb.ToString();
        }

        private int AppendQuestSection(NarrativeDatabase db, GameState state, QuestLog questLog, bool mainOnly, bool activeOnly)
        {
            int count = 0;
            foreach (QuestDef quest in db.Quests)
            {
                if (QuestLog.IsMainQuest(quest) != mainOnly) continue;
                if (!string.IsNullOrEmpty(quest.ParentId)) continue; // Rendered under parent
                if (activeOnly && state.GetQuestStatus(quest.Id) != QuestStatus.Active) continue;

                if (!mainOnly && count == 0)
                {
                    _sb.Append("\n<color=#5C6670><b>VIỆC PHỤ</b></color>\n");
                }

                _sb.Append("<b>").Append(quest.NameVi).Append("</b>\n");
                AppendObjectives(db, state, questLog, quest.Id, indent: "  ");

                // Render child quests under this parent
                foreach (QuestDef child in db.Quests)
                {
                    if (child.ParentId != quest.Id) continue;
                    QuestStatus childStatus = state.GetQuestStatus(child.Id);
                    if (childStatus == QuestStatus.NotStarted) continue;

                    if (childStatus == QuestStatus.Done)
                    {
                        _sb.Append("  <color=#C8372D>[x]</color> <color=#5C6670><s>").Append(child.NameVi).Append("</s></color>\n");
                    }
                    else
                    {
                        _sb.Append("  <color=#C8372D>•</color> <b>").Append(child.NameVi).Append("</b>\n");
                        AppendObjectives(db, state, questLog, child.Id, indent: "      ");
                    }
                }

                _sb.Append('\n');
                count++;
            }
            return count;
        }

        private void AppendObjectives(NarrativeDatabase db, GameState state, QuestLog questLog, string questId, string indent)
        {
            IReadOnlyList<ObjectiveDef> objs = db.GetObjectivesForQuest(questId);
            for (int i = 0; i < objs.Count; i++)
            {
                ObjectiveDef obj = objs[i];
                if (!questLog.IsObjectiveVisible(obj)) continue;

                bool done = state.IsObjectiveDone(obj.Id);
                if (done)
                {
                    _sb.Append(indent).Append("<color=#C8372D>[x]</color> <color=#5C6670><s>").Append(obj.TextVi).Append("</s></color>\n");
                }
                else
                {
                    _sb.Append(indent).Append("<color=#C8372D>•</color> ").Append(obj.TextVi);
                    if (obj.Optional) _sb.Append(" <color=#5C6670>(Tùy chọn)</color>");
                    _sb.Append('\n');
                }
            }
        }

        private int AppendCompletedQuests(NarrativeDatabase db, GameState state)
        {
            int count = 0;
            foreach (QuestDef quest in db.Quests)
            {
                if (!string.IsNullOrEmpty(quest.ParentId)) continue;
                if (quest.Id == "Q00_OPENING") continue;
                if (state.GetQuestStatus(quest.Id) != QuestStatus.Done) continue;

                if (count == 0)
                {
                    _sb.Append("\n<color=#5C6670><b>ĐÃ XONG</b></color>\n");
                }

                _sb.Append("<color=#C8372D>[x]</color> <color=#5C6670><s>").Append(quest.NameVi).Append("</s></color>\n");
                count++;
            }
            return count;
        }

        private string BuildRightPage(NarrativeDatabase db, GameState state)
        {
            _sb.Clear();

            // Section 1: Tiền & Nợ
            int money = state.GetInt(GameState.Money);
            int debtMeals = state.TryGetInt("debt_cotu_meals", out int dm) ? dm : 0;
            int debtAmount = state.TryGetInt("debt_cotu_amount", out int da) ? da : 0;

            _sb.Append("<color=#C8372D><b>TIỀN & NỢ</b></color>\n");
            _sb.Append("• Ví hiện có: <b>").Append(DialogueRunner.FormatNumber(money)).Append("₫</b>\n");
            if (debtMeals > 0 || debtAmount > 0)
            {
                _sb.Append("• <color=#C8372D>Nợ cơm Cô Tư: <b>")
                   .Append(DialogueRunner.FormatNumber(debtAmount))
                   .Append("₫</b> (").Append(debtMeals).Append("/3 bữa)</color>\n");
            }
            else
            {
                _sb.Append("• Nợ cơm Cô Tư: <color=#5C6670>0₫ (0/3 bữa)</color>\n");
            }

            // Section 2: Trong Balo
            _sb.Append("\n<color=#C8372D><b>TRONG BALO</b></color> <size=80%><color=#5C6670>(Bấm [Soi] để xem lại)</color></size>\n");
            if (state.Items.Count == 0)
            {
                _sb.Append("<color=#5C6670>(Balo đang trống)</color>\n");
            }
            else
            {
                for (int i = 0; i < state.Items.Count; i++)
                {
                    string itemId = state.Items[i];
                    ItemDef def = db.GetItem(itemId);
                    string itemName = def != null ? def.NameVi : itemId;
                    if (InspectCanvasController.CanInspectItem(itemId))
                    {
                        _sb.Append("• <link=\"").Append(itemId).Append("\"><b><u>")
                           .Append(itemName)
                           .Append("</u></b> <color=#C8372D>[Soi]</color></link>");
                    }
                    else
                    {
                        _sb.Append("• <b>").Append(itemName).Append("</b>");
                    }
                    if (def != null && !string.IsNullOrEmpty(def.SourceVi))
                    {
                        _sb.Append(" <color=#5C6670>(").Append(def.SourceVi).Append(")</color>");
                    }
                    _sb.Append('\n');
                }
            }

            // Section 3: Ghi chú đã nhặt
            _sb.Append("\n<color=#C8372D><b>GHI CHÚ ĐÃ NHẶT</b></color>\n");
            if (state.Notebook.Count == 0)
            {
                _sb.Append("<color=#5C6670>(Chưa có ghi chú nào)</color>\n");
            }
            else
            {
                for (int i = 0; i < state.Notebook.Count; i++)
                {
                    string pageId = state.Notebook[i];
                    string text = NotebookNoteLabels.TryGetValue(pageId, out string label) ? label : pageId;
                    _sb.Append("• ").Append(text).Append('\n');
                }
            }

            return _sb.ToString();
        }
    }
}
