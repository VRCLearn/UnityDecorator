using System;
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
            if ((bool)menu.GetMethod("CanRestoreDefaults", flags).Invoke(null, null))
                throw new InvalidOperationException("Shared language must be excluded from package reset.");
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
