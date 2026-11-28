using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.Scripting;

[assembly: AlwaysLinkAssembly]

namespace SmartDebugger
{
    [Preserve]
    public sealed class InputSystemIntegration : InputIntegration
    {
        public override IEventDetector CreateKeyDetector(KeyShortcut shortcut)
        {
            return shortcut.IsEnable ? new InputSystemKeyEventDetector(shortcut) : null;
        }

        public override IEventDetector CreateMultiTapDetector(TapEvent tapEvent)
        {
            return tapEvent.IsEnable ? new InputSystemMultiTapEventDetector(tapEvent) : null;
        }

        public override void AddInputModule(GameObject eventSystem)
        {
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }
    }
}
