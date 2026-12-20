# F82 M4 research index

Reviewed December 19, 2026 for a US 2016 F82 with S55, factory EVO ID4, 8.8-inch 1280 × 480 APIX1 display, HUD, Harman Kardon, cameras and ATM. The received US HW 3.2 donor is part `65126841693`. Its installed firmware, RAM, display stability and authorizations are still open questions. See the [hardware record](retrofit.md) and [display notes](display.md).

**How to read this index** — BMW links give manufacturer guidance within the listed model, date and option limits. Project and product pages describe what their authors claim. Issues and forums are owner reports. The suggested uses are engineering judgments. No third-party project below was installed or run against the car in this review.

## Start here

1. **Before the swap**, run [EVO Backup](../EvoReview/Backup/README.md) with the original head unit still installed. Review the returned inventory, particularly `HU_NBT2`, and ask for the original integration levels and fault report as separate records.
2. **For a first coding tool**, start with the [sample SVT](https://raw.githubusercontent.com/LeonB1ham/svt-psdzdata-export/main/demo/sample-svt.xml) and [OpenCAFDMap](https://github.com/shamair28/OpenCAFDMap). Use fake data to develop a before/after viewer. Keep the car's real exports private.
3. **For a first S55 dashboard**, test playback of a local CSV with [obd-dashboard](https://github.com/sebasblanco/obd-dashboard). Check units and signal availability before tackling native iDrive rendering.
4. **After the retrofit is stable**, compare the donor's exact software against [iDriveDeck's profiles](https://github.com/inotbarnacle/iDriveDeck/blob/main/source/docs/COMPATIBILITY.md) and [Gauge App](https://github.com/MGD4096/Gauge-App-for-NBTEvo-and-EntryNav2). Test every gauge independently.

## Rebuilding the useful part of E-Sys MAX

[E-Sys MAX's feature list](https://esysmax.com/features) describes a grouped export of coding data plus additional diagnostic records. [Its version table](https://esysmax.com/e-sys-versions) lists E-Sys 24.04 as expected to work but untested. A coding export alone cannot recreate ECU firmware, replace entitlements or guarantee recovery.

| Capability | This project's scope |
| --- | --- |
| FA, SVT and NCD | Implemented with the installed E-Sys batch interface. File coverage checked, live car pending. |
| Run history | Separate folder per attempt, summary and SHA-256 manifest. An incomplete read stays visibly incomplete. |
| Compare two runs | Proposed next step. Match ECU diagnostic address and base variant first. Compare CAFD, BTLD and SWFL IDs and versions separately. Only compare NCD bytes as the same schema when the CAFD version matches. |
| FP, integration levels, faults, FSC inventory | Outside this version. Retain legitimate reports separately. An FSC status list cannot grant a feature. |
| Restore and programming | Outside this version. Reinstalling the original head unit cannot undo coding changes elsewhere in the vehicle. |

For this laptop, E-Sys 24.04.00 lists two projects starting with `F020_26_03_550` and `F020_26_07_530`. [BMW's integration table](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=8) places F82 under F020. [OpenCAFDMap's chassis lookup](https://github.com/shamair28/OpenCAFDMap) separately uses F030 to group coding definitions for the F82. Keep F020 as the E-Sys connection family. A project name does not identify the installed head-unit firmware.

### Coding, file formats and diagnostics

| Resource | Practical fit and limits |
| --- | --- |
| [OpenCAFDMap / OpenLauncher](https://github.com/shamair28/OpenCAFDMap) | Closest project for readable FDL labels, NCD comparison and capturing FA/SVT copies when E-Sys reads them. The README cites tests on 25.10 and 3.35.3. Check 24.04 separately. Treat inferred labels marked with a question mark as uncertain. |
| [SVT → PSdZData Export](https://github.com/LeonB1ham/svt-psdzdata-export) | Windows tool with synthetic demo data and current/target comparison. Matching local files to XML cannot retrieve missing firmware from Lite. Keep exact versions distinct from suggested alternatives. |
| [Sample inventory XML](https://raw.githubusercontent.com/LeonB1ham/svt-psdzdata-export/main/demo/sample-svt.xml) | Contains HKFM2 and SRR examples. A useful negative test for this app because it lacks an EVO head unit. Never use a sample as a vehicle order or programming target. |
| [packetpilot/bmw-f](https://github.com/packetpilot/bmw-f) | Older F-chassis coding notes and cheat sheets. Use for historical parameter names and module vocabulary. Check the actual CAFD before trusting any value. |
| [Dauxdu/bmw-coding](https://github.com/Dauxdu/bmw-coding) · [E-Sys notes](https://github.com/Dauxdu/bmw-coding/blob/main/e-sys/README.md) | F/G ENET workflow reference. Check screenshots and naming against the installed version's local manual. |
| [BMW OEM Tools Documentation](https://github.com/bmcodex/bmw-oem-tools-documentation) · [awesome-bmw-coding](https://github.com/byakku/awesome-bmw-coding) | Community indexes for tool roles and additional leads. Follow original authors for licensing and version support. |
| [EdiabasLib](https://github.com/uholeschak/ediabaslib) · [Deep OBD manual](https://github.com/uholeschak/ediabaslib/blob/master/docs/Deep_OBD_for_BMW_and_VAG.md) | .NET diagnostic library and Android front end. Relevant for understanding diagnostic jobs and gauge layouts. Separate BMW data dependencies apply. |
| [Klartext](https://github.com/HadiCherkaoui/klartext) | Rust F-series ENET diagnostics. Its decoding path expects local licensed ISTA data. Interesting for fault descriptions and live values. No F82 validation here. |
| [Diagwire](https://github.com/derekmwright/diagwire) | Rust diagnostics with separate transport and data layers. Useful architecture study. Keep vehicle actions under human control and separate from offline report analysis. |
| [BimmerCode F32/F82](https://bimmercode.app/vehicles/f32/) · [manual](https://bimmercode.app/manual/) | Per-module feature reference. Read the vendor's modified-head-unit restrictions before using it on a retrofitted EVO. Preserve the original E-Sys baseline independently. |

**Reuse terms** — OpenCAFDMap distinguishes code from its various definition sources. EdiabasLib lists GPL-3.0, Klartext lists AGPL-3.0 and Diagwire lists Apache-2.0/MIT. Check each repository's current license and individual data files before incorporating material. The local backup utility has no dependency on these projects.

## NBT EVO apps, display and HUD

An ID4 menu alone cannot distinguish original NBT from EVO ID4. Confirm the hardware family, exact build, display path and app release independently. The donor's production week cannot establish the installed software.

| Resource | Why it matters here |
| --- | --- |
| [iDriveDeck](https://github.com/inotbarnacle/iDriveDeck) · [compatibility matrix](https://github.com/inotbarnacle/iDriveDeck/blob/main/source/docs/COMPATIBILITY.md) | Primary dashboard project. N18032I is a reference build. [N18092I evidence](https://github.com/inotbarnacle/iDriveDeck/issues/31) covers an earlier package on a different car. See the [project notes](apps.md) for specific profiles. |
| [F82 S55 issue 117](https://github.com/inotbarnacle/iDriveDeck/issues/117) | Closest car-specific evidence. A 2018 F82 owner reports four apps on K17052I at 1280 × 480 and a missing coolant value. Cross-check oil and coolant independently against a known diagnostic source. |
| Y24073J reports [56](https://github.com/inotbarnacle/iDriveDeck/issues/56), [77](https://github.com/inotbarnacle/iDriveDeck/issues/77) and [105](https://github.com/inotbarnacle/iDriveDeck/issues/105) | Check clipping, empty menus and freezes separately. The clipping report concerns 1440 × 540. Repeat checks on the M4's 1280 × 480 display, including after sleep. |
| [MGD4096 Gauge App](https://github.com/MGD4096/Gauge-App-for-NBTEvo-and-EntryNav2) | Particularly relevant second dashboard. The project lists **both N18092I and Y24073J**, plus V20153I. Its stated profiles give a reason to investigate either firmware branch. S55 accuracy remains unverified. |
| [Sport HUD](https://github.com/ronpyvn/nbtevo-hud-sport) | The author tested an F30 fitted with an F80 M3 6WA cluster, factory HUD and N18092I. The implementation can hide the navigation panel. Preserve factory HUD routing and warning visibility as acceptance criteria. No direct F82 result here. |
| [CarPlay Advanced](https://github.com/st1ng/nbtevo-carplay-advanced) · [1803 issue](https://github.com/st1ng/nbtevo-carplay-advanced/issues/1) | Research lead for controller, touchpad, cluster and HUD integration. A build-specific user report cannot establish compatibility with this CID. Check native CarPlay entitlement separately. |
| [Wired CarPlay for EVO](https://github.com/bw0711/nbt-evo-wired-carplay) | USB-oriented design using the existing receiver. Secondary research for connection behavior. The target here remains native wireless CarPlay. |
| [NBTFoundry Manager](https://github.com/NBTFoundry/manager) · [tom-pryor/nbtapps](https://github.com/tom-pryor/nbtapps) | Two distribution ideas, an in-car app manager and an Android companion. Review app provenance, update handling and removal before considering either. |
| [FreZZZeR ID6 apps](https://github.com/FreZZZeR/nbtevo-id6-apps) · [nbtevo-diag](https://github.com/FreZZZeR/nbtevo-diag) | Host-side gauge work and diagnostics oriented toward an F30/N57. Useful for layout and abnormal-value handling. Diesel-specific signals need separate S55 evidence. |
| [Bimmulator](https://github.com/agent00jackson/bimmulator) · [IDEmu](https://github.com/herrbimmer/IDEmu) | Emulator leads for offline menus. Bimmulator documents Linux/WSL2 builds and a verified Apple silicon host. IDEmu targets macOS with noncommercial terms. Neither can certify APIX voltage, vehicle networking or real HUD behavior. Use only authorized inputs. |

### Avoid common hardware mix-ups

- [Max Screen NBT](https://github.com/kdrcoding/max-screen-nbt) describes different functions for original NBT and later EVO. Its original NBT CarPlay offering does not establish support for the factory EVO ID4. [nbt-aacp](https://github.com/valinet/nbt-aacp) and [myNBT-iD4-Apps](https://github.com/Kammelleon/myNBT-iD4-Apps) also target classic NBT.
- [iDrive Touch ESP32-S3](https://github.com/llilakoblock/bmw-idrive-touch-esp32-s3) targets a G-series ZBE4 controller and Android. [Mini F cluster SimHub](https://github.com/FinnAppel/bmw-mini-f-cluster-simhub) marks BMW F-series support untested. Both are bench project references.
- [BimmerCode's F82 page](https://bimmercode.app/vehicles/f32/) lists fullscreen coding for X and Y with CarPlay already available. That restriction applies to this BimmerCode feature. Check antenna, entitlement, wireless pairing, fullscreen layout and app rendering independently.

## S55 telemetry and log files

| Resource | Useful first experiment |
| --- | --- |
| [Boostline](https://github.com/clucraft/Boostline) | Strongest Windows lead for the current hardware. Its README specifically lists the S55 F82, ENET, a Windows build and CSV playback including MHD and bootmod3 logs. Start with an offline log. Treat calculated performance values as estimates. |
| [BimmerLink](https://bimmerlink.app/) | Vendor lists sensor logging to CSV. Confirm the adapter and exported sensor list for the car. Keep logs private because they can describe a drive. |
| [obd-dashboard](https://github.com/sebasblanco/obd-dashboard) | Viewer for BimmerLink long and wide exports plus bootmod3. Compare the same section of a log with raw CSV values. Confirm delimiter, units and time axis. |
| [MHD S55 Monitor](https://mhdtuning.com/products/s55-monitor-license) | Paid monitoring option listing the F82. Check required hardware and licenses before buying. There is no need to choose an engine tune to design an offline viewer. |
| [UltraLog](https://github.com/ClassicMiniDIY/UltraLog) | Cross-platform viewer. Useful references for graph layouts, calculated channels and comparing runs. Check the specific CSV importer before relying on it. |
| [CSV Log Viewer](https://github.com/johnsontuning/CSV_Log_Viewer_Public_Releases) | Windows comparison and overlay ideas. This repository distributes releases. Native S55 log compatibility and reusable source are unconfirmed. |

**First dashboard test** — Choose a parked, previously recorded session with time, RPM, coolant and oil temperature. Keep missing channels blank. Verify Celsius versus Fahrenheit, preserve the original timestamps and mark gaps. Compare a few samples with the source log. Then check whether values and labels fit a 1280 × 480 mock-up. This separates signal problems from native menu and screen problems.

## Factory documents, parts and field reports

| Source | Application to this car |
| --- | --- |
| [BMW USA manuals](https://www.bmwusa.com/owners-manuals.html) · [BMW technical information](https://bmwtechinfo.bmwgroup.com/) | Owner controls and authorized repair information. Use the actual production month and options for wiring and connector details. Enter vehicle information only in a trusted private session. |
| [BMW M4 technical data](https://www.press.bmwgroup.com/usa/article/attachment/T0160684EN_US/391903#page=1) | US launch-year F82 specifications, including engine designation. Confirm 2016 equipment separately. |
| [BMW SI B65 13 16](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) | F82 covered. A donor test swap can trigger B7F87A and cancel enable codes. Keep the donor out of a baseline read. |
| [BMW SIB 65 13 12](https://static.nhtsa.gov/odi/tsbs/2022/MC-10214990-9999.pdf) · [SI B65 11 17](https://static.nhtsa.gov/odi/tsbs/2018/MC-10143565-9999.pdf) | Identify HU-H2 and distinguish map-update or navigation startup problems from location, antenna and authorization faults. Check bulletin conditions before applying any diagnosis. |
| [BMW SIB 65 14 19](https://static.nhtsa.gov/odi/tsbs/2019/MC-10166390-9999.pdf) | Useful exclusion. The programming-abort bulletin lists F82 but specifies vehicles produced November 2018 through May 2019. This 2016 car falls outside that window. |
| [BMW programming guidance, page 5](https://bmwtechinfo.bmwgroup.com/tisUI/assets/site_information.pdf#page=5) · [F82 lithium starter battery, page 14](https://static.nhtsa.gov/odi/tsbs/2015/MC-10152296-9999.pdf#page=14) | Verify the installed battery chemistry and suitable regulated support before a programming session. Charger suitability remains open. |
| [US F82 RealOEM catalog](https://www.realoem.com/bmw/enUS/partgrp?id=3R93-USA-04-2016-F82-BMW-M4) | April 2016 example. Select the actual production month before checking group 65 display, head unit, trim and harness parts. |
| [F8x head unit and screen DIY](https://f80.bimmerpost.com/forums/showthread/1666411/diy-swapping-in-new-head-unit-touch-screen) · [ID4 to ID6 discussion](https://f80.bimmerpost.com/forums/showthread/1606599/what-do-i-need-to-upgrade-id4-gt-id6) · [another swap](https://f80.bimmerpost.com/forums/showthread/2080649/upgrading-nbt-to-nbt-evo) | Community photos and examples of changed screens, controllers and donor configurations. Record which cars began with EVO before comparing harness requirements. |
| [F8x 10.25-inch adaptation](https://f80.bimmerpost.com/forums/showthread/2090329/g3x-f90-10-25-display-retrofit-in-f8x-with-new-bimmertech-adapter-my-experience) | Optional packaging and trim reference if retaining the original screen fails. An OEM 8.8-inch APIX2 panel is still the preferred fallback. |
| [German display table](https://www.f30-forum.de/forum/thread/14153-f36-upgrade-von-6-5-auf-8-8-bj-2014/) · [9387453 bench observation](https://f30.bimmerpost.com/forums/showthread/1213730/guide-to-upgrade-6-5-screen-to-8-8-screen-hu-entrynav/page/31?p=27154717) | The table suggests 12 V. A different owner reported a backlight and no-signal message around 8–8.3 V. Neither establishes the rated range. See the [display verification plan](display.md) before connecting the donor. |

**Document retrieval note** — Three indexed BMW PDF links redirected to missing pages during this review. Search [BMW technical information](https://bmwtechinfo.bmwgroup.com/) for training manuals **ST1402 F80/F82 Complete Vehicle**, **ST1404 S55 Engine** and the **B65 09 16 head-unit overview**. Availability may depend on access. The public NHTSA bulletins above are separate references.

## What to preserve privately

Keep the untouched baseline, post-service snapshot in a separate location, original and final integration levels, HU software identifiers, fault reports and acceptance results. For each app test record build, app revision, display resolution, sleep/wake behavior, controller response, HUD and navigation coexistence, and gauge validity. Publish only sanitized findings using the [observation template](../observations/TEMPLATE.md).
