using System;
using UnityEngine;

namespace SmartDebugger
{
    /// <summary>Configures an optional input backend before SmartDebug creates its detectors and UI.</summary>
    public abstract class InputIntegration
    {
        internal static InputIntegration CreateDefault()
        {
            // The optional assembly is compiled only when Input System is installed and enabled.
            var type = Type.GetType("SmartDebugger.InputSystemIntegration, Unity.SmartDebugger.InputSystem");
            return type == null ? null : (InputIntegration)Activator.CreateInstance(type);
        }

        public virtual void Initialize() { }

        public virtual IEventDetector CreateKeyDetector(KeyShortcut shortcut)
        {
            return shortcut.IsEnable ? new LegacyKeyEventDetector(shortcut) : null;
        }

        public virtual IEventDetector CreateMultiTapDetector(TapEvent tapEvent)
        {
            return tapEvent.IsEnable ? new LegacyMultiTapEventDetector(tapEvent) : null;
        }

        public abstract void AddInputModule(GameObject eventSystem);
    }
}
