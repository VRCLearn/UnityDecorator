using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.UnityDecorator.Tests
{
    // Copy into Assets/Editor of a disposable project and invoke PackageSmoke.Run.
    public static class PackageSmoke
    {
        public static void Run()
        {
            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var fetch = typeof(SettingsService).GetMethod("FetchSettingsProviders", flags, null,
                new[] { typeof(SettingsScope) }, null);
            if (fetch == null) throw new MissingMethodException("Cannot enumerate Unity settings providers.");
            var pages = (SettingsProvider[])fetch.Invoke(null, new object[] { SettingsScope.User });
            var root = pages.Single(p => p.settingsPath == "UnityDecorator");
            if (pages.Any(p => p.settingsPath == "UnityDecorator/UnityDecorator"))
                throw new InvalidOperationException("Duplicate series settings page.");
            var menu = Type.GetType("VRCLearn.UnityDecorator.Editor.UnityDecoratorPreferences, VRCLearn.UnityDecorator.Editor", true);
            if (menu.GetMethod("RestoreDefaults", flags) == null)
                throw new InvalidOperationException("Missing UnityDecorator reset command.");
            var msaa = menu.Assembly.GetType("VRCLearn.UnityDecorator.Editor.SceneAntialiasing", true);
            var enabled = msaa.GetProperty("Enabled", flags);
            var language = menu.Assembly.GetType("VRCLearn.UnityDecorator.Editor.SettingsLocalization", true)
                .GetProperty("Language", flags);
            var before = language.GetValue(null);
            int samples = QualitySettings.antiAliasing;
            bool original = (bool)enabled.GetValue(null);
            try
            {
                enabled.SetValue(null, !original);
                if ((bool)enabled.GetValue(null) == original || QualitySettings.antiAliasing != samples ||
                    !Equals(before, language.GetValue(null)))
                    throw new InvalidOperationException("Scene View toggle changed unrelated settings.");

                Undo.PerformUndo();
                if ((bool)enabled.GetValue(null) != original)
                    throw new InvalidOperationException("MSAA toggle did not undo.");
                Undo.PerformRedo();
                if ((bool)enabled.GetValue(null) == original)
                    throw new InvalidOperationException("MSAA toggle did not redo.");
                enabled.SetValue(null, true);
                const string file = "UserSettings/UnityDecorator/UnityDecorator.Settings.asset";
                string custom = File.ReadAllText(file);
                var settings = menu.Assembly.GetType("VRCLearn.UnityDecorator.Editor.UnityDecoratorSettings", true);
                var instance = settings.GetProperty("instance", flags | BindingFlags.FlattenHierarchy).GetValue(null);
                settings.GetMethod("RestoreDefaults", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(instance, null);
                if ((bool)enabled.GetValue(null) || QualitySettings.antiAliasing != samples ||
                    !Equals(before, language.GetValue(null)))
                    throw new InvalidOperationException("UnityDecorator reset must only turn off Scene View MSAA.");
                string reset = File.ReadAllText(file);
                Undo.PerformUndo();
                if (!(bool)enabled.GetValue(null) || File.ReadAllText(file) != custom)
                    throw new InvalidOperationException("Undo did not restore the MSAA preference.");
                Undo.PerformRedo();
                if ((bool)enabled.GetValue(null) || File.ReadAllText(file) != reset || QualitySettings.antiAliasing != samples ||
                    !Equals(before, language.GetValue(null)))
                    throw new InvalidOperationException("Redo must only reset the MSAA preference.");
            }
            finally
            {
                enabled.SetValue(null, original);
            }
            var home = Type.GetType("VRCLearn.UnityDecorator.Editor.UnityDecoratorHome, VRCLearn.UnityDecorator.Editor", true);
            if (root.GetType() != home)
                throw new InvalidOperationException("The installed suite must own the shared preferences page.");
            var guid = (string)home.GetField("MarkGuid", flags).GetRawConstantValue();
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid)) == null)
                throw new InvalidOperationException("Missing series logo.");
            Debug.Log("UnityDecorator settings and logo verified.");
        }
    }
}
