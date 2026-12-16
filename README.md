# UnityDecorator

UnityDecorator 0.1.0 is an editor-only bundle for Unity 2022.3 or newer. It provides the shared settings page and Scene View anti-aliasing.

## Install with VPM

Once published, add the UnityDecorator repository to VCC or ALCOMD3 using `https://vrclearn.github.io/UnityDecorator/index.json`. VPM installs the four tools and VRCIcons as direct dependencies of **UnityDecorator**. Each tool also declares VRCIcons directly, so installing any one tool through VPM includes the icon pack.

| Package | Minimum version |
| --- | --- |
| AnimationDecorator | 1.0.0 |
| HierarchyDecorator | 2.0.0 |
| InspectorDecorator | 1.0.0 |
| ProjectDecorator | 1.0.0 |
| VRCIcons | 1.0.0 |

You can also install individual tools from the same repository. Each works independently of UnityDecorator.

## Install locally with Unity Package Manager

Use **Add package from disk** for each tool you want and select its `package.json`. Adding UnityDecorator alone installs the shared settings page and Scene View MSAA. Unity Package Manager does not resolve VPM dependencies.

## Preferences

Open **Tools → UnityDecorator → Settings** or select **UnityDecorator** in Preferences. Use **Language** to change the language across the series. **Restore Defaults** in the page header or **Tools → UnityDecorator → Restore Default Settings** turns off Scene View MSAA and leaves the shared language and all four tools unchanged.

## Scene View anti-aliasing

Toggle **Scene View MSAA** below **Language** on the UnityDecorator preferences page or click **MSAA** on the Scene view overlay. If the overlay is hidden, enable UnityDecorator in the Scene view Overlays menu.

The switch is off by default and shared across Scene views. The Built-in Render Pipeline uses the project MSAA sample count, requesting 4× when project MSAA is off. Actual samples depend on device support. Project quality settings, Game view and scene assets are unchanged. Use only one Scene view MSAA tool at a time.

The preference is stored in `UserSettings/UnityDecorator/UnityDecorator.Settings.asset`.

## License

Choose [MIT or Apache-2.0](LICENSE.md). The [series logo](Documentation~/UnityDecorator.svg) is included as an SVG source file.
