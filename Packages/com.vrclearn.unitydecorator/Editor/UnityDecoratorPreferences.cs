// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using static VRCLearn.UnityDecorator.Editor.SettingsLocalization;

namespace VRCLearn.UnityDecorator.Editor
{
    internal static class UnityDecoratorPreferences
    {
        private const string Root = "Tools/UnityDecorator/";
        // Keep the suite near the end of Tools even when installed alone.
        private const int Order = 100030;

        [MenuItem(Root + "Settings", false, Order)]
        private static void Open() => SettingsService.OpenUserPreferences("UnityDecorator");

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 1)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 1)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 1)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 1)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 1)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;

        [MenuItem(Locale + "Auto", true)]
        [MenuItem(Locale + "English", true)]
        [MenuItem(Locale + "日本語", true)]
        [MenuItem(Locale + "한국어", true)]
        [MenuItem(Locale + "繁體中文", true)]
        [MenuItem(Locale + "简体中文", true)]
        private static bool CheckLanguage()
        {
            for (int i = 0; i < LanguageNames.Length; ++i)
                Menu.SetChecked(Locale + LanguageNames[i], i == (int)Language);
            return true;
        }

        [MenuItem(Root + "Restore Default Settings…", false, Order + 2)]
        internal static void RestoreDefaults()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"),
                    string.Format(Text("Restore the default settings for {0}? Your data, language and other tools’ settings will be kept."), "UnityDecorator"),
                    Text("Restore"), Text("Cancel")))
                UnityDecoratorSettings.instance.RestoreDefaults();
        }
    }
}
