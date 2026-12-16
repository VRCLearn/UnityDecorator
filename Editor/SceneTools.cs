// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using static VRCLearn.UnityDecorator.Editor.SettingsLocalization;

namespace VRCLearn.UnityDecorator.Editor
{
    [Overlay(typeof(SceneView), "VRCLearn.UnityDecorator.Scene", "UnityDecorator", true,
        defaultDockZone = DockZone.TopToolbar, defaultLayout = Layout.HorizontalToolbar)]
    internal sealed class SceneTools : ToolbarOverlay
    {
        public SceneTools() : base(SceneMsaaToggle.Id) { }
    }

    [EditorToolbarElement(Id, typeof(SceneView))]
    internal sealed class SceneMsaaToggle : ToolbarToggle
    {
        internal const string Id = "VRCLearn.UnityDecorator.SceneMSAA";
        private int samples;
        private string caption;

        public SceneMsaaToggle()
        {
            text = "MSAA";
            style.fontSize = 10;
            style.unityFontStyleAndWeight = FontStyle.Bold;
            this.RegisterValueChangedCallback(evt => SceneAntialiasing.Enabled = evt.newValue);
            Sync();
            schedule.Execute(Sync).Every(250);
        }

        private void Sync()
        {
            bool supported = SceneAntialiasing.Supported;
            if (enabledSelf != supported) SetEnabled(supported);
            if (value != SceneAntialiasing.Enabled) SetValueWithoutNotify(SceneAntialiasing.Enabled);
            var label = Text(supported ? "Scene View MSAA" : "Requires the Built-in Render Pipeline");
            if (caption == label && samples == SceneAntialiasing.Samples) return;
            caption = label;
            samples = SceneAntialiasing.Samples;
            tooltip = "UnityDecorator · " + (supported ? $"{label} ({samples}×)" : label);
        }
    }
}
