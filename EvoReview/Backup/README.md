# EVO Backup for Windows

This companion to [EVO Review](../README.md) captures a private baseline before removing the original ID4 head unit from the F82. It runs three read commands through the installed E-Sys. Opening the window and verifying an existing folder are offline operations.

**Status on December 19, 2026** — Built locally. Synthetic reads, failure handling, file counts, integrity checks and window rendering tested. The parser also accepted a packaged FA and an IST SVT example. Neither example describes this M4. Live ENET reads, E-Sys batch startup and the first real outputs remain unverified.

## Use on this laptop

1. Open `EvoReview\Backup\bin\EvoBackup.exe`. The app lists the installed F020 projects, newest name first. This order describes the installed data. It cannot determine the car's integration level or confirm compatibility. The F82 belongs to [BMW's F020 group](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=8).
2. Keep the original ID4 installed. Park the car, ensure stable vehicle and laptop power and keep the vehicle awake. Close E-Sys, ISTA, remote diagnostic sessions and other vehicle tools. Only the intended car should be reachable over ENET. Use the same connection throughout. If uncertain about the project or supply, wait for the specialist.
3. Select the agreed F020 project. Click **Start backup** and review the confirmation. **No** is the default. Each stage starts a separate E-Sys process with single-vehicle VIN autodetection. Leave the app open until it finishes. An existing E-Sys process can block the read. If it stalls, check local E-Sys logs before retrying and confirm the old process ended.
4. Select **Open folder** and review `Summary.txt`. Check that the inventory includes the expected modules, especially `HU_NBT2`. Resolve omissions with a second independent read in E-Sys before relying on the snapshot. **Verify saved files** compares a selected run with its original manifest offline. An unchanged partial read remains partial.
5. Keep a second private copy of the entire run. Files and logs can contain VINs, including in FWL filenames. Anyone with access to the output folder may see them. No upload, encryption, restore, coding, clearing faults, flashing, activation or donor initialization is provided.

## What is captured

Each run gets a fresh timestamped directory under `C:\BMW\Backups\Original_ID4\`. Failed runs retain evidence for review. A failed write or interruption can leave an incomplete directory without a summary or manifest.

| Command or check | Files and limits |
| --- | --- |
| `-readfa` | `FA.xml` contains the current vehicle order. The app expects one standard FA with a type key and time criterion. Previous changes to the stored order can appear here. |
| `-readsvt` | `SVT.xml` contains the returned module and software inventory. An ECU absent from that inventory can escape the coverage check. |
| `-readNcd` | Requests the coding data associated with the returned SVT. E-Sys writes NCD and potentially FWL files under `NCD\`. Modules without a CAFD have no expected NCD. |
| Coverage | Checks CAFD identifiers and versions against nonempty top-level filenames. Flags ambiguous shared IDs, duplicates, unknown or extra files, missing HU and single-version inventories. Compares recognizable VIN suffixes across headers and FWL names when available. Missing identifiers or a matching suffix leave identity unproven. |
| Integrity | `SHA256.txt` records local hashes for the other files, including `Summary.txt` and `connection.properties`. This detects changes against a trusted manifest. It cannot establish origin, valid coding content, full vehicle coverage or restorability. |

Keep the original unit. There is no ECU firmware image, navigation map, FSC entitlement, user profile or guaranteed rollback in this snapshot. Never apply the old ID4 coding files wholesale to a different donor. [BMW's component protection bulletin](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) explains the risk of swapping units for testing.

## Build and verify offline

Run from the repository root on Windows with the 64-bit .NET Framework 4.x compiler.

```powershell
.\EvoReview\Backup\build.cmd test
```

This builds the app and a separate test runner in the ignored `bin\` directory. Omit `test` to build only the app. Tests use a synthetic command runner, isolated fake data and an invisible form. They never invoke E-Sys. No third-party packages are needed.

This first version targets `C:\EC-Apps\E-Sys\E-Sys.bat` and the local 24.04.00 settings layout. See the installed `doc\batch_instructions.html`, sections on reading NCD, FA, SVT and connection parameters. The app reads `Path.PsdzHome` from `config\Esys.properties` and lists directories under `psdzdata\mainseries\F020`. It uses `VEHICLEINFO=F020`, requests the vehicle parameters from VCM and excludes direct targets. Local project discovery alone cannot verify E-Sys and PSdZData compatibility. No E-Sys software, vehicle exports or licensed data are included here.
