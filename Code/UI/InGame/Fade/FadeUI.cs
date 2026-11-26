using System;
using Code.UI.InGame.StageIntro;
using Code.UI.InGame.StageResult;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.UI.InGame.Fade
{
    [DefaultExecutionOrder(-1000)]
    public class FadeUI : MonoBehaviour
    {
        private static FadeUI instance;

        public static bool IsSceneTransitionActive { get; private set; }

        [SerializeField] private GameEventChannelSO uiEventChannel;
        [SerializeField] private UIViewElement fadeUIElement;
        [SerializeField] private bool controlInputOnStartFade = true;
        [SerializeField] private Canvas canvas;
        [SerializeField] private PlayerInputSO playerInput;
        [SerializeField] private UIInputSO uiInput;
        [SerializeField] private FadeLoadingUI fadeLoadingUI;
        [SerializeField] private StageIntroPresenter stageIntroUI;
        [SerializeField] private StageResultPresenter stageResultUI;

        private bool _listenersRegistered;
        private int _lastInitializedSceneHandle = -1;
        private bool _isPrimaryInstance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            instance = null;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                instance.ApplySceneFadeConfiguration(this);
                Destroy(gameObject);
                return;
            }

            fadeUIElement.gameObject.SetActive(true);

            instance = this;
            _isPrimaryInstance = true;
            transform.SetParent(null, true);
            DontDestroyOnLoad(gameObject);

            if (canvas != null)
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = 5000;
            }

            uiEventChannel.AddListener<UIFadeStartEvent>(HandleUIFadeStart);
            uiEventChannel.AddListener<UIFadeStartAsyncEvent>(HandleUIFadeStartAsync);
            uiEventChannel.AddListener<UIFadeInOutEvent>(HandleUIFadeInOut);
            SceneManager.sceneLoaded += HandleSceneLoaded;
            _listenersRegistered = true;

            InitializeSceneState(SceneManager.GetActiveScene()).Forget();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
                IsSceneTransitionActive = false;
            }

            if (!_isPrimaryInstance)
                return;

            SceneManager.sceneLoaded -= HandleSceneLoaded;

            if (!_listenersRegistered)
                return;

            uiEventChannel.RemoveListener<UIFadeStartEvent>(HandleUIFadeStart);
            uiEventChannel.RemoveListener<UIFadeStartAsyncEvent>(HandleUIFadeStartAsync);
            uiEventChannel.RemoveListener<UIFadeInOutEvent>(HandleUIFadeInOut);
            _listenersRegistered = false;
        }

        private UniTask InitializeSceneState(Scene scene)
        {
            if (fadeUIElement == null)
                return UniTask.CompletedTask;

            if (scene.handle == _lastInitializedSceneHandle)
                return UniTask.CompletedTask;

            _lastInitializedSceneHandle = scene.handle;

            if (canvas != null)
                canvas.enabled = true;

            fadeLoadingUI?.SetProgress(1f);
            fadeLoadingUI?.Show();
            return RunStartFadeSequence(scene);
        }

        private async UniTask RunStartFadeSequence(Scene scene)
        {
            float previousTimeScale = Time.timeScale;
            IsSceneTransitionActive = true;
            Time.timeScale = 0f;

            try
            {
                if (controlInputOnStartFade)
                {
                    playerInput.SetEnabled(false);
                    uiInput.SetEnabled(false);
                }

                fadeUIElement.PlayEffect(UIStringKeys.ShowKey).Forget();
                await fadeUIElement.AddState(UIStringKeys.ShowKey, 10, true);
                await UniTask.NextFrame();
                if (fadeLoadingUI != null)
                    await fadeLoadingUI.HideAsync();
                if (stageIntroUI != null)
                    await stageIntroUI.PlayPresentation();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                try
                {
                    await FadeOut(null, true, controlInputOnStartFade);
                }
                finally
                {
                    Time.timeScale = previousTimeScale;
                    IsSceneTransitionActive = false;
                }
            }
        }

        private void Update()
        {
            if (IsSceneTransitionActive && Time.timeScale != 0f)
                Time.timeScale = 0f;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            DestroyDuplicateFadeUIs();
            InitializeSceneState(scene).Forget();
        }

        private void DestroyDuplicateFadeUIs()
        {
            FadeUI[] fadeUIs = FindObjectsByType<FadeUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (FadeUI fadeUI in fadeUIs)
            {
                if (fadeUI == null || fadeUI == this)
                    continue;

                ApplySceneFadeConfiguration(fadeUI);
                Destroy(fadeUI.gameObject);
            }
        }

        private void ApplySceneFadeConfiguration(FadeUI sourceFadeUI)
        {
            if (sourceFadeUI == null || sourceFadeUI == this)
                return;

            controlInputOnStartFade = sourceFadeUI.controlInputOnStartFade;
            stageIntroUI = sourceFadeUI.stageIntroUI;
            stageResultUI = sourceFadeUI.stageResultUI;
        }

        private async void HandleUIFadeInOut(UIFadeInOutEvent obj)
        {
            await FadeIn(obj.Callback);
            await UniTask.WaitForSeconds(obj.Delay, true);
            FadeOut(null, obj.IsInputEntered).Forget();
        }

        private void HandleUIFadeStart(UIFadeStartEvent obj)
        {
            if (obj.IsFadeIn)
                FadeIn(obj.Callback).Forget();
            else
                FadeOut(obj.Callback).Forget();
        }

        private async void HandleUIFadeStartAsync(UIFadeStartAsyncEvent obj)
        {
            if (obj.IsFadeIn)
            {
                fadeLoadingUI?.Hide();
                await FadeIn();

                StageResultPresenter resultUI = ResolveStageResultUI();
                if (resultUI != null && resultUI.HasPendingPresentation())
                {
                    await resultUI.PlayPresentation();
                }
                else
                {
                    resultUI?.ClearPendingPresentation();
                }

                if (obj.ProgressUniTask != null)
                {
                    fadeLoadingUI?.SetProgress(0f);
                    fadeLoadingUI?.Show();
                }
            }
            else
            {
                await FadeOut();
                fadeLoadingUI?.Hide();
            }

            if (obj.UniTask != null)
                await obj.UniTask();

            if (obj.ProgressUniTask != null)
            {
                IProgress<float> progress = fadeLoadingUI == null
                    ? null
                    : new Progress<float>(fadeLoadingUI.SetProgress);

                await obj.ProgressUniTask(progress);
                fadeLoadingUI?.SetProgress(1f);
            }
        }

        private StageResultPresenter ResolveStageResultUI()
        {
            if (stageResultUI != null)
                return stageResultUI;

            StageResultPresenter[] stageResultUIs =
                FindObjectsByType<StageResultPresenter>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (stageResultUIs.Length > 0)
                stageResultUI = stageResultUIs[0];

            return stageResultUI;
        }

        private async UniTask FadeOut(Action callback = null, bool isInputEntered = true, bool updateInput = true)
        {
            if (fadeUIElement == null) return;
            // fadeUIElement.PlayFeedback(UIStringKeys.FadeKey);
            fadeUIElement.PlayEffect(UIStringKeys.HideKey).Forget();
            await UniTask.WhenAll(fadeUIElement.RemoveState(UIStringKeys.ShowKey));
            if (canvas)
                canvas.enabled = false;
            uiEventChannel.RaiseEvent(UIEvents.UIFadeCompleteEvent.Initializer(false));
            if (updateInput)
            {
                playerInput.SetEnabled(isInputEntered);
                uiInput.SetEnabled(isInputEntered);
            }
            if (callback != null)
                callback();
        }

        private async UniTask FadeIn(Action callback = null)
        {
            if (fadeUIElement == null) return;
            if (canvas)
                canvas.enabled = true;
            playerInput.SetEnabled(false);
            uiInput.SetEnabled(false);
            await fadeUIElement.AddState(UIStringKeys.ShowKey, 10, true);
            fadeUIElement.PlayEffect(UIStringKeys.ShowKey).Forget();
            uiEventChannel.RaiseEvent(UIEvents.UIFadeCompleteEvent.Initializer(true));
            if (callback != null)
                callback();
        }
    }
}
