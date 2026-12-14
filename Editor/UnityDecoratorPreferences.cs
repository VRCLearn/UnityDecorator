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
            using (new EditorGUILayout.VerticalScope(EditorStyles.inspectorFullWidthMargins))
            {
                Rect title = EditorGUILayout.GetControlRect(false, 42);
                EditorGUI.DrawRect(new Rect(title.x, title.y + 12, 4, 18), Color.gray);
                title.xMin += 11;
                GUI.Label(title, "UnityDecorator Utilities", new GUIStyle(EditorStyles.boldLabel)
                {
                    fontSize = 15,
                    alignment = TextAnchor.MiddleLeft
                });
                EditorGUILayout.HelpBox(SettingsLocalization.Text("This version contains no additional utility commands."), MessageType.Info);
                GUILayout.Space(6);
                if (GUILayout.Button(SettingsLocalization.Text("UnityDecorator Home"), EditorStyles.miniButton))
                {
                    SettingsService.OpenUserPreferences("UnityDecorator");
                    GUIUtility.ExitGUI();
                }
            }
        }
    }
}
