# Donor integration

## What we have

| Item | Evidence and confidence |
| --- | --- |
| Original car | 2016 US F82 M4. Project notes record NBT EVO ID4, `NBTevo_E15501A`, 8.8-inch non-touch CID and the large iDrive Touch controller. Preserve Harman Kardon, cameras, HUD, USB, GPS and ATM/OABR connectivity. |
| Donor label | Harman NBT EVO HU, `6512 CI684169301`, catalog number `65126841693`, index 01. Label reads 12 V / 12 A. Rear WLAN socket visible. |
| Donor history | Reported 2018 F80 M3 takeoff. Notes say week 38/2016, HW 3.2 and 4 GB. Confirm the hardware revision and installed software directly. An [F80 listing](https://specializedgerman.com/bmw-parts-stk-bmwparts-454) corroborates the part number only. |
| Equipment | ENET cable and adjustable 0–30 V / 0–10 A bench supply on hand. Verify WLAN antenna availability and laptop coding software. No confirmed bench harness or replacement screen yet. |

## First three steps

1. **Read the stock car while ID4 is installed.** Preserve the original vehicle order (FA, including build date), ECU inventory (SVT), head-unit coding and fault report privately. Copy only the five display values into a [new observation](../observations/TEMPLATE.md). The planned E-Sys chassis target is F020. Verify against the actual car.
2. **Choose the donor's first power-up environment.** Obtain written confirmation of supported adaptation and power requirements for in-car work, or use a standalone bench for identification. Keep the original unit available for rollback.
3. **Record the donor before changes.** Capture its software identifiers, exact `NBTevo_…` string if available, display settings, fault status and FSC results. Compare VINs locally. Record unknowns explicitly. Decide on any firmware or display change only after these reads.

## Why first boot matters

[BMW SI B65 13 16, June 2018, pp. 1–2](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) includes the F82. A used EVO recognizing a different VIN can set `B7F87A` and cancel feature codes. Disconnecting the screen still leaves the vehicle network connected. The bulletin documents recovery after a swap, with different procedures for FEM and BDC vehicles. Eligibility for permanent adaptation of this particular used unit is unresolved.

When navigation works, the [version page](https://incartec.blob.core.windows.net/media/BMW%20Idrive%20Systems.pdf#page=4) is normally under Navigation → Options → Settings → Position and version → Version information. Access after protection activates is unverified.

### Remote ENET option

Ask the provider before installing the donor:

> Can you authorize a used Harman 65126841693 for a 2016 F82 with factory EVO ID4 over ENET, including recovery if B7F87A appears? Can you read the firmware with the display disconnected? Please specify any prep before first power-up, vehicle power support, required hardware, whether a bench visit is needed, and separate costs for pairing, navigation and CarPlay.

The [1AA/170 listing](https://bmw-power.com.ua/en/remove-component-protection.html) leaves the donor-specific workflow open. Confirm eligibility, the required VIN and the deliverable before ordering. [BMW's service platform](https://bmwtechinfo.bmwgroup.com/tisUI/assets/site_information.pdf) describes ISTA access. VIN equality, display coding and feature authorization are separate checks.

### Bench option

Budget for a fused EVO Quadlock breakout, CAN wake-up/keep-awake source and compatible diagnostic Ethernet path. Confirm whether the chosen loom needs an external central gateway (ZGW) and whether it presents an OBD socket for the existing ENET cable or direct Ethernet. A [full kit](https://www.bimmer8.com/products/bmw-test-platform?lang=en) includes a gateway, wake-up box and cables. A [DIY bench report](https://cartechnology.co.uk/showthread.php?tid=43512) used different hardware and encountered sleep cycling.

The supply's 10 A ceiling is below the donor's 12 A label rating. Actual startup draw is unknown. Verify voltage, polarity and fused wiring before power-up. Stop if current limiting causes voltage sag. Treat programming power and whole-vehicle battery support as separate requirements.

## Acceptance checks

Record the donor build, verify authorized pairing and feature status, then check stable display across cold starts and sleep/wake, controller, audio, cameras, HUD, GPS, USB and wireless CarPlay. Test [native apps](apps.md) after the factory functions are stable.
