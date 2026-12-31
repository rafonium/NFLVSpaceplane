<div align="center">

<h1>NFLV Spaceplane</h1>

<p>34-part 5 m and 7.5 m flat-bottom arch unmanned spaceplane fuselage family extending Near Future Launch Vehicles with dual-height Space Shuttle HRSI and RCC thermal protection tiles, rotary-hinged cargo bays, and door-interlocked SystemHeat radiators for Kerbal Space Program 1.12.5.</p>

<p>
  <img src="https://img.shields.io/badge/KSP-1.12.5-0f172a?style=flat-square" alt="KSP 1.12.5">
  <img src="https://img.shields.io/badge/version-1.1.0-0284c7?style=flat-square" alt="Version 1.1.0">
  <img src="https://img.shields.io/badge/.NET-4.7.2-1e293b?style=flat-square" alt=".NET 4.7.2">
  <img src="https://img.shields.io/badge/B9PartSwitch-required-334155?style=flat-square" alt="B9PartSwitch required">
  <img src="https://img.shields.io/badge/34%20parts-5m%20%26%207.5m%20Arch-0284c7?style=flat-square" alt="34 parts 5m and 7.5m Arch">
  <img src="https://img.shields.io/badge/license-MIT-15803d?style=flat-square" alt="License MIT">
</p>

<p>
  <a href="#overview">Overview</a> |
  <a href="#complete-34-part-catalog">Part catalog</a> |
  <a href="#thermal-protection-and-liveries">TPS and liveries</a> |
  <a href="#doors-radiators-and-plugin-mechanics">Plugin mechanics</a> |
  <a href="#mod-integrations-and-patches">Integrations</a> |
  <a href="#installation">Installation</a> |
  <a href="#building-from-source">Build</a>
</p>

<img src="docs/renders/01-FleetLineup-Hero.png" alt="5 m and 7.5 m flat-bottom arch spaceplane fleet lineup" width="900">

</div>

## Overview

NFLV Spaceplane adds two flat-bottom arched spaceplane fuselage profiles, **5 m Arch** (`5.0 x 5.0 m`, `size4`) and **7.5 m Arch** (`7.5 x 7.5 m`, `size6`), engineered as unmanned and modular orbital spaceplane companions to **Near Future Launch Vehicles** and visually matched to **Mk3ShuttleTPS**.

All `34` `.mu` models total `325,688` triangles and `648` colliders across `13` shared DDS textures (`56.17 MB`), built to `0.000172 mm` maximum mating vertex error and `0.000238 mm` endpoint error for flush edge-to-edge seams. Structural hollow tubs use `0.30 m` walls on 5 m parts and `0.45 m` walls on 7.5 m parts, while clamshell doors, visors, and cargo ramps are `20%` thinner at `0.24 m` and `0.36 m` on electromechanical rotary clevis hinges with zero hydraulic jacks.

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/renders/02-5m-Spaceplane-Stack.png" alt="5 m Arch spaceplane stack" width="100%">
      <br><sub>5 m Arch orbital spaceplane stack</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/renders/03-75m-HeavyOrbiter-Stack.png" alt="7.5 m Arch heavy orbiter stack" width="100%">
      <br><sub>7.5 m Arch heavy orbiter stack</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/renders/04-Fuelled-Nose-Cones.png" alt="Sleek hypersonic fuelled nose cones with RCC tips" width="100%">
      <br><sub>9.0 m and 13.5 m solid fuelled tangent-ogive nose cones</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/renders/05-CargoBays-Ramps-Service.png" alt="Rotary-hinged cargo bays, visor ramps, and service bays" width="100%">
      <br><sub>Rotary-hinged cargo bays, visor ramps, and service bays</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/renders/06-Adapters-And-Mounts.png" alt="C1 adapters and plain dark-grey engine mounts" width="100%">
      <br><sub>C1 smoothstep adapters and plain dark-grey engine mounts</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/renders/07-TPS-Tiles-And-Liveries.png" alt="Dual-height HRSI and RCC heatshield tiles across five liveries" width="100%">
      <br><sub>Dual-height HRSI/RCC tiles across five hull liveries</sub>
    </td>
  </tr>
</table>

| Property | Value |
|---|---|
| Target game | Kerbal Space Program 1.12.5 on `.NET Framework 4.7.2` |
| Required dependencies | `ModuleManager` and `B9PartSwitch` |
| Automatic optional integrations | `CryoTanks`, `SystemHeat`, `CommunityCategoryKit`, `CommunityTechTree`, `VABOrganizer`, `FAR` / `FARRedux`, `zzz_Deferred` |
| Asset budget | `34` `.mu` models (`42.97 MB`, `325,688` triangles), `13` DDS textures (`56.17 MB`: ten `2048x2048`, two `1024x1024`, one `512x512` emissive) |
| Custom plugin | `NFLVSpaceplane.dll` with `ModuleNFLVSpaceplaneTPS` and `ModuleNFLVSpaceplaneDoors` |

## Complete 34-part catalog

All fuel fuselages carry `1.125x` circular NFLV volume and switch automatically to seven cryogenic propellant mixes plus boiloff when `CryoTanks` is installed. Base mass and cost values below reflect unshielded configurations before TPS tile mass is added.

| Category | 5 m Arch (`size4`) | 7.5 m Arch (`size6`) | Dimensions, mass, capacity, and specs |
|---|---|---|---|
| Unmanned Command (`2`) | `nflvsp-drone-core-5` | `nflvsp-drone-core-75` | `0.50 m` / `0.60 m` long, `1.05 t` / `1.85 t`, `8,400` / `15,200` funds, `240` / `480 EC`, `65` / `120 kN*m` RW, SAS lvl 3, KerbNet, `5k` internal antenna, science container. |
| Fuelled Nose Cones (`2`) | `nflvsp-nosecone-5` | `nflvsp-nosecone-75` | `9.0 m` / `13.5 m` long `1.8:1` tangent-ogive `HRSI_RCC` tanks, `13.5 t` / `40.5 t`, `21,600` / `64,800` volume. |
| Fuel Fuselages (`8`) | `nflvsp-fueltank-5-1..4` | `nflvsp-fueltank-75-1..4` | `15.0 m`, `7.5 m`, `3.75 m`, and `1.875 m` lengths. 5 m volumes `57,600` to `7,200` (`36.0 t` to `4.5 t`); 7.5 m volumes `129,600` to `16,200` (`81.0 t` to `10.125 t`). |
| Cargo Bays (`6`) | `nflvsp-cargo-5-1..3` | `nflvsp-cargo-75-1..3` | `15.0 m`, `7.5 m`, and `3.75 m` rotary clamshells opening `130 deg` in `4.5 s`. Integrated door-underside SystemHeat `400 K` radiators: `185 / 90 / 45 kW` on 5 m and `280 / 140 / 70 kW` on 7.5 m. |
| Cargo Ramps (`2`) | `nflvsp-cargo-ramp-5` | `nflvsp-cargo-ramp-75` | `7.5 m` / `10.5 m` long, `8.4 t` / `17.5 t`, articulated `-35 deg` aft ramp plus `+65 deg` upper visor opening in `5.0 s`. |
| Service Bays (`2`) | `nflvsp-service-bay-5` | `nflvsp-service-bay-75` | `1.875 m` long, `2.2 t` / `4.4 t`, `120 deg` clamshell in `3.0 s`, LED work lights, `Full`, `Partial`, and `None` deck switches. |
| C1 Adapters (`6`) | `adapter-5-round5`, `5-375`, `5-mk3` | `adapter-75-round75`, `75-5-slant`, `75-5-center` | Smoothstep zero-slope transitions from `3.75 m` to `7.5 m`, flush-belly `5-mk3` (`Z = +0.625 m`) and `75-5-slant` (`Z = +1.25 m`), switchable `Fuelled` (`13,200` to `43,200` vol) or thick-walled `Hollow`. |
| Engine Mounts (`2`) | `nflvsp-engine-mount-5` | `nflvsp-engine-mount-75` | `1.50 m` / `2.00 m` plain dark-grey thrust bulkheads (`3.10 t` / `6.80 t`). 5 m has `Quad`/`Cluster5`/`Tri`/`Dual`/`Single` plus 2 size-1 OMS nodes; 7.5 m has `Nine`/`Seven`/`Five`/`Tri` plus 2 size-2 OMS nodes. |
| Power and Coupling (`4`) | `battery-5`, `decoupler-5` | `battery-75`, `decoupler-75` | `36,000` / `81,000 EC` batteries (`1.80 t` / `4.05 t`) and `750` / `1,250` ejection-force hollow stack decouplers (`0.80 t` / `1.75 t`). |

<details>
<summary>Complete SystemHeat door-radiator ratings across all six cargo bays</summary>

| Part ID | Length | Dry mass | Stock radiator power | SystemHeat `400 K` flux | Convective area | Loop volume |
|---|---:|---:|---:|---:|---:|---:|
| `nflvsp-cargo-5-1` | `15.0 m` | `16.5 t` | `18,000` (`0.18 EC/s`) | `185 kW` | `82.0 m^2` | `0.18` |
| `nflvsp-cargo-5-2` | `7.5 m` | `8.5 t` | `10,000` (`0.10 EC/s`) | `90 kW` | `41.0 m^2` | `0.10` |
| `nflvsp-cargo-5-3` | `3.75 m` | `4.4 t` | `5,500` (`0.055 EC/s`) | `45 kW` | `20.5 m^2` | `0.05` |
| `nflvsp-cargo-75-1` | `15.0 m` | `37.0 t` | `32,000` (`0.32 EC/s`) | `280 kW` | `124.0 m^2` | `0.25` |
| `nflvsp-cargo-75-2` | `7.5 m` | `19.0 t` | `18,000` (`0.18 EC/s`) | `140 kW` | `62.0 m^2` | `0.15` |
| `nflvsp-cargo-75-3` | `3.75 m` | `9.8 t` | `9,500` (`0.095 EC/s`) | `70 kW` | `31.0 m^2` | `0.08` |

</details>

## Thermal protection and liveries

Every part carries two orthogonal `B9PartSwitch` switchers. `appearanceSwitch` provides five hull finishes `White` default with zero dark divider bands, `WhiteBanded`, `BlackAndWhite`, `Orange` SOFI foam, and `DarkGraphite`, while `thermalProtection` selects three thermal modes driven by `ModuleNFLVSpaceplaneTPS`:

| TPS mode | Coverage | HRSI fuselage int / skin max | `HRSI_RCC` nose int / skin max | Emissivity | Conduction | Skin thermal mass |
|---|---|---|---|---:|---:|---:|
| `ShuttleTPS_Low` (Default) | Flat belly and chine to `~14%` height | `2900 / 3300 K` | `3000 / 3500 K` | `0.92` / `0.94` | `0.20x` / `0.18x` | `1.50x` / `1.60x` |
| `ShuttleTPS_High` | Lower flanks wrapped to `y_mu = +0.20 R` | `2950 / 3400 K` | `3050 / 3550 K` | `0.93` / `0.95` | `0.19x` / `0.17x` | `1.60x` / `1.70x` |
| `Standard` | Smooth unshielded belly, `0` added mass/cost | `2000 / 2400 K` (`2200 / 2600 K` mounts) | `2000 / 2400 K` | `0.60` | `0.50x` | `1.00x` |

## Doors, radiators, and plugin mechanics

```mermaid
flowchart LR
    B9[B9PartSwitch thermalProtection] --> TPS[ModuleNFLVSpaceplaneTPS\nUpdates emissivity, conduction, and thermal mass]
    Door[ModuleNFLVSpaceplaneDoors\nIScalarModule smoothstep clamshell or ramp] --> Bay[Stock ModuleCargoBay\nShielding sync + 25% to 100% deploy limit]
    Door --> Interlock{Flight openFraction < 0.70?}
    Interlock -->|Yes| Off[Calls Shutdown on ModuleActiveRadiator\nand ModuleSystemHeatRadiator]
    Interlock -->|No| On[Door-underside radiators cleared for operation]
```

- **`ModuleNFLVSpaceplaneDoors`.** Implements `IScalarModule` with `Mathf.SmoothStep` motion, `Deploy Limit` from `25%` to `100%` in `5%` increments, `ModuleCargoBay` shielding synchronization, and `Toggle`, `Open`, and `Close` action groups. When `interlockRadiator = true` in Flight, closing doors below `70%` automatically shuts down `ModuleActiveRadiator` and `ModuleSystemHeatRadiator`.
- **`ModuleNFLVSpaceplaneTPS`.** Responds to `B9PartSwitch` `ModuleDataChanged` events to apply exact HRSI, `HRSI_RCC`, or `Standard` thermal constants and prints shielded tile area in the VAB part inspector.

## Mod integrations and patches

Five automatic ModuleManager patches in `GameData/NFLVSpaceplane/Patches/` activate via `:NEEDS`:
- `NFLVSpaceplane_CCK.cfg` registers an `NFLV Spaceplane` Community Category Kit tab with custom icons and adds `cck-nflv` tags.
- `NFLVSpaceplane_CTT.cfg` maps 7.5 m and specialized parts into Community Tech Tree nodes `mechatronics`, `specializedFuelStorage`, `aerospaceComposites`, `heavyAerodynamics`, `orbitalAssembly`, and `highTechElectricalSystems`.
- `NFLVSpaceplane_FuelTypes.cfg` defines `NFLVSP_LFO`, `NFLVSP_LF`, and `NFLVSP_OX` fallback tank types when `CryoTanks` is absent.
- `NFLVSpaceplane_SystemHeat.cfg` converts all six cargo-bay door radiators into `400 K` `ModuleSystemHeatRadiator` loops.
- `NFLVSpaceplane_VABOrganizer.cfg` sorts all `34` parts into `VABOrganizer` subcategories.

## Installation

1. Install `ModuleManager` and [B9PartSwitch](https://github.com/blowfishpro/B9PartSwitch).
2. Download the latest release archive from [GitHub Releases](https://github.com/rafonium/NFLVSpaceplane/releases).
3. Extract `NFLVSpaceplane` into `GameData/`.

```text
GameData/
└── NFLVSpaceplane/
    ├── Assets/          # 34 .mu models and 13 .dds textures
    ├── Icons/
    ├── Localization/
    ├── Parts/           # Adapters, Aero, Command, Coupling, Electrical, FuelTank, Payload, Structural
    ├── Patches/         # CCK, CTT, FuelTypes, SystemHeat, VABOrganizer
    ├── Plugins/
    │   └── NFLVSpaceplane.dll
    └── NFLVSpaceplane.version
```

## Building from source

Targets `.NET Framework 4.7.2` against KSP 1.12.5 core assemblies with zero third-party compile references.

From the `ksp-mod-dev` workspace root:

```powershell
.\ksp-dev.cmd build NFLVSpaceplane -Configuration Release
```

## License

Released under the [MIT License](LICENSE). Copyright 2026 rafonium.
