using Code.Collectibles.Inventories;
using Code.Battlefield;
using Code.Combat;
using Code.Entities.StatSystem;
using Code.Missions;
using Code.Players;
using Code.Players.Modules;
using Code.SaveSystem.SaveableData;
using Code.Souls.Core;
using Code.Stages;
using Code.Stages.Enum;
using Code.UI.InGame.Models;
using EventSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;
using GameCursor = UnityEngine.Cursor;
using GraphicRaycaster = UnityEngine.UI.GraphicRaycaster;
using UnityEventSystem = UnityEngine.EventSystems.EventSystem;

namespace Code.Cheats
{
    /// <summary>Scene setup 없이 동작하는 런타임 UI Toolkit 치트 창.</summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class CheatEditor : MonoBehaviour
    {
        // 공개 목록은 해금된 스테이지만 담으므로 등록 목록을 읽어 잠긴 스테이지의 순서도 유지한다.
        private static readonly FieldInfo StageListField = typeof(StageActiveManagerSO)
            .GetField("stageDataList", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo BattlefieldField = typeof(CombatTrigger)
            .GetField("battlefieldData", BindingFlags.Instance | BindingFlags.NonPublic);

        private UIDocument _document;
        private VisualElement _window;
        private VisualElement _body;
        private Label _message;
        private VisualTreeAsset _stageRow;
        private VisualTreeAsset _missionRow;
        private VisualTreeAsset _soulRow;
        private VisualTreeAsset _playerPanel;
        private VisualTreeAsset _dataResetPanel;
        private VisualTreeAsset _battlefieldStageRow;
        private VisualTreeAsset _battlefieldRow;
        private VisualTreeAsset _statRow;
        private bool _isTraveling;
        private bool _invincible;
        private HealthModule _controlledHealth;
        private bool _originalDamageable;
        private readonly Dictionary<GraphicRaycaster, bool> _blockedRaycasters = new Dictionary<GraphicRaycaster, bool>();
        private InputSystemUIInputModule _inputModule;
        private InputActionReference _originalPoint;
        private InputActionReference _originalLeftClick;
        private InputActionReference _originalScroll;
        private InputActionReference _temporaryPoint;
        private InputActionReference _temporaryLeftClick;
        private InputActionReference _temporaryScroll;
        private GameObject _previousSelection;
        private bool _cursorStateCaptured;
        private bool _previousCursorVisible;
        private CursorLockMode _previousCursorLockState;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindAnyObjectByType<CheatEditor>() != null) return;
            var settings = Resources.Load<PanelSettings>("Cheats/CheatPanelSettings");
            var documentAsset = Resources.Load<VisualTreeAsset>("Cheats/CheatEditor");
            if (settings == null || documentAsset == null)
            {
                Debug.LogError("[CheatEditor] PanelSettings or UXML asset is missing.");
                return;
            }
            var host = new GameObject("Cheat Editor");
            host.SetActive(false);
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = settings;
            document.visualTreeAsset = documentAsset;
            host.AddComponent<CheatEditor>();
            host.SetActive(true);
            DontDestroyOnLoad(host);
        }

        private void Awake()
        {
            _document = GetComponent<UIDocument>();
            _stageRow = Resources.Load<VisualTreeAsset>("Cheats/StageRow");
            _missionRow = Resources.Load<VisualTreeAsset>("Cheats/MissionRow");
            _soulRow = Resources.Load<VisualTreeAsset>("Cheats/SoulRow");
            _playerPanel = Resources.Load<VisualTreeAsset>("Cheats/PlayerPanel");
            _dataResetPanel = Resources.Load<VisualTreeAsset>("Cheats/DataResetPanel");
            _battlefieldStageRow = Resources.Load<VisualTreeAsset>("Cheats/BattlefieldStageRow");
            _battlefieldRow = Resources.Load<VisualTreeAsset>("Cheats/BattlefieldRow");
            _statRow = Resources.Load<VisualTreeAsset>("Cheats/StatRow");
            if (!BindDocument())
            {
                enabled = false;
                return;
            }
            _window.style.display = DisplayStyle.None;
            _document.rootVisualElement.style.display = DisplayStyle.None;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            ApplyInvincibility();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            ReleaseCheatInput();
            RestoreCursor();
            RestoreHealth();
        }

        private void Update()
        {
            if (_window.style.display != DisplayStyle.None)
                PrepareCheatInput();

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            bool shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            bool alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
            if (ctrl && shift && alt &&
                (keyboard.equalsKey.wasPressedThisFrame || keyboard.numpadEqualsKey.wasPressedThisFrame))
                SetOpen(_window.style.display == DisplayStyle.None);
        }

        private static void EnsureNavigationInput()
        {
            var eventSystem = UnityEventSystem.current;
            if (eventSystem == null || !eventSystem.isActiveAndEnabled) return;

            var module = eventSystem.currentInputModule as InputSystemUIInputModule;
            if (module == null || !module.isActiveAndEnabled) return;

            var move = module.move?.action;
            if (move != null && !move.enabled)
                move.Enable();

            var submit = module.submit.action;
            if (submit != null && !submit.enabled)
                submit.Enable();
        }

        private void LateUpdate()
        {
            if (_window.style.display != DisplayStyle.None)
                ShowCheatCursor();
            else
                EnsureNavigationInput();
        }

        private void ShowCheatCursor()
        {
            if (!_cursorStateCaptured)
            {
                _previousCursorVisible = GameCursor.visible;
                _previousCursorLockState = GameCursor.lockState;
                _cursorStateCaptured = true;
            }

            GameCursor.lockState = CursorLockMode.None;
            GameCursor.visible = true;
        }

        private void RestoreCursor()
        {
            if (!_cursorStateCaptured) return;

            GameCursor.lockState = _previousCursorLockState;
            GameCursor.visible = _previousCursorVisible;
            _cursorStateCaptured = false;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _controlledHealth = null;
            ApplyInvincibility();
            if (_window.style.display != DisplayStyle.None)
            {
                PrepareCheatInput();
                Refresh();
            }
        }

        private bool BindDocument()
        {
            var root = _document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            var styles = Resources.Load<StyleSheet>("Cheats/CheatStyles");
            if (styles != null) root.styleSheets.Add(styles);
            _window = root.Q<VisualElement>("cheat-overlay");
            var scroll = root.Q<ScrollView>("cheat-scroll");
            _message = root.Q<Label>("cheat-message");
            var close = root.Q<Button>("close-button");
            var stageTab = root.Q<Button>("stage-tab");
            var soulTab = root.Q<Button>("soul-tab");
            var playerTab = root.Q<Button>("player-tab");
            var dataTab = root.Q<Button>("data-tab");
            var battlefieldTab = root.Q<Button>("battlefield-tab");
            if (_window == null || scroll == null || _message == null || close == null ||
                stageTab == null || soulTab == null || playerTab == null || dataTab == null || battlefieldTab == null)
            {
                Debug.LogError("[CheatEditor] Required UXML elements are missing.");
                return false;
            }
            _body = scroll.contentContainer;
            close.clicked += () => SetOpen(false);
            stageTab.clicked += () => ShowTab(BuildStages);
            soulTab.clicked += () => ShowTab(BuildSouls);
            playerTab.clicked += () => ShowTab(BuildPlayer);
            dataTab.clicked += () => ShowTab(BuildDataReset);
            battlefieldTab.clicked += () => ShowTab(BuildBattlefieldTravel);
            return true;
        }

        private Action _currentTab;

        private void SetOpen(bool open)
        {
            var root = _document.rootVisualElement;
            if (open)
                _previousSelection = UnityEventSystem.current?.currentSelectedGameObject;
            else
                root.panel?.focusController?.focusedElement?.Blur();

            root.pickingMode = open ? PickingMode.Position : PickingMode.Ignore;
            root.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            _window.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            if (open)
            {
                ShowCheatCursor();
                PrepareCheatInput();
                ShowTab(_currentTab ?? BuildStages);
            }
            else
            {
                ReleaseCheatInput();
                RestoreCursor();
                if (_previousSelection != null && _previousSelection.activeInHierarchy)
                    UnityEventSystem.current?.SetSelectedGameObject(_previousSelection);
                _previousSelection = null;
            }
        }

        private void PrepareCheatInput()
        {
            // 열린 치트 창은 모달 UI이므로 기존 Canvas가 포인터를 선점하지 않게 한다.
            foreach (var raycaster in FindObjectsByType<GraphicRaycaster>(
                         FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (!_blockedRaycasters.ContainsKey(raycaster))
                    _blockedRaycasters.Add(raycaster, raycaster.enabled);
                raycaster.enabled = false;
            }

            var module = UnityEventSystem.current?.currentInputModule as InputSystemUIInputModule;
            if (module == null) module = FindAnyObjectByType<InputSystemUIInputModule>();
            if (ReferenceEquals(module, _inputModule)) return;

            RestoreInputModule();
            _inputModule = module;
            if (_inputModule == null) return;

            _originalPoint = _inputModule.point;
            _originalLeftClick = _inputModule.leftClick;
            _originalScroll = _inputModule.scrollWheel;
            var actions = _inputModule.actionsAsset;
            if (_originalPoint == null || _originalPoint.action == null)
            {
                var point = actions?.FindAction("UI/Point");
                if (point != null)
                {
                    _temporaryPoint = InputActionReference.Create(point);
                    _inputModule.point = _temporaryPoint;
                }
            }
            if (_originalLeftClick == null || _originalLeftClick.action == null)
            {
                var click = actions?.FindAction("UI/Click");
                if (click != null)
                {
                    _temporaryLeftClick = InputActionReference.Create(click);
                    _inputModule.leftClick = _temporaryLeftClick;
                }
            }
            if (_originalScroll == null || _originalScroll.action == null)
            {
                var scroll = actions?.FindAction("UI/ScrollWheel");
                if (scroll != null)
                {
                    _temporaryScroll = InputActionReference.Create(scroll);
                    _inputModule.scrollWheel = _temporaryScroll;
                }
            }
        }

        private void ReleaseCheatInput()
        {
            RestoreInputModule();
            foreach (var pair in _blockedRaycasters)
            {
                if (pair.Key != null) pair.Key.enabled = pair.Value;
            }
            _blockedRaycasters.Clear();
        }

        private void RestoreInputModule()
        {
            if (_inputModule != null)
            {
                if (_temporaryPoint != null && _inputModule.point == _temporaryPoint)
                    _inputModule.point = _originalPoint;
                if (_temporaryLeftClick != null && _inputModule.leftClick == _temporaryLeftClick)
                    _inputModule.leftClick = _originalLeftClick;
                if (_temporaryScroll != null && _inputModule.scrollWheel == _temporaryScroll)
                    _inputModule.scrollWheel = _originalScroll;
            }

            if (_temporaryPoint != null) Destroy(_temporaryPoint);
            if (_temporaryLeftClick != null) Destroy(_temporaryLeftClick);
            if (_temporaryScroll != null) Destroy(_temporaryScroll);
            _inputModule = null;
            _originalPoint = null;
            _originalLeftClick = null;
            _originalScroll = null;
            _temporaryPoint = null;
            _temporaryLeftClick = null;
            _temporaryScroll = null;
        }

        private void ShowTab(Action tab)
        {
            _currentTab = tab;
            Refresh();
        }

        private void Refresh()
        {
            _body.Clear();
            _message.text = string.Empty;
            _currentTab?.Invoke();
        }

        private static T Loaded<T>() where T : UnityEngine.Object => Resources.FindObjectsOfTypeAll<T>().FirstOrDefault();

        private void BuildStages()
        {
            var unlock = Loaded<UnlockStageSaveDataSO>();
            var progress = Loaded<StageProgressSaveDataSO>();
            var manager = Resources.Load<CheatReferencesSO>("Cheats/CheatReferences")?.StageManager;
            var orderedStages = manager != null ? StageListField?.GetValue(manager) as List<StageDataSO> : null;
            if (unlock == null || progress == null || orderedStages == null || _stageRow == null || _missionRow == null)
            {
                Notice("스테이지 데이터가 아직 로드되지 않았습니다.");
                return;
            }

            foreach (var stage in orderedStages.Where(s => s != null && s.isStage && !string.IsNullOrEmpty(s.ID)))
            {
                var stageView = _stageRow.CloneTree();
                stageView.Q<Label>("stage-name").text =
                    string.IsNullOrEmpty(stage.DisplayName) ? stage.name : stage.DisplayName;
                bool active = unlock.data.unlockInfoList?.Any(x => x.stageData == stage.ID && x.isUnlocked) ?? false;
                var stageToggle = stageView.Q<Toggle>("stage-toggle");
                stageToggle.SetValueWithoutNotify(active);
                stageToggle.RegisterValueChangedCallback(evt => SetStage(stage, evt.newValue, unlock));
                var missionList = stageView.Q<VisualElement>("mission-list");
                stageView.Q<Label>("mission-heading").style.display =
                    stage.missions.Any(m => m != null) ? DisplayStyle.Flex : DisplayStyle.None;
                foreach (var mission in stage.missions.Where(m => m != null))
                {
                    var missionView = _missionRow.CloneTree();
                    string name = MissionName(mission);
                    var missionToggle = missionView.Q<Toggle>("mission-toggle");
                    missionToggle.label = name;
                    missionToggle.SetValueWithoutNotify(progress.IsMissionCompleted(stage.ID, mission.ID));
                    missionToggle.RegisterValueChangedCallback(evt => SetMission(stage, mission, evt.newValue, progress));
                    string reward = mission.rewardData == null ? "없음" :
                        string.IsNullOrWhiteSpace(mission.rewardData.DisplayName)
                            ? mission.rewardData.name : mission.rewardData.DisplayName;
                    missionView.Q<Label>("mission-reward").text = "보상: " + reward;
                    missionList.Add(missionView);
                }
                _body.Add(stageView);
            }
        }

        private static string MissionName(MissionDataSO mission)
        {
            try
            {
                var logic = mission.GetInstance();
                if (logic != null)
                {
                    string objective = mission.GetObjectiveDescription(logic);
                    if (!string.IsNullOrWhiteSpace(objective)) return objective;
                }
            }
            catch (Exception) { /* 미션 로직이 초기화 전 설명을 지원하지 않으면 에셋 이름 사용 */ }
            return mission.name;
        }

        private void SetStage(StageDataSO stage, bool active, UnlockStageSaveDataSO save)
        {
            if (save.data.unlockInfoList == null) save.data.unlockInfoList = new List<UnlockStageInfo>();
            var entry = save.data.unlockInfoList.FirstOrDefault(x => x.stageData == stage.ID);
            if (entry == null)
                save.data.unlockInfoList.Add(new UnlockStageInfo(stage.ID, stage.DisplayName, active));
            else
                entry.isUnlocked = active;

            // SaveFile은 관리자의 현재 상태로 데이터를 다시 덮는다. 데이터를 기록한 뒤
            // LoadFile로 관리자와 화면의 활성 목록을 동시에 새로 만든다.
            save.data.Save(save.GetPath());
            save.LoadFile();
            Notice("스테이지 상태를 저장했습니다. 타이틀로 이동합니다.");
            ReturnToTitle();
        }

        private void SetMission(StageDataSO stage, MissionDataSO mission, bool completed, StageProgressSaveDataSO save)
        {
            if (save.data.stages == null) save.data.stages = new List<StageMissionProgressData>();
            var stageProgress = save.data.stages.FirstOrDefault(x => x.stageId == stage.ID);
            if (stageProgress == null)
            {
                stageProgress = new StageMissionProgressData { stageId = stage.ID };
                save.data.stages.Add(stageProgress);
            }
            var entry = stageProgress.missions.FirstOrDefault(x => x.missionId == mission.ID);
            if (entry == null)
                stageProgress.missions.Add(new MissionProgressData { missionId = mission.ID, isCompleted = completed });
            else
                entry.isCompleted = completed;

            save.data.Save(save.GetPath());
            save.LoadFile();
            Notice("미션 상태를 저장했습니다. 타이틀로 이동합니다.");
            ReturnToTitle();
        }

        private static void ReturnToTitle()
        {
            if (SceneManager.GetActiveScene().name == "Title") return;
            Time.timeScale = 1f;
            SceneManager.LoadScene("Title");
        }

        private void BuildSouls()
        {
            var save = Loaded<AcquiredSoulSaveDataSO>();
            var inventory = FindAnyObjectByType<SoulInventory>();
            var souls = Resources.FindObjectsOfTypeAll<SoulDataSO>()
                .Where(s => s != null && !string.IsNullOrEmpty(s.ID))
                .GroupBy(s => s.ID).Select(g => g.First()).OrderBy(s => s.name).ToList();
            if (save == null || souls.Count == 0 || _soulRow == null)
            {
                Notice("권능 데이터가 아직 로드되지 않았습니다.");
                return;
            }

            foreach (var soul in souls)
            {
                var row = _soulRow.CloneTree();
                var icon = row.Q<VisualElement>("soul-icon");
                if (soul.soulItemIcon != null)
                    icon.style.backgroundImage = new StyleBackground(soul.soulItemIcon);
                else
                    icon.style.display = DisplayStyle.None;
                var toggle = row.Q<Toggle>("soul-toggle");
                toggle.label = string.IsNullOrEmpty(soul.DisplayName) ? soul.name : soul.DisplayName;
                toggle.SetValueWithoutNotify(inventory != null ? inventory.Has(soul) :
                    (save.data.unlockInfoList?.Any(x => x.soulData == soul.ID && x.isUnlocked) ?? false));
                toggle.RegisterValueChangedCallback(evt => SetSoul(soul, evt.newValue, save));
                _body.Add(row);
            }
        }

        private void SetSoul(SoulDataSO soul, bool active, AcquiredSoulSaveDataSO save)
        {
            var equipped = Loaded<EquipSoulSaveDataSO>();
            var player = FindAnyObjectByType<Player>();
            bool runtimeEquipped = player != null &&
                player.GetModule<PlayerSoulManagement>()?.GetEquipSoul(soul.soulType) == soul;
            bool wasEquipped = runtimeEquipped || equipped != null &&
                (equipped.data.godData == soul.ID || equipped.data.devilData == soul.ID);
            var inventory = FindAnyObjectByType<SoulInventory>();
            var channel = Resources.Load<CheatReferencesSO>("Cheats/CheatReferences")?.SkillChannel;
            if (inventory != null && channel != null)
            {
                channel.RaiseEvent(SkillEvents.SoulActiveEvent.Initializer(soul, active));
                save.SaveFile();
                var model = FindAnyObjectByType<SoulModel>();
                if (model != null && model.SoulDatas != null)
                    model.SoulDatas = model.SoulDatas.Where(inventory.Has).Distinct().ToList();
                FinishSoulChange(soul, active, equipped, wasEquipped);
                return;
            }

            if (save.data.unlockInfoList == null) save.data.unlockInfoList = new List<UnlockSoulInfo>();
            foreach (var loadedSoul in Resources.FindObjectsOfTypeAll<SoulDataSO>()
                         .Where(x => x != null && !string.IsNullOrEmpty(x.ID))
                         .GroupBy(x => x.ID).Select(x => x.First()))
            {
                if (save.data.unlockInfoList.All(x => x.soulData != loadedSoul.ID))
                    save.data.unlockInfoList.Add(new UnlockSoulInfo(loadedSoul.ID, false));
            }
            var entry = save.data.unlockInfoList.FirstOrDefault(x => x.soulData == soul.ID);
            if (entry == null)
                save.data.unlockInfoList.Add(new UnlockSoulInfo(soul.ID, active));
            else
                entry.isUnlocked = active;
            save.data.Save(save.GetPath());
            save.LoadFile();
            FinishSoulChange(soul, active, equipped, wasEquipped);
        }

        private void FinishSoulChange(SoulDataSO soul, bool active, EquipSoulSaveDataSO equipped, bool wasEquipped)
        {
            if (!active && wasEquipped && equipped != null)
            {
                if (equipped.data.godData == soul.ID) equipped.data.godData = null;
                if (equipped.data.devilData == soul.ID) equipped.data.devilData = null;
                equipped.data.Save(equipped.GetPath());
                Notice("장착 중인 권능을 잠갔습니다. 타이틀로 이동합니다.");
                ReturnToTitle();
                return;
            }
            Notice("권능 상태를 저장하고 현재 인벤토리에 반영했습니다.");
        }

        private void BuildPlayer()
        {
            var player = FindAnyObjectByType<Player>();
            if (player == null || _playerPanel == null || _statRow == null)
            {
                Notice("플레이어가 있는 씬에서 스탯과 무적을 조작할 수 있습니다.");
                return;
            }

            var playerView = _playerPanel.CloneTree();
            _body.Add(playerView);
            var invincible = playerView.Q<Toggle>("invincible-toggle");
            invincible.SetValueWithoutNotify(_invincible);
            invincible.RegisterValueChangedCallback(evt =>
            {
                _invincible = evt.newValue;
                ApplyInvincibility();
            });

            var stats = player.GetModule<EntityStatCompo>();
            if (stats == null)
            {
                Notice("플레이어 스탯 컴포넌트를 찾지 못했습니다.");
                return;
            }

            var statList = Resources.Load<CheatReferencesSO>("Cheats/CheatReferences")?.PlayerStatList;
            if (statList == null || statList.statOverrides == null)
            {
                Notice("플레이어 스탯 목록을 찾지 못했습니다.");
                return;
            }

            var statListView = playerView.Q<VisualElement>("stat-list");
            var seen = new HashSet<string>();
            foreach (var statOverride in statList.statOverrides)
            {
                var source = statOverride.Stat;
                if (source == null || string.IsNullOrEmpty(source.statName) || !seen.Add(source.statName)) continue;
                if (!stats.TryGetStat(source, out var current) || current == null) continue;
                var stat = current;
                var row = _statRow.CloneTree();
                row.Q<Label>("stat-name").text =
                    string.IsNullOrEmpty(stat.DisplayName) ? stat.statName : stat.DisplayName;
                var currentValue = row.Q<TextField>("current-value");
                currentValue.isReadOnly = true;
                currentValue.SetValueWithoutNotify(stat.Value.ToString("0.###", CultureInfo.InvariantCulture));
                row.schedule.Execute(() => currentValue.SetValueWithoutNotify(
                    stat.Value.ToString("0.###", CultureInfo.InvariantCulture))).Every(200);
                var newValue = row.Q<FloatField>("new-value");
                newValue.SetValueWithoutNotify(stat.BaseValue);
                row.Q<Button>("apply-button").clicked += () =>
                {
                    if (float.IsNaN(newValue.value) || float.IsInfinity(newValue.value))
                    {
                        Notice("유효한 숫자를 입력해 주세요.");
                        return;
                    }
                    stat.BaseValue += newValue.value - stat.Value;
                    currentValue.value = stat.Value.ToString("0.###", CultureInfo.InvariantCulture);
                    Notice(stat.statName + " 스탯을 적용했습니다.");
                };
                statListView.Add(row);
            }
        }

        private void BuildDataReset()
        {
            if (_dataResetPanel == null)
            {
                Notice("데이터 초기화 UI를 찾지 못했습니다.");
                return;
            }

            var view = _dataResetPanel.CloneTree();
            _body.Add(view);
            view.Q<Label>("data-path").text = Application.persistentDataPath;

            var button = view.Q<Button>("reset-data-button");
            var confirmation = view.Q<Label>("reset-confirm-message");
            bool awaitingConfirmation = false;
            button.clicked += () =>
            {
                if (!awaitingConfirmation)
                {
                    awaitingConfirmation = true;
                    button.text = "삭제 확정";
                    confirmation.text = "다시 누르면 이 경로의 하위 폴더만 삭제하고 게임을 종료합니다.";
                    return;
                }

                try
                {
                    string path = Application.persistentDataPath;
                    if (string.IsNullOrWhiteSpace(path) || !System.IO.Path.IsPathRooted(path))
                        throw new IOException("persistentDataPath가 유효한 절대 경로가 아닙니다.");

                    string fullPath = System.IO.Path.GetFullPath(path);
                    if (Directory.GetParent(fullPath) == null)
                        throw new IOException("드라이브 또는 파일 시스템 루트는 삭제할 수 없습니다.");
                    if (File.Exists(fullPath))
                        throw new IOException("persistentDataPath가 폴더가 아닙니다.");

                    if (Directory.Exists(fullPath))
                    {
                        foreach (string childDirectory in Directory.GetDirectories(fullPath))
                            Directory.Delete(childDirectory, true);
                    }

                    button.SetEnabled(false);
                    confirmation.text = "하위 폴더를 삭제했습니다. 게임을 종료합니다.";
                    Debug.Log($"[CheatEditor] Deleted persistent data child directories: {fullPath}");
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                }
                catch (Exception exception)
                {
                    awaitingConfirmation = false;
                    button.text = "하위 폴더 삭제";
                    confirmation.text = "삭제 실패: " + exception.Message;
                    Debug.LogError($"[CheatEditor] Failed to delete persistent data: {exception}");
                }
            };
        }

        private void BuildBattlefieldTravel()
        {
            var stageManager = Resources.Load<CheatReferencesSO>("Cheats/CheatReferences")?.StageManager;
            var orderedStages = stageManager != null ? StageListField?.GetValue(stageManager) as List<StageDataSO> : null;
            var catalog = Resources.Load<CheatBattlefieldCatalogSO>("Cheats/CheatBattlefieldCatalog");
            if (orderedStages == null || catalog == null || _battlefieldStageRow == null || _battlefieldRow == null)
            {
                Notice("전투 이동 목록을 찾지 못했습니다.");
                return;
            }

            foreach (var stage in orderedStages.Where(stage => stage != null && stage.isStage))
            {
                var group = catalog.stages.FirstOrDefault(entry => entry.stage == stage);
                var stageView = _battlefieldStageRow.CloneTree();
                stageView.Q<Label>("battlefield-stage-name").text =
                    string.IsNullOrWhiteSpace(stage.DisplayName) ? stage.name : stage.DisplayName;
                var list = stageView.Q<VisualElement>("battlefield-list");
                var empty = stageView.Q<Label>("battlefield-empty");
                bool isTutorial = stage.sceneName == SceneNameEnum.Tutorial;

                if (group == null || group.battlefields.Count == 0)
                    empty.text = "등록된 배틀필드 없음";
                else
                    empty.style.display = DisplayStyle.None;

                if (isTutorial)
                {
                    empty.text = "튜토리얼은 이동할 수 없습니다.";
                    empty.style.display = DisplayStyle.Flex;
                }

                foreach (var entry in group?.battlefields ?? Enumerable.Empty<CheatBattlefieldEntry>())
                {
                    if (entry?.battlefield == null) continue;
                    var row = _battlefieldRow.CloneTree();
                    var button = row.Q<Button>("battlefield-move-button");
                    button.text = entry.battlefield.name;
                    button.SetEnabled(!isTutorial);
                    if (!isTutorial)
                    {
                        var destination = entry;
                        button.clicked += () => StartBattlefieldTravel(stage, destination);
                    }
                    list.Add(row);
                }
                _body.Add(stageView);
            }
        }

        private void StartBattlefieldTravel(StageDataSO stage, CheatBattlefieldEntry entry)
        {
            if (_isTraveling || stage == null || entry?.battlefield == null ||
                stage.sceneName == SceneNameEnum.Tutorial) return;

            string sceneName = stage.sceneName.ToString();
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Notice($"{sceneName} 씬이 빌드 목록에 없습니다.");
                return;
            }

            _isTraveling = true;
            SetOpen(false);
            StartCoroutine(TravelToBattlefield(sceneName, entry));
        }

        private IEnumerator TravelToBattlefield(string sceneName, CheatBattlefieldEntry entry)
        {
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                var load = SceneManager.LoadSceneAsync(sceneName);
                if (load == null)
                {
                    Debug.LogError($"[CheatEditor] Could not load battlefield scene: {sceneName}");
                    _isTraveling = false;
                    yield break;
                }
                yield return load;
                yield return null; // 새 씬의 Start와 기본 플레이어 배치를 마친다.
            }

            Player player = null;
            CombatTrigger trigger = null;
            for (int frame = 0; frame < 30; frame++)
            {
                player = FindAnyObjectByType<Player>();
                trigger = FindObjectsByType<CombatTrigger>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                    .FirstOrDefault(candidate => candidate.gameObject.scene == SceneManager.GetActiveScene() &&
                        BattlefieldField?.GetValue(candidate) is BattlefieldDataSO data &&
                        data == entry.battlefield &&
                        (string.IsNullOrEmpty(entry.triggerParentName) ||
                         candidate.transform.parent?.name == entry.triggerParentName));
                if (player != null && trigger != null) break;
                yield return null;
            }

            if (player == null || trigger == null)
                Debug.LogError($"[CheatEditor] Player or combat trigger not found: {sceneName}/{entry.battlefield.name}");
            else
                TeleportBeforeTrigger(player, trigger);

            _isTraveling = false;
        }

        private static void TeleportBeforeTrigger(Player player, CombatTrigger trigger)
        {
            var triggerCollider = trigger.GetComponent<Collider>();
            if (triggerCollider == null)
            {
                Debug.LogError($"[CheatEditor] Combat trigger has no collider: {trigger.name}");
                return;
            }

            var playerCollider = player.GetComponentsInChildren<Collider>()
                .FirstOrDefault(collider => collider.enabled && !collider.isTrigger);
            float halfWidth = playerCollider != null ? playerCollider.bounds.extents.x : 0.5f;
            float feetOffset = playerCollider != null
                ? player.transform.position.y - playerCollider.bounds.min.y : 0f;
            Bounds bounds = triggerCollider.bounds;
            float x = bounds.min.x - halfWidth - 0.5f;
            float z = bounds.center.z;
            float y = bounds.min.y + feetOffset;

            int groundLayer = LayerMask.GetMask("Ground");
            var rayOrigin = new Vector3(x, bounds.max.y + 10f, z);
            if (Physics.Raycast(rayOrigin, Vector3.down, out var hit, 200f,
                    groundLayer, QueryTriggerInteraction.Ignore))
                y = hit.point.y + feetOffset;

            var destination = new Vector3(x, y, z);
            var body = player.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.position = destination;
            }
            else
                player.transform.position = destination;
            Physics.SyncTransforms();
            Debug.Log($"[CheatEditor] Moved player before {trigger.name} at {destination}.");
        }

        private void ApplyInvincibility()
        {
            var player = FindAnyObjectByType<Player>();
            var health = player != null ? player.GetModule<HealthModule>() : null;
            if (health == null) return;
            if (_controlledHealth != health)
            {
                RestoreHealth();
                _controlledHealth = health;
                _originalDamageable = health.CanDamageable;
            }
            health.CanDamageable = _invincible ? false : _originalDamageable;
        }

        private void RestoreHealth()
        {
            if (_controlledHealth != null) _controlledHealth.CanDamageable = _originalDamageable;
        }

        private void Notice(string message) => _message.text = message;
    }
}
