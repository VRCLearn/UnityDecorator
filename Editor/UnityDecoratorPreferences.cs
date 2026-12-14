// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;

namespace VRCLearn.UnityDecorator.Editor
{
    internal static class UnityDecoratorPreferences
    {
        private const string Path = "UnityDecorator/Utilities";

        [MenuItem("Tools/UnityDecorator/Utilities/Settings", false, 90)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        private static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            keywords = new[] { "UnityDecorator", "Utilities" },
            guiHandler = _ => Draw()
        };

        private static void Draw()
        {
            UnityDecoratorHome.PackageHeader("UnityDecorator Utilities", Color.gray, null, "https://github.com/VRCLearn");
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(10);
                GUILayout.Label(SettingsLocalization.Text("This version contains no additional utility commands."), EditorStyles.wordWrappedMiniLabel);
                GUILayout.Space(10);
            }
            GUILayout.Space(6);
            if (GUI.Button(UnityDecoratorHome.Row(21), SettingsLocalization.Text("UnityDecorator Home"), EditorStyles.miniButton))
            {
                SettingsService.OpenUserPreferences("UnityDecorator");
                GUIUtility.ExitGUI();
            }
        }
    }
}
