# DDBIM Custom Properties for Tekla Structures

Open-source plugin that adds **30 custom report properties** (`CUSTOM.DD_*`) to Tekla Structures model objects, plus a small WinForms picker UI for browsing them against the current selection.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
![Version](https://img.shields.io/badge/version-3.0.0-blue)
![Tekla Structures](https://img.shields.io/badge/Tekla%20Structures-2016%20%E2%80%93%202099-orange)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)

---

## Overview

The plugin ships as a Tekla Structures Extension Package (`.tsep`). Once installed, every property listed below becomes available everywhere Tekla reads custom report properties:

- report templates,
- drawing templates and marks,
- Organizer categories and filters,
- IFC property exports,
- model checking / model browser.

The properties were originally written to fix or work around real-world gaps in the built-in Tekla data — for example, plugin-generated connection names that the Organizer ignores, the wrong net weight Tekla returns for hot-rolled profiles, missing connection codes in IFC, and bolt-mark formatting on shop drawings.

A diagnostic property `CUSTOM.DDBIM_CUSTOM_PROPERTIES_ARE_INSTALLED` always returns `1`, so report templates can confirm the extension is present on the current installation.

## Custom Property Catalog

All names below are used verbatim in templates as `CUSTOM.<NAME>` (e.g. `CUSTOM.DD_NAME`). The **Type** column lists the meaningful return type — every property also implements the other two `ICustomPropertyPlugin` getters with neutral fallback values.

### Naming & Identification

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_NAME` | string | Replacement for the built-in `NAME` that also returns names of plugin-generated connections, which the Tekla Organizer otherwise misses. Useful for object filtering. |
| `CUSTOM.DD_NAME_PLUS_PROFILE` | string | Part name combined with the part profile. Created for IFC export. |
| `CUSTOM.DD_NUMBER_WITHOUT_DASH` | string | `PART_POS` / `ASSEMBLY_POS` with separator characters stripped (e.g. `ks-101 → ks101`). Created for clean DWG/PDF file names. |
| `CUSTOM.DD_AZT_NUMBER` | string | Builds a numeric identifier by mapping the leading letter of the assembly prefix to a digit (`A→1`, `B→2`, …, `I→9`) and appending the serial number. Created for a project that required digit-only file names. |

### Connections

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_CONNECTION_CODE` | string | If the part is part of a connection (or detail), returns the connection code. Created for IFC export. |
| `CUSTOM.DD_CONNECTION_CODE_SHORT_1` | string | Same as above, shortened by splitting at the first `-`. |
| `CUSTOM.DD_CONNECTION_CODE_SHORT_2` | string | Same as above, shortened by splitting at the last `-`. |
| `CUSTOM.DD_CONNECTED_PART_WEIGHT` | double | Bolt property — minimum part weight among the connected parts. Created for IFC export and model checking. |

### Structural Classification

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_IS_COLUMN` | int | `1` if the part is a column (vertical beam), otherwise `0`. |
| `CUSTOM.DD_IS_PLATE_STIFFENER` | int | `1` if the plate is a stiffener (welded to a beam web, between flanges), otherwise `0`. |
| `CUSTOM.DD_IS_PARALLEL_TO_XY` | int | `1` if the beam is parallel to the XY plane (15° tolerance), otherwise `0`. |

### Plate Bolt Geometry

All plate-bolt properties only return meaningful values when applied to plates.

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_PLATE_BOLT_DIAMETER` | double | Diameter of bolts connected to the plate. |
| `CUSTOM.DD_PLATE_BOLT_HOLE` | double | Plate hole size. |
| `CUSTOM.DD_PLATE_BOLT_TOLERANCE` | double | Plate bolt tolerance. |
| `CUSTOM.DD_PLATE_BOLT_DIST_X` | double | Bolt-group spacing parameter in plate-local X. |
| `CUSTOM.DD_PLATE_BOLT_DIST_Y` | double | Bolt-group spacing parameter in plate-local Y. |
| `CUSTOM.DD_PLATE_BOLT_DIST_EDGE_1_X` | double | Minimum bolt distance in plate-local X — for simple plates this is the edge distance. |
| `CUSTOM.DD_PLATE_BOLT_DIST_EDGE_1_Y` | double | Minimum bolt distance in plate-local Y — for simple plates this is the edge distance. |
| `CUSTOM.DD_PLATE_BOLT_DIST_EDGE_2_X` | double | Maximum bolt distance in plate-local X — for simple plates this is the edge distance on the opposite side. |
| `CUSTOM.DD_PLATE_BOLT_DIST_EDGE_2_Y` | double | Maximum bolt distance in plate-local Y — for simple plates this is the edge distance on the opposite side. |

### Bolts & Holes

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_BOLT_NAME` | string | Bolt name with the `BOLT` / `ŚRUBA` prefix removed and `--` reduced to `-`. Empty for `ZINC-HOLES` standard bolts and for holes. Created for cleaner bolt marks on drawings. |
| `CUSTOM.DD_BOLT_NAME_INTELIGENT` | string | `Bolt count + bolt name + bolt grade`, with the same prefix cleanup as `DD_BOLT_NAME`. Created for cleaner bolt marks on drawings. |
| `CUSTOM.DD_TYPE1` | string | `BOLT_TYPE1` cleaned of `DUMMY` text and the `BOLT_TYPE1` prefix; only nut and washer types remain. Empty for `ZINC-HOLES` and holes. |
| `CUSTOM.DD_TYPE4` | string | Same cleanup applied to `BOLT_TYPE4`. |
| `CUSTOM.DD_HOLE_COUNTERSUNK_NAME` | string | Hole name with a `\/ D{diameter} x 90°` postfix appended for countersunk holes. Created for hole marks on single-part drawings. |

### Plates

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_PLATE_CHAMFERS` | string | Plate chamfers as text. Created for model checking. |
| `CUSTOM.DD_PLATE_CHAMFERS_SIZE` | string | Plate chamfer sizes as text. Created for model checking. |

### Weight & Welds

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DD_WEIGHT_NET` | double | Less-wrong net weight than Tekla's built-in `WEIGHT_NET` for steel profiles (still imperfect). Created for Bills of Materials. |
| `CUSTOM.DD_WELDS_COUNT` | int | Number of welds connected to the part. Created for model checking. |

### Diagnostics

| Property | Type | Description |
| --- | --- | --- |
| `CUSTOM.DDBIM_CUSTOM_PROPERTIES_ARE_INSTALLED` | int | Always returns `1` when the extension is loaded — use it in templates to verify a successful installation. |

## Tekla Compatibility

Two TSEP variants are produced from a single source tree:

| Tekla Structures version | TSEP variant | Source definition |
| --- | --- | --- |
| 2016.0 – 2024.0 | Legacy | [`TsepDefinition.xml`](src/DDBIMTeklaCustomProperties/_Assets/TsepDefinition.xml) |
| 2025.0 – 2099.1 | 2025+ | [`TsepDefinition_2025plus.xml`](src/DDBIMTeklaCustomProperties/_Assets/TsepDefinition_2025plus.xml) |

The shipped plugin DLLs are compiled against the **Tekla Open API 2016.1** (forward-compatible with the entire 2016 – 2026 range). The `TestConsoleApp` in this repo is a developer harness only and references **Tekla 2026.0**; it is not part of the distributed `.tsep`.

Both projects target **.NET Framework 4.8**.

## Installation (End User)

1. Close ALL opened Tekla Structures programs. Its important to close ALL Tekla Structures programs to avoid problems.
2. Download the `.tsep` matching your Tekla version from Tekla Warehouse. 
3. Click twice on tsep file. TSEP will be opened using default TSEP installer. 
4. If step 3 does not work then.... Drop the file into `<TeklaStructuresEnvDir>\Extensions\To be installed\`.
5. Start Tekla — the package is detected and installed automatically.
6. Verify by searching in component catalog 'DDBIM Custom Propterties'.

The package deploys the property DLL to `%commonEnvFolder%\extensions\custom\properties\` and the picker plugin to `%commonEnvFolder%\extensions\DDBIMCustomProperties\`. Because the upgrade code is shared between versions, reinstalling cleanly upgrades a previous installation.

## Usage

- Use the `CUSTOM.DD_*` names directly in any Tekla report template, drawing template, drawing mark, Organizer category/filter, or IFC property export — no extra configuration required.
- The picker UI ("DDBIM Custom Properties") opens a WinForms list of every property name and the live value for the currently selected Tekla object. The list refreshes automatically on Tekla selection change, which is the fastest way to discover and copy property names while authoring templates.

## Developer Guide

### Solution Layout

```
src\
├── DDBIM-TS-Custom-Properties-Solution.sln
├── DDBIMTeklaCustomProperties\         # Class library — one .cs per property
│   ├── _Assets\                        # TSEP definitions, icon, catalog XML, license
│   └── _Build\                         # PowerShell build & install scripts
├── DDBIMTeklaCustomPropertiesPlugin\   # Tekla PluginBase host + WinForms picker
└── TestConsoleApp\                     # Tekla 2026 manual test harness
```

- **`DDBIMTeklaCustomProperties`** — every property is a class implementing `ICustomPropertyPlugin`, exported via MEF (`[Export]` + `[ExportMetadata]`). Tekla discovers them by scanning the DLL inside `<env>\extensions\custom\properties\`.
- **`DDBIMTeklaCustomPropertiesPlugin`** — `CPPlugin.cs` is the Tekla `PluginBase` entry point; `MainForm.cs` is the WinForms picker; `CustomPropertiesFinder.cs` reflects the property DLL at runtime to populate the list.
- **`TestConsoleApp`** — manual test harness that calls each property against parts selected in a running Tekla 2026 model.

### Build Prerequisites

- Visual Studio 2022 with the .NET Framework 4.8 targeting pack
- A Tekla install matching the target TSEP variant (Tekla 2023 and/or Tekla 2026 binaries are needed for `TeklaExtensionPackage.BatchBuilder`)
- Environment variables consumed by the build scripts:
  - `MSBUILD_EXE_LOCATION`
  - `TEKLA_2023_BINDIR`
  - `TEKLA_2023_ENVDIR`
  - `TEKLA_2026_BINDIR`
  - `TEKLA_2026_ENVDIR`
- A helper script at [`src/DDBIMTeklaCustomProperties/_Build/99_Setup_Environment_Variables.ps1`](src/DDBIMTeklaCustomProperties/_Build/99_Setup_Environment_Variables.ps1) seeds these.

### Build & Package

PowerShell scripts in [`src/DDBIMTeklaCustomProperties/_Build/`](src/DDBIMTeklaCustomProperties/_Build/):

| Script | Purpose |
| --- | --- |
| `1_Build.ps1` | Cleans `bin\Debug` and rebuilds both projects with MSBuild. |
| `2_SignOutput.ps1` | Code-signs the build output. |
| `3_CreateTsep.ps1` | Produces both `.tsep` variants via `TeklaExtensionPackage.BatchBuilder`. |
| `3_CreateTsep_Signed.ps1` | Same as above, signed. |
| `4_Reinstall_TSEP_2026.ps1` / `4_Reinstall_TSEP_2023.ps1` | Uninstalls the previous package and reinstalls the freshly-built `.tsep` against a local Tekla. |
| `97_Uninstall_TSEP_From_All.ps1` | Removes the package from every detected Tekla version. |
| `98_Trigger_TSEP_Installers.ps1` | Triggers Tekla's auto-installer pickup. |

A typical local dev cycle is `1_Build.ps1` → `3_CreateTsep.ps1` → `4_Reinstall_TSEP_<version>.ps1`.

### Adding a New Custom Property

Drop a new `.cs` file into `src\DDBIMTeklaCustomProperties\` following this pattern (any existing file is a working template):

```csharp
[Export(typeof(ICustomPropertyPlugin))]
[ExportMetadata("CustomProperty", "CUSTOM.DD_MY_NEW_PROP")]
[ExportMetadata("Description", @"
What it does.

Originally created for ...
")]
public class MyNewProp : ICustomPropertyPlugin
{
    public string GetStringProperty(int objectId)  
    { 
        //TODO implement text
        return "";
    }

    public int GetIntegerProperty(int objectId)
    {
        //TODO implement int
        return 1;
    }

    public double GetDoubleProperty(int objectId)
    {
        //TODO implement double
        return 1.0;
    }
}
```

No registration plumbing is required — both Tekla and the picker UI discover the property via MEF reflection over the rebuilt DLL.

## Project Structure

```
DDBIM-TS-Custom-Properties-Plugin\
├── src\                                # See "Solution Layout" above
├── LICENSE                             # MIT
└── README.md
```

## License

MIT — see [`LICENSE`](LICENSE). © 2019 Dawid Dyrcz, DDBIM.

## Other plugins

Maybe you will like my other plugins like:

Alternative for [Tekla raling s77](https://ddbim.com/industrial-handrail-plugin/) - create complex ralings for industrial steel structures. 

[Tekla grating](https://ddbim.com/advanced-platform-grating-plugin/) plugin - create platform gratings and stairs with 3 clicks. 