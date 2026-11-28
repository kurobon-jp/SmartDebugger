using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SmartDebugger
{
    public class SmartDebug : MonoBehaviour
    {
        private static SmartDebug _instance;
        private InputIntegration _inputIntegration;

        [SerializeField] private SDCanvas _canvas;
        [SerializeField] private ErrorIndicator _indicator;
        
        private readonly List<IEventDetector> _openEventDetectors = new();
        private readonly List<IEventDetector> _closeEventDetectors = new();
        private readonly FieldLayouts _fieldLayouts = new();

        public LogReceiver LogReceiver { get; private set; }
        internal FrameRecorder FrameRecorder { get; private set; }

        internal FieldLayouts FieldLayouts => _fieldLayouts;

        public static SmartDebug Instance
        {
            get
            {
                InitializeInternal(false);
                return _instance;
            }
        }

        public bool IsCanvasVisible => _canvas.gameObject.activeSelf;

        public event Action<bool> OnCanvasVisibilityChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnSceneLoaded()
        {
            if (!Application.isPlaying || SDSettings.GetInstance() is not { IsAutoInitialize: true }) return;
            Initialize();
        }

        public static void Initialize()
        {
            InitializeInternal(true);
        }

        private static void InitializeInternal(bool force)
        {
            if (_instance != null) return;
            if (!SDSettings.Instance.IsAutoInitialize && !force)
            {
                throw new InvalidOperationException("SmartDebug is not initialized");
            }
            var prefab = SDSettings.Instance.LoadPrefab<SmartDebug>("SmartDebug");
            _instance = Instantiate(prefab);
            if (SDSettings.Instance.IsDontDestroyOnLoad)
            {
                DontDestroyOnLoad(_instance.gameObject);
            }

            SDSettings.Instance.BugReporter?.Initialize();
        }

        private void Awake()
        {
            var settings = SDSettings.Instance;
            _inputIntegration = InputIntegration.CreateDefault();
            _inputIntegration?.Initialize();
            LogReceiver = new LogReceiver(settings.MaxLogEntries);
            FrameRecorder = new FrameRecorder();
            if (settings.IsAutoGenerateEventSystem && EventSystem.current == null)
            {
                var go = new GameObject("EventSystem");
                go.AddComponent<EventSystem>();
                if (_inputIntegration != null)
                    _inputIntegration.AddInputModule(go);
                else
                    go.AddComponent<StandaloneInputModule>();
            }

            CreateEventDetectors(settings.OpenEvents, _openEventDetectors, _inputIntegration);
            CreateEventDetectors(settings.CloseEvents, _closeEventDetectors, _inputIntegration);

            LogReceiver.OnAdded += OnLogAdded;
        }

        private static void CreateEventDetectors(EventDetectorFactory[] assets, List<IEventDetector> detectors, InputIntegration inputIntegration)
        {
            if (assets == null) return;
            foreach (var asset in assets)
            {
                if (asset == null) continue;
                var detector = asset.CreateDetector(inputIntegration);
                if (detector != null) detectors.Add(detector);
            }
        }

        private void OnLogAdded(LogEntry entry)
        {
            if (entry.Types != LogTypes.Error || !SDSettings.Instance.IsShowErrorIndicator || IsCanvasVisible) return;
            _indicator.Blink(entry.Message);
        }

        private void OnDestroy()
        {
            FrameRecorder?.Dispose();
            FrameRecorder = null;
            if (LogReceiver != null)
            {
                LogReceiver.OnAdded -= OnLogAdded;
                LogReceiver.Dispose();
            }
        }

        public void OpenCanvas()
        {
            if (IsCanvasVisible) return;
            _canvas.Open();
            _indicator.Clear();
            OnCanvasVisibilityChanged?.Invoke(true);
        }

        public void CloseCanvas()
        {
            if (!IsCanvasVisible) return;
            _canvas.Close();
            OnCanvasVisibilityChanged?.Invoke(false);
        }

        internal void ShowCanvas()
        {
            _canvas.SetAlpha(1f);
        }

        internal void HideCanvas()
        {
            _canvas.SetAlpha(0f);
        }

        private void LateUpdate()
        {
            LogReceiver?.Update();
            FrameRecorder?.Sample();
            if (!IsCanvasVisible)
            {
                foreach (var detector in _openEventDetectors)
                {
                    if (!detector.IsTriggered()) continue;
                    OpenCanvas();
                    break;
                }
            }
            else
            {
                foreach (var detector in _closeEventDetectors)
                {
                    if (!detector.IsTriggered()) continue;
                    CloseCanvas();
                    break;
                }
            }
        }

        public void AddFieldLayout(IFieldLayout fieldLayout)
        {
            _fieldLayouts.Add(fieldLayout);
        }

        public void RemoveFieldLayout(IFieldLayout fieldLayout)
        {
            _fieldLayouts.Remove(fieldLayout);
        }
    }
}
