using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SmartDebugger.Tests
{
    public class SliderBindingTests
    {
        private GameObject _instance;

        [TearDown]
        public void TearDown()
        {
            if (_instance != null) Object.DestroyImmediate(_instance);
        }

        [TestCase(60f, 30f, 120f, 75f)]
        [TestCase(-10f, -15f, -5f, -8f)]
        public void FloatSliderPreservesValueOnFirstDisplayAndReopen(
            float initialValue, float minValue, float maxValue, float updatedValue)
        {
            var field = CreateField<FloatSlider>("FloatSlider");
            var slider = field.GetComponentInChildren<Slider>();
            var variable = new FloatVariable("test", initialValue, minValue, maxValue);
            var notifications = 0;
            variable.OnValueChanged += _ => notifications++;

            // Bind before reading Value, as on the first visit to the Camera tab.
            field.Bind(variable);
            Assert.That(variable.Value, Is.EqualTo(initialValue));
            Assert.That(slider.value, Is.EqualTo(initialValue));
            Assert.That(notifications, Is.Zero);

            for (var i = 0; i < 2; i++)
            {
                _instance.SetActive(false);
                // These runtime components do not execute lifecycle callbacks
                // automatically in EditMode, so invoke the tab lifecycle here.
                InvokeLifecycle(field, "OnDisable");
                variable.Value = updatedValue;
                notifications = 0;
                _instance.SetActive(true);
                InvokeLifecycle(field, "OnEnable");

                Assert.That(variable.Value, Is.EqualTo(updatedValue));
                Assert.That(slider.value, Is.EqualTo(updatedValue));
                Assert.That(notifications, Is.Zero);

                // Also verify the prefab's event binding still accepts user changes.
                slider.value = initialValue;
                Assert.That(variable.Value, Is.EqualTo(initialValue));
                Assert.That(notifications, Is.EqualTo(1));
            }
        }

        [TestCase(60, 30, 120, 75)]
        [TestCase(-10, -15, -5, -8)]
        public void IntSliderPreservesValueOnFirstDisplayAndReopen(
            int initialValue, int minValue, int maxValue, int updatedValue)
        {
            var field = CreateField<IntSlider>("IntSlider");
            var slider = field.GetComponentInChildren<Slider>();
            var variable = new IntVariable("test", initialValue, minValue, maxValue);
            var notifications = 0;
            variable.OnValueChanged += _ => notifications++;

            field.Bind(variable);
            Assert.That(variable.Value, Is.EqualTo(initialValue));
            Assert.That(slider.value, Is.EqualTo(initialValue));
            Assert.That(notifications, Is.Zero);

            for (var i = 0; i < 2; i++)
            {
                _instance.SetActive(false);
                InvokeLifecycle(field, "OnDisable");
                variable.Value = updatedValue;
                notifications = 0;
                _instance.SetActive(true);
                InvokeLifecycle(field, "OnEnable");

                Assert.That(variable.Value, Is.EqualTo(updatedValue));
                Assert.That(slider.value, Is.EqualTo(updatedValue));
                Assert.That(notifications, Is.Zero);

                slider.value = initialValue;
                Assert.That(variable.Value, Is.EqualTo(initialValue));
                Assert.That(notifications, Is.EqualTo(1));
            }
        }

        private static void InvokeLifecycle(Component field, string method)
        {
            field.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(field, null);
        }

        private T CreateField<T>(string name) where T : Component
        {
            var relativePath = $"Runtime/Prefabs/Fields/{name}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                $"Packages/com.github.kurobon.smart_debugger/{relativePath}")
                ?? AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/{relativePath}");
            Assert.That(prefab, Is.Not.Null);
            _instance = Object.Instantiate(prefab);
            // The prefab uses RuntimeOnly listeners; enable them on this test
            // instance so EditMode exercises the same callbacks as Play Mode.
            var slider = _instance.GetComponentInChildren<Slider>();
            Assert.That(slider.onValueChanged.GetPersistentEventCount(), Is.GreaterThan(0));
            for (var i = 0; i < slider.onValueChanged.GetPersistentEventCount(); i++)
                slider.onValueChanged.SetPersistentListenerState(i, UnityEventCallState.EditorAndRuntime);
            return _instance.GetComponent<T>();
        }
    }
}
