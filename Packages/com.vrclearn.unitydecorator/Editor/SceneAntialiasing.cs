// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace VRCLearn.UnityDecorator.Editor
{
    [FilePath("UserSettings/UnityDecorator/UnityDecorator.Settings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class UnityDecoratorSettings : ScriptableSingleton<UnityDecoratorSettings>
    {
        [SerializeField] private bool sceneMsaa;

        [System.NonSerialized] private bool persisted;

        private void OnEnable()
        {
            persisted = sceneMsaa;
            Undo.undoRedoPerformed += RefreshAfterUndo;
        }

        private void OnDisable() => Undo.undoRedoPerformed -= RefreshAfterUndo;

        private void RefreshAfterUndo()
        {
            if (sceneMsaa != persisted) Persist();
        }

        internal void RestoreDefaults() => SetMsaa(false, "Restore Default Settings");

        internal bool SceneMsaa
        {
            get => sceneMsaa;
            set => SetMsaa(value, "Scene View MSAA");
        }

        private void SetMsaa(bool value, string label)
        {
            if (sceneMsaa == value) return;
            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(this, SettingsLocalization.Text(label));
            sceneMsaa = value;
            Persist();
        }

        private void Persist()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
            Save(true);
            persisted = sceneMsaa;
            SceneAntialiasing.Refresh();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }
    }

    [InitializeOnLoad]
    internal static class SceneAntialiasing
    {
        private sealed class Target
        {
            internal RenderTexture texture;
            internal int requested;
            internal int applied;
        }

        private static readonly Dictionary<SceneView, Target> Views = new Dictionary<SceneView, Target>();
        private static readonly List<SceneView> Closed = new List<SceneView>();
        private static bool queued;

        internal static bool Supported => !GraphicsSettings.currentRenderPipeline;
        internal static int Samples => QualitySettings.antiAliasing > 1 ? QualitySettings.antiAliasing : 4;
        internal static bool Enabled
        {
            get => UnityDecoratorSettings.instance.SceneMsaa;
            set => UnityDecoratorSettings.instance.SceneMsaa = value;
        }

        static SceneAntialiasing()
        {
            SceneView.duringSceneGui += Observe;
            AssemblyReloadEvents.beforeAssemblyReload += Restore;
            EditorApplication.quitting += Restore;
        }

        internal static void Refresh()
        {
            if (!Enabled || !Supported) Restore();
            SceneView.RepaintAll();
        }

        // The camera has its target bound only during Scene GUI. Recreate it between frames.
        private static void Observe(SceneView view)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (!Supported || !Enabled)
            {
                if (Views.Count != 0) QueueUpdate();
                return;
            }

            var camera = view.camera;
            var texture = camera ? camera.targetTexture : null;
            if (!texture) return;
            if (!Views.TryGetValue(view, out var target) || target.texture != texture)
            {
                Views[view] = new Target { texture = texture };
                QueueUpdate();
            }
            else if (target.requested != Samples || (target.applied > 1 && texture.antiAliasing != target.applied))
                QueueUpdate();
        }

        private static void QueueUpdate()
        {
            if (queued) return;
            queued = true;
            EditorApplication.update += Apply;
        }

        private static void Apply()
        {
            EditorApplication.update -= Apply;
            queued = false;
            if (!Supported || !Enabled)
            {
                Restore();
                return;
            }

            foreach (var pair in Views)
            {
                var view = pair.Key;
                var target = pair.Value;
                var texture = target.texture;
                if (!view || !texture)
                {
                    Closed.Add(view);
                    continue;
                }

                // Leave MSAA already supplied by another editor tool alone.
                if (texture.antiAliasing != target.applied && texture.antiAliasing > 1)
                {
                    target.applied = 0;
                    target.requested = Samples;
                    continue;
                }
                var descriptor = texture.descriptor;
                target.requested = descriptor.msaaSamples = Samples;
                int count = Mathf.Max(1, SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor));
                if (texture.antiAliasing == count) continue;
                if (ChangeSamples(texture, count)) target.applied = count;
                view.Repaint();
            }
            foreach (var view in Closed) Views.Remove(view);
            Closed.Clear();
        }

        private static bool ChangeSamples(RenderTexture texture, int samples)
        {
            texture.Release();
            texture.antiAliasing = samples;
            if (texture.Create()) return true;
            texture.antiAliasing = 1;
            texture.Create();
            return false;
        }

        private static void Restore()
        {
            EditorApplication.update -= Apply;
            queued = false;
            foreach (var target in Views.Values)
            {
                if (target.texture && target.applied > 1 && target.texture.antiAliasing == target.applied)
                    ChangeSamples(target.texture, 1);
            }
            Views.Clear();
        }
    }
}
