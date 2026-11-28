using UnityEngine;

namespace SmartDebugger
{
    public interface IEventDetector
    {
        bool IsTriggered();
    }

    /// <summary>Stores detector configuration and creates independent runtime state.</summary>
    public abstract class EventDetectorFactory : ScriptableObject
    {
        /// <summary>Creates a fresh detector, or returns null when disabled.</summary>
        public abstract IEventDetector CreateDetector(InputIntegration inputIntegration = null);
    }
}
