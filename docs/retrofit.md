# Vehicle, donor and integration plan

[Project status](../README.md) · [Installation checklist](installation-checklist.md) · [Service comparison](used-evo-service-research.md)

## Inventory

**Confirmed by physical inspection** in this project means the owner's inspection, including the December 16 label recheck. Vehicle equipment below is the owner's baseline. **Pending verification** covers anything needing a fresh read, measurement or test. Keep photographs and identifiers private.

| Item | Evidence | What is known |
| --- | --- | --- |
| Vehicle | Confirmed by physical inspection | 2016 US BMW M4 F82, left-hand drive, S55, rear-wheel drive. Factory NBT EVO ID4, 8.8-inch non-touch display and large iDrive Touch controller. Harman Kardon, head-up display (HUD), cameras and parking functions must be retained. |
| Original software | Pending verification | Original version recorded as `NBTevo_E15501A`. The estimated 2 GB RAM needs confirmation. See [BMW's head unit overview](https://bmwtechinfo.bmwgroup.com/sib_attachments/B65%2009%2016%20Head%20unit%20overview_2_2019.pdf) for generation context. |
| Display | Community-reported identification plus catalog match | [65509387453, APIX1, 1280 × 480](display.md). Confirm the label and electrical requirements before using either cable. |
| Telematics | Pending verification | Owner reports factory 4G ATM and OABR Ethernet. Verify the module inventory, original GPS path and donor integration. [An F83 discussion](https://f80.bimmerpost.com/forums/showthread/2028564/nbo-evo-id4-to-id6-retrofit-4g-gps-cable-question) suggests GPS via ATM even without a blue socket. |
| Donor received | Confirmed by physical inspection | Used Harman NBT EVO HU, BMW `65126841693`, label `CI684169301` (index 01), HW 3.2, US version, made in USA. Date code `28/16`, approximately July 2016. Input label 12 V / 12 A. |
| Rear panel | Confirmed by physical inspection | Main Quadlock, pink APIX display connection, USB and auxiliary connections, Bluetooth antenna and burgundy WLAN FAKRA. No obvious dedicated blue GPS FAKRA. |
| Donor history | Pending verification | Reported 2018 F80 M3 takeoff running ID6 with 4 GB. An [F80 listing](https://specializedgerman.com/bmw-parts-stk-bmwparts-454) corroborates the part number only. Production date cannot establish current software, donor car or memory. |
| Donor state | Pending verification | Owner reports no preparation or virginization and no connection to this M4. Installed build, prior vehicle identity, active protection, FSC/SWT codes and display settings are unknown. |
| Cables | Confirmed by physical inspection | ENET and Wi-Fi cables on hand. Confirm the Wi-Fi assembly includes a suitable antenna element, correct keying and a working connection. A WLAN socket or extension lead alone cannot provide an antenna. |
| Converter | Pending verification of delivery and fit | Owner confirmed [purchase](display.md) as a precaution. No output measurement, installation or test recorded. |
| Power | Confirmed by physical inspection | Adjustable 0–30 V / 0–10 A bench supply and NOCO Boost Plus GB40 available. Whole-vehicle programming supply still needed. |

## Plan before the first donor boot

1. **Confirm the service scope.** The [preferred quote](used-evo-service-research.md) is pending. Agree on handling this used unit, whether preparation must precede connection, power requirements, supported feature authorizations, display-disconnected diagnostics and recovery terms.
2. **Capture the stock car.** Preserve the original vehicle order (FA) including build date, actual ECU inventory (SVT), head-unit coding and fault report privately. F020 is the planned E-Sys target, subject to confirmation. Photograph the CID and verify its [supply and pinout](display.md). Retain the original head unit and cabling for rollback.
3. **Identify the donor before changes.** Arrange bench identification or an agreed service session. Record the software identifiers, integration level, exact `NBTevo_…` string if available, current faults, FSC results and display settings. Compare identities locally. Use these results to choose the [firmware and display plan](firmware-compatibility.md).

**Confirmed by manufacturer documentation.** [BMW SI B65 13 16](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) warns against swapping units for testing. Recognition of another VIN can trigger `B7F87A` and cancel enabling codes. Leaving the display unplugged still leaves the vehicle network connected. Avoid an in-car boot just to read the firmware. If navigation is working, the [version screen](https://incartec.blob.core.windows.net/media/BMW%20Idrive%20Systems.pdf#page=4) is generally under Navigation → Options → Settings → Position and version → Version information. Access during protection is unknown.

## Bench alternative

**Pending verification.** No complete bench harness is confirmed. A standalone arrangement needs a compatible fused Quadlock breakout, wake-up and keep-awake source for CAN and a diagnostic Ethernet path. Verify whether the loom uses a separate central gateway (ZGW), direct Ethernet or an OBD socket for ENET. A [commercial kit](https://www.bimmer8.com/products/bmw-test-platform?lang=en) includes a gateway and wake box. A [community test](https://cartechnology.co.uk/showthread.php?tid=43512) encountered sleep cycling on other hardware.

The supply's 10 A ceiling is below the 12 A input label rating. Actual startup draw is unknown. Verify supply capacity, polarity and fused wiring with the equipment documentation before powering up. Stop bench testing if current limiting causes voltage sag.

## Vehicle programming power

**Confirmed by manufacturer documentation.** [BMW F80/F82 technical training, pp. 93–94](https://bmwtechinfo.bmwgroup.com/tech_training_manual/ST1402%20F80-F82%20Complete%20Vehicle.pdf#page=93) describes the factory lithium-ion starter battery. Check the currently installed battery for a replacement or chemistry change. [NOCO's GB40 specifications](https://no.co/gb40/specs) describe a 1,000 A peak jump starter. It is unsuitable for continuous programming support.

**Reported by installer.** Armen requests at least 10 A charger output. **Pending verification.** Obtain a regulated programming supply compatible with the installed battery and rated for the continuous vehicle load. [BMW TIS, p. 5](https://bmwtechinfo.bmwgroup.com/tisUI/assets/site_information.pdf#page=5) requires stable external power and refers to [SI B04 23 10](https://bmwrepairguide.com/sib/042310.pdf) for approved equipment. Confirm the equipment and settings before starting. Maintain power and communications throughout programming.
