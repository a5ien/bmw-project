# 2016 BMW M4 F82 · NBT EVO retrofit

**December 20, 2026 · Donor received, installation pending.** The US Harman `65126841693` is HW 3.2, dated `28/16`. It has never been connected to this M4. The converter is purchased and the ENET and Wi-Fi cables are on hand. Armen Hovh's **US$85 quote is pending**. No confirmed payment, remote session or firmware flash.

Start with the [project handoff and software roadmap](PROJECT_STATE.md). E-Sys is installed and EVO Backup has passed offline tests. The first vehicle read is pending.

The goal is native BMW ID6, wireless fullscreen Apple CarPlay and North American navigation while retaining the controller, HUD, audio, cameras, parking functions and ATM/GPS. The preference is a 4 GB donor for future [iDriveDeck](https://github.com/inotbarnacle/iDriveDeck) dashboards, custom apps and possible HUD integration. Actual donor RAM, interface, installed firmware and authorizations remain unverified. Flashing the original ID4 or adding an MMI box is outside the preferred plan.

## Next three steps

1. Confirm [what the $85 covers](docs/used-evo-service-research.md#request-a-written-scope), including authorized vehicle assignment, navigation, CarPlay, recovery and first connection.
2. Preserve the original ID4 configuration and verify the [display supply](docs/display.md) and [programming power](docs/retrofit.md#vehicle-programming-power). Keep the donor out of the car for casual testing.
3. Obtain a pre-change donor report on a suitable bench or during the agreed service. Choose the firmware and display path using those findings. Track the work in the [installation checklist](docs/installation-checklist.md).

## Project map

| Page | Use it for |
| --- | --- |
| [EVO Backup for Windows](EvoReview/Backup/README.md) | Save a private pre-swap FA, SVT and coding snapshot using installed E-Sys. Offline tests passed. First vehicle read pending. |
| [F82 research index](docs/f82-resources.md) | F-series tools, NBT EVO apps, S55 logs, hardware references and compatibility limits |
| [Car, hardware and plan](docs/retrofit.md) | Physical label, parts on hand, bench alternative, battery and power |
| [Display compatibility](docs/display.md) | APIX1 vs APIX2, measured versus reported voltage, converter and replacement screens |
| [Firmware compatibility](docs/firmware-compatibility.md) | Y vs 18-03, fallback criteria and CarPlay requirements |
| [Specialists, VIN and FSCs](docs/used-evo-service-research.md) | Quotes, service questions, BMW bulletins, authorization and earlier offers |
| [Software dependencies](docs/software-dependencies.md) | Archive metadata, laptop preparation and supervised remote access |
| [Research findings](docs/research-findings.md) | Installer examples, community outcomes and limits |
| [Installation and troubleshooting](docs/installation-checklist.md) | Completed work, remaining checks, sleep/wake tests and fault isolation |
| [iDriveDeck and emulator](docs/apps.md) | Framework compatibility, QEMU inputs and S55 gauge validation |
| [EVO Review](EvoReview/README.md) | Offline Windows report reader with a synthetic preview |

## Decision log

| Date | Decision and evidence |
| --- | --- |
| Dec 14–15, 2026 | Retain original ID4 for rollback. BMW's [swap warning](docs/used-evo-service-research.md#vehicle-identity-and-feature-authorization) makes a casual donor boot risky. Separate vehicle identity, protection, feature authorization and display coding. |
| Dec 16, 2026 | Owner's label recheck supersedes the earlier week 38 estimate. HW 3.2 and week 28 are confirmed. The reported donor car and RAM remain open. |
| Dec 16, 2026 | Try to retain the factory screen subject to power and video checks. Buying a converter does not establish that it is necessary. OEM APIX2 is the preferred display fallback. |
| Dec 16, 2026 | Evaluate the installed build first. Y is the installer's preference, 18-03 a possible fallback. N18032I remains an app reference. No mandatory build or safe downgrade has been established. |
| Dec 20, 2026 | Use the installed E-Sys read commands for a private coding baseline. Independently check coverage on the original ID4 before relying on the first snapshot. |

## Evidence and handoff

| Label | Meaning |
| --- | --- |
| Confirmed by physical inspection | Owner observed the equipment or read its label. |
| Confirmed by manufacturer documentation | The cited manufacturer documents the stated scope. Check model and date. |
| Confirmed by upstream project documentation | Project documentation or source records a specific capability or test. |
| Reported by installer | Service estimate or claim awaiting verification on this M4. |
| Community-reported | Owner or forum account from another installation. |
| Unverified hypothesis | An inference requiring a test or independent evidence. |
| Pending verification | A measurement, decision, delivery or result still needed. |

For a new session, read this page and the checklist, then review dated [observations](observations/TEMPLATE.md). Add one sanitized observation per test. Distinguish factory ID4, donor, emulator and external reports. Record date, evidence label, actual build, observed result and next check. Update the checklist and decision log when evidence changes.

## Working together

Branch from the latest merged `main` and open a pull request for review. A typical observation follows this workflow.

```sh
git switch main
git pull --ff-only
git switch -c research/factory-display
# Copy observations/TEMPLATE.md to observations/factory-display.md and fill it in.
git add observations/factory-display.md
git diff --cached
git commit -m "Record factory display configuration"
git push -u origin research/factory-display
```

Keep original reports, photos, VINs, serials, account details, activation material, FA/SVT/NCD backups, proprietary firmware, binaries, conversations and private links outside Git. Use an access-controlled local `private/` directory. Stage files by name and inspect the entire staged diff. Ignore rules cannot detect secrets embedded in a Markdown file.
