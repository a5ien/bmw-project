# Installation checklist and troubleshooting

[Start here](../README.md) · [Vehicle and donor](retrofit.md) · [Observation template](../observations/TEMPLATE.md)

Updated December 20, 2026. Checked items are owner-confirmed milestones or observed local checks. All unchecked items are **pending verification**. Mark an item complete only with an observation or a dated owner update. Keep identifying evidence private.

## Completed preparation

- [x] Purchased and received the used donor. Confirmed US label, HW 3.2 and date code 28/16.
- [x] Identified the original screen catalog number and reviewed APIX options.
- [x] Purchased the converter cable. ENET and Wi-Fi cables are on hand.
- [x] Contacted Up North Coding and Armen Hovh. Received Armen's $85 quote and private software references.
- [x] Confirmed the upstream association of 007_051_002 with Y24073J. The donor's installed version remains unknown.
- [x] Located all five [archives and extracted folders](software-dependencies.md#archive-inventory), including the 18-03 fallback. Verified the Lite archive checksum against the recorded metadata.
- [x] Confirmed E-Sys 24.04.00 is installed and two F020 projects are listed. Built [EVO Backup](../EvoReview/Backup/README.md) and ran its offline tests.

## Before committing to the session

- [ ] Obtain written [service scope](used-evo-service-research.md#request-a-written-scope), including handling before first boot, authorized assignment, recovery, FSC authenticity, CarPlay, North American navigation and support.
- [ ] Confirm the battery chemistry and an adequate [regulated programming supply](retrofit.md#vehicle-programming-power). The GB40 and current bench supply are unsuitable substitutes.
- [ ] Verify converter delivery, connectors and output. Check the Wi-Fi lead and obtain an antenna if the antenna element is missing.
- [ ] Prepare the isolated Windows machine, verify ENET communication, AC power and sufficient free space. Obtain only agreed dependencies, then [verify and scan them](software-dependencies.md#session-safeguards).
- [ ] While ID4 is installed, save original FA with build date, actual SVT, head-unit coding, software levels, feature status and diagnostic baseline. Record existing faults, GPS, service history, time sync, ATM and ConnectedDrive behavior.
- [ ] Photograph the display label and connector privately. Confirm the wiring and measure the [factory display supply](display.md#verify-power-before-changing-the-working-id4-system) before removal. Verify the intended supply path independently.
- [ ] Agree on the recovery plan and schedule the supervised session. Keep the working ID4, cabling and private backups available. Do not perform a casual donor test boot.

## At identification and programming

- [ ] Identify the unmodified donor on a supported bench or during the agreed session. Record verified RAM if available, installed firmware and integration level, active versus historical faults, current FSC states, identity comparison and display configuration. Keep unknowns explicit.
- [ ] Decide whether to retain the build or select [Y or a supported fallback](firmware-compatibility.md). Agree on the exact target and recovery method before changes. Leave the display disconnected if the supply path is unresolved.
- [ ] Confirm stable power, network and supervision before starting. Maintain the connection and power during programming. Follow the specialist's recovery plan for interruption or failure.
- [ ] Confirm authorized assignment, protection status, expected FSCs and relevant coding. Obtain before/after records and private backups. A matching VIN alone is insufficient.
- [ ] Confirm completion with the specialist. Revoke temporary access and remove unneeded remote software once the session safely ends.

## Acceptance before custom apps

- [ ] Check display start-up, brightness and video stability across repeated starts. Test the original controller, touchpad, shortcut keys and steering wheel controls.
- [ ] Test native North American navigation and actual GPS position independently from phone maps. Verify ATM, ConnectedDrive, service history and automatic time synchronization.
- [ ] Test native wireless Apple CarPlay, fullscreen presentation, call audio and reconnection after sleep.
- [ ] Compare Harman Kardon channels, radio, Bluetooth, microphone, USB, voice control and any previously active satellite service with baseline.
- [ ] Check HUD, instrument cluster integration, camera views, parking sensors, sounds and overlays.
- [ ] Repeat after a cold start and an overnight sleep/wake. Recheck current B7F87A, feature status, GPS, clock and blank-screen behavior. Obtain the final diagnostic report and compare new faults with baseline.
- [ ] Once stable, review [iDriveDeck compatibility](apps.md), document a rollback path and validate the first S55 gauge independently.

## Troubleshooting

**Unverified hypothesis** applies to each possible cause below. No failures have been observed on this donor in the M4. During an active programming operation maintain power and follow the agreed recovery procedure.

| Symptom | First distinction | Evidence to preserve |
| --- | --- | --- |
| Blank screen | Is the HU still present in the actual SVT? An absent HU warrants power and communication diagnosis before display changes. | Fault report, head-unit visibility and timing of failure |
| HU reachable, no image | Verify safe supply, cable, CID profile and exact build. Compare cold start with wake-up. | [Display evidence](display.md), duration, backlight and signal message |
| B7F87A or disabled features | Distinguish active protection from a stored historical event. Ask for authorized recovery and per-feature status. | Current fault state, status after wake and [service scope](used-evo-service-research.md) |
| Navigation loads indefinitely or loses position | Separate navigation entitlement, region, map data and GPS reception from ATM. | Native map loading, location, clock and telematics status |
| CarPlay unavailable or split screen | Separate entitlement, WLAN/antenna, phone pairing and fullscreen support. Identify which interface is active. | [CarPlay checks](firmware-compatibility.md#four-carplay-checks) |
| Clipped or empty app menus | Compare OEM video with app rendering before changing firmware. | Both framework hashes, layout, app release and reproducibility |
