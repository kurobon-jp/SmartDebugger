using UnityEngine;

namespace SmartDebugger
{
    [CreateAssetMenu(menuName = "SmartDebugger/Event Detectors/Multi Tap", fileName = "MultiTapEventDetectorFactory")]
    public sealed class MultiTapEventDetectorFactory : EventDetectorFactory
    {
        [SerializeField] private TapEvent _tapEvent = new()
        {
            TouchCount = 3,
            TapCount = 3,
            Interval = 0.5f
        };

        public TapEvent TapEvent => _tapEvent;

        public override IEventDetector CreateDetector(InputIntegration inputIntegration = null)
        {
            return Create(_tapEvent, inputIntegration);
        }

        internal static IEventDetector Create(TapEvent settings, InputIntegration inputIntegration = null)
        {
            if (!settings.IsEnable) return null;
            return inputIntegration != null
                ? inputIntegration.CreateMultiTapDetector(settings)
                : new LegacyMultiTapEventDetector(settings);
        }
    }
}
