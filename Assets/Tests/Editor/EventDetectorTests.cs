using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace SmartDebugger.Tests
{
    public sealed class EventDetectorTests
    {
        [Test]
        public void SharedAssetCreatesIndependentRuntimeStateAndSkipsEmptyEntries()
        {
            var asset = ScriptableObject.CreateInstance<CountingEventDetector>();
            var disabled = ScriptableObject.CreateInstance<KeyEventDetectorFactory>();
            try
            {
                var open = new List<IEventDetector>();
                var close = new List<IEventDetector>();
                var create = typeof(SmartDebug).GetMethod("CreateEventDetectors",
                    BindingFlags.Static | BindingFlags.NonPublic);
                var assets = new EventDetectorFactory[] { null, disabled, asset };
                create.Invoke(null, new object[] { assets, open, null });
                create.Invoke(null, new object[] { assets, close, null });
                Assert.That(open.Count, Is.EqualTo(1));
                Assert.That(close.Count, Is.EqualTo(1));
                Assert.That(open[0], Is.Not.SameAs(close[0]));
                Assert.That(open[0].IsTriggered(), Is.False);
                Assert.That(open[0].IsTriggered(), Is.True);
                Assert.That(close[0].IsTriggered(), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(asset);
                Object.DestroyImmediate(disabled);
            }
        }

        [Test]
        public void MultiTapAssetCreatesFreshDetectors()
        {
            var asset = ScriptableObject.CreateInstance<MultiTapEventDetectorFactory>();
            try
            {
                Assert.That(asset.CreateDetector(), Is.Not.Null);
                Assert.That(asset.CreateDetector(), Is.Not.SameAs(asset.CreateDetector()));
            }
            finally { Object.DestroyImmediate(asset); }
        }

        [Test]
        public void ConcreteFactoriesUseOnlyTheProvidedIntegration()
        {
            var first = new DetectorTrackingIntegration();
            var second = new DetectorTrackingIntegration();
            var key = new KeyShortcut { KeyCode = KeyCode.F1 };
            var tap = new TapEvent { TouchCount = 3, TapCount = 3, Interval = 0.5f };
            KeyEventDetectorFactory.Create(default, first);
            MultiTapEventDetectorFactory.Create(default, first);
            Assert.That(first.KeyCalls, Is.Zero);
            Assert.That(first.TapCalls, Is.Zero);
            KeyEventDetectorFactory.Create(key, first);
            MultiTapEventDetectorFactory.Create(tap, second);
            Assert.That(first.KeyCalls, Is.EqualTo(1));
            Assert.That(first.TapCalls, Is.Zero);
            Assert.That(second.KeyCalls, Is.Zero);
            Assert.That(second.TapCalls, Is.EqualTo(1));
            Assert.That(KeyEventDetectorFactory.Create(key), Is.TypeOf<LegacyKeyEventDetector>());
            Assert.That(MultiTapEventDetectorFactory.Create(tap), Is.TypeOf<LegacyMultiTapEventDetector>());
            Assert.That(first.KeyCalls, Is.EqualTo(1));
            Assert.That(second.TapCalls, Is.EqualTo(1));
        }


    }

    public sealed class CountingEventDetector : EventDetectorFactory
    {
        public override IEventDetector CreateDetector(InputIntegration inputIntegration = null) => new Counter();

        private sealed class Counter : IEventDetector
        {
            private int _count;
            public bool IsTriggered() => ++_count == 2;
        }
    }

    public sealed class DetectorTrackingIntegration : InputIntegration
    {
        public int KeyCalls;
        public int TapCalls;
        public override IEventDetector CreateKeyDetector(KeyShortcut shortcut) { KeyCalls++; return null; }
        public override IEventDetector CreateMultiTapDetector(TapEvent tapEvent) { TapCalls++; return null; }
        public override void AddInputModule(GameObject eventSystem) { }
    }

}
