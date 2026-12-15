# UnityDecorator

UnityDecorator 0.1.0 is an editor-only bundle for Unity 2022.3 or newer. It provides the shared settings page and adds no separate editor tools.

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

Use **Add package from disk** for each tool you want and select its `package.json`. Adding UnityDecorator alone installs only the shared settings page. Unity Package Manager does not resolve VPM dependencies.

## Preferences

Open **Tools → UnityDecorator → Settings** or select **UnityDecorator** in Preferences. Use **Language** to change the language across the series. **Restore Default Settings** is disabled until this package has preferences of its own. It does not reset shared language or other packages.

## License

Choose [MIT or Apache-2.0](LICENSE.md). The [series logo](Documentation~/UnityDecorator.svg) is included as an SVG source file.
