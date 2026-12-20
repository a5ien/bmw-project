# F82 M4 project handoff

**December 20, 2026 · Pre-installation.** The original NBT EVO ID4 remains the baseline. The used donor is in hand. No live vehicle backup, donor boot in the M4, programming session or completed activation has been reported.

The goal is native ID6 with wireless fullscreen Apple CarPlay and North American navigation. Keep the original controller, HUD, Harman Kardon audio, cameras, parking sensors and ATM/GPS working. Validate the retrofit before adding custom gauges.

## What is ready

| Item | Evidence and remaining checks |
| --- | --- |
| [Factory car](docs/retrofit.md) | Owner reports a US 2016 F82 M4 with S55, ATM and OABR. Original firmware was recorded as `NBTevo_E15501A`. Confirm the build and estimated 2 GB memory separately. |
| [Donor](docs/retrofit.md#inventory) | Label confirms US Harman `65126841693`, HW 3.2 and week 28 of 2016. F80 origin, 4 GB, ID6, installed build and authorization status still require evidence. Keep the original unit. |
| [Display and cables](docs/display.md) | The factory 8.8-inch non-touch 1280 × 480 panel is identified as `65509387453`, APIX1. The converter was purchased. ENET and the Wi-Fi antenna lead are on hand. Confirm the actual panel label, supply path, converter output and wireless operation. |
| [Laptop](docs/software-dependencies.md) | E-Sys 24.04.00 is installed. The two local F020 projects are visible. Five archives and five populated extraction folders are present. Lite's checksum matches the recorded metadata. Software provenance and live communication remain unverified. |
| [EVO Backup](EvoReview/Backup/README.md) | Built and tested offline with synthetic data. The firmware package's sample FA and SVT are examples only. The first real backup still needs independent verification. |
| [Specialist](docs/used-evo-service-research.md) | The owner intends to use Armen's remote service. The US$85 quote is pending. Payment, precise scope, recovery support and appointment remain unconfirmed. |

## Next three steps

1. **Agree on the first connection.** Confirm VIN assignment, component protection, authorized feature status, North American maps, native wireless CarPlay, fullscreen operation and recovery costs in writing. Verify the installed battery chemistry and suitable regulated programming power. The rolling charger's model and suitability remain unknown.
2. **Capture the original car.** With ID4 still installed, save and review the FA, SVT and NCDs privately. Record the original build date, integration levels, faults, feature status and working equipment separately. Confirm the display label and electrical requirements before removing the original installation.
3. **Identify the donor with the specialist.** Obtain its current build and diagnostic status before deciding on firmware. Avoid a trial boot in the M4. The installer reports that programming can proceed with the display disconnected. Leave it disconnected if the supply path remains uncertain. Follow the [installation and acceptance checks](docs/installation-checklist.md).

## Open decisions

- **CarPlay.** Ask for native BMW Apple CarPlay activation and separate fullscreen configuration. Check the [four CarPlay requirements](docs/firmware-compatibility.md#four-carplay-checks). The presence of Feature Installer alone establishes neither entitlement nor the specialist's method.
- **Firmware.** Evaluate the installed build first. Y is the installer's preference. An 18-03 build is a possible fallback if support and recovery are confirmed. Verify exact versions against the [compatibility notes](docs/firmware-compatibility.md). A firmware archive on the laptop cannot identify the donor's installed software.
- **Screen.** Electrical compatibility and video stability require independent checks. A compatible OEM 8.8-inch APIX2 panel remains the preferred fallback.

## Software roadmap

| Milestone | Completion criteria |
| --- | --- |
| 1. Backup | Offline tests passed. Review a real original-ID4 inventory against E-Sys, check HU_NBT2 coverage and independently verify the saved files. The backup contains coding data and inventory only. |
| 2. Compare | Compare original and post-service snapshots offline. Show added or missing modules, software versions and coding differences. Flag incompatible coding schemas and incomplete reads. |
| 3. Diagnostics | Import private before/after reports. Separate pre-existing faults from new ones and produce a redacted summary. |
| 4. Telemetry | Replay S55 CSV logs offline at 1280 × 480. Confirm units and missing channels, especially coolant and oil temperatures, against the original log. |
| 5. iDrive | After acceptance, match [iDriveDeck](docs/apps.md) and gauge app profiles to the verified head unit. Check display fit, sleep/wake, controller behavior and coexistence with HUD navigation. |

Use the [research index](docs/f82-resources.md) for source links and compatibility limits. Record each result in a sanitized [observation](observations/TEMPLATE.md), then update this page and the checklist. Keep identifiers, exports, photos, credentials, conversations, installers, proprietary software and authorization material outside Git.
