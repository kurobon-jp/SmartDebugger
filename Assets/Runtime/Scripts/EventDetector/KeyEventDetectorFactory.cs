using UnityEngine;

namespace SmartDebugger
{
    [CreateAssetMenu(menuName = "SmartDebugger/Event Detectors/Key", fileName = "KeyEventDetectorFactory")]
    public sealed class KeyEventDetectorFactory : EventDetectorFactory
    {
        [SerializeField] private KeyShortcut _shortcut;

        public KeyShortcut Shortcut => _shortcut;

        public override IEventDetector CreateDetector(InputIntegration inputIntegration = null)
        {
            return Create(_shortcut, inputIntegration);
        }

        internal static IEventDetector Create(KeyShortcut settings, InputIntegration inputIntegration = null)
        {
            if (!settings.IsEnable) return null;
            return inputIntegration != null
                ? inputIntegration.CreateKeyDetector(settings)
                : new LegacyKeyEventDetector(settings);
        }
    }
}
