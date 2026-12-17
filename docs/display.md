# Factory display, converter and alternatives

[Inventory](retrofit.md) · [Firmware comparison](firmware-compatibility.md) · [Test checklist](installation-checklist.md)

**Pending verification.** Keep the original screen if the electrical checks pass and video remains stable across restarts. The [F82 catalog](https://www.realoem.com/bmw/enUS/showparts?diagId=65_2356&id=3R91-EUR-02_2013_F82_BMW_M4) for 07/2015–07/2016 and [specialist listing](https://naviandbmwparts.com/bmw-f30-3er-4er-apix1-nbt-display-88-monitor-40.html) support **65509387453** (65 50 9 387 453, short 9387453), 8.8-inch non-touch APIX1, 1280 × 480. Check the fitted label. Both its rated voltage and the donor's display output remain open.

## Two independent compatibility checks

| Question | Existing APIX1 | OEM APIX2 fallback |
| --- | --- | --- |
| Electrical supply | Earlier examples often use 8–9 V. The exact 9387453 rating is unresolved. | Often reported around 12 V. Verify the specific panel and donor output before connecting. |
| Video communication | Donor must support stable APIX1 output and matching panel settings. Check wake-up on the actual build. | Requires an APIX2 panel, matching cable and APIX2 output. Touch requires appropriate hardware. |
| Decision | Retain only with verified supply and repeatable video. | Prefer a compatible OEM 8.8-inch replacement if stability or electrical compatibility remains unresolved. |

**Community-reported.** [General retrofit guidance](https://www.prolazo.com/chassis/f30) and the following [German forum table](https://www.f30-forum.de/forum/thread/14153-f36-upgrade-von-6-5-auf-8-8-bj-2014/) are leads for measurement. The [contributor's caveat](https://www.f30-forum.de/forum/user-post-list/5908-mads/) explicitly questions the later entries. See also the [earlier discussion](https://www.f30-forum.de/forum/thread/246-kleines-display-durch-gro%C3%9Fes-ersetzen/?pageNo=42).

| 8.8-inch part | Reported voltage | Reported interface |
| --- | --- | --- |
| 65509292248 | 7.5–9 V | APIX1 |
| 65509387453 | 12 V, disputed | APIX1 |
| 65506822626 | 12 V | APIX2 |

The owner's notes cite a [bench report for 9387453](https://f30.bimmerpost.com/forums/showthread/1213730/guide-to-upgrade-6-5-screen-to-8-8-screen-hu-entrynav/page/31?p=27154717) where roughly 8–8.3 V produced a backlight and “NO SIGNAL”. This establishes neither a normal picture nor the complete operating range. The head unit's 12 V / 12 A input label says nothing about the screen rail.

## Purchased converter

**Reported by installer.** Armen recommends reducing voltage, citing about 8.5 V for APIX1 and 12 V for APIX2. **Pending verification.** The owner bought the recommended [focusoncarlights cable, item 165964002326](https://www.ebay.com/itm/165964002326). The listing showed US$59.99. The [seller description](https://itm.ebaydesc.com/itmdesc/165964002326) describes a shielded 100 cm plug-in cable with an integrated converter for EVO and APIX1. The earlier delivery estimate was December 26, 2026. Receipt and installation are unconfirmed.

Check connector keying, output under load and explicit 9387453 compatibility. A voltage converter cannot switch the panel's APIX protocol or guarantee firmware Y stability. [Integrated Automotive](https://integratedautomotive.co.uk/product/nbt-evo-apix1-to-apix2-voltage-converter-display-cable/) supplies a comparable product. [Owners describe intermittent black screens](https://x3.xbimmers.com/forums/showthread/1811605/is-my-nbt-screen-compatible-with-nbt-evo-id6-headunit) with some setups.

## Verify power before changing the working ID4 system

1. Photograph the panel label and connectors privately. Obtain the correct vehicle wiring diagram and identify supply and return contacts. Stop if the pinout or safe access is unclear.
2. Prefer a suitable HSD breakout and a qualified technician. For [DC voltage measurement](https://www.fluke.com/en-us/learn/blog/digital-multimeters/how-to-measure-dc-voltage-with-a-digital-multimeter), use DC volts with black in COM and red in V/Ω. Measure across the verified supply and return under normal display load. Avoid adjacent contacts, current mode and probing unknown pins.
3. Record voltage, measurement point and conditions in a [sanitized observation](../observations/TEMPLATE.md). Around 8–9 V would support evaluating a reducer if the donor output is higher. Around 12 V would warrant further investigation of direct operation.
4. Independently establish the donor's output, the cable's output if used, and the panel's permissible range. Do not energize the panel from an unverified source. A factory reading alone cannot establish maximum ratings.

## Coding references

**Community-reported.** An [F-series owner](https://www.f30-forum.de/forum/thread/13133-retrofit-auf-nbtevo-id5-6/) reported restoring an original screen. A [second discussion](https://f22.bimmerpost.com/forums/showthread/1998819/retrofitting-nbt-evo-id6-unit-into-a-2015-f22-stock-equip-w-entrynav-connecteddrive/page/2) compares signal profiles. The examples below are for comparison with the actual HU_NBT2 coding data (CAFD). No donor read has been made.

| Field | 8.8-inch APIX1 reference | 8.8-inch APIX2 touchscreen example |
| --- | --- | --- |
| `CID_APIX_MODE` | `apix1` | `apix2` |
| `CID_COM_MODE` | `spi` | `mii` |
| `CID_COLOR_DEPTH` | `18` | `24` |
| `CID_DISPLAY_RES` | `1280_480` | `1280_480` |
| `CID_DISPLAY_SIZE` | `8_8` | `8_8` |
| `DISPLAY_SIZE_RESOLUTION` | Read stock | `8.8_1280x480` |
| `CID_HMI_TOUCH` | Non-touch | `aktiv` |
| `CID_TOUCH` | Non-touch | `aktiv` |

Check field names and availability against the installed CAFD. Use touch settings only with compatible touch hardware. Ordinary display coding is a separate task from vehicle assignment and feature authorization. The earlier HU Engineering Tool 2.6 PRE listing described diagnostics and USB project preparation. It provided no proof of CID editing, permanent pairing or support for this build. The software was never tested here.

## Replacement options

**Pending verification.** Confirm part numbers, F82 mounting, connectors, harness, display supply, coding and supported touch paths before buying. The configurations and prices are reported listings.

| Option | Evidence and trade-offs |
| --- | --- |
| OEM 8.8-inch APIX2 non-touch, preferred | [65506822626 / 6822626](https://alpincars.com/en/displays/25507-oe-bmw-f30-f32-f36-f80-m3-nbt-evo-88-cid-central-information-display-apix2-6822626.html). Reported 07/2016–07/2017 application in the [European F82 catalog](https://www.realoem.com/bmw/enUS/showparts?diagId=65_2356&id=3R91-EUR-02-2017-F82-BMW-M4). Check US fitment. |
| OEM touch candidate | [65508709339 / 8709339](https://navi4bimmer.com/products/cid-apix2-touchscreen-for-nbt-evo-entrynav2-8709339). Verify full part number, APIX2 and touch support. |
| PEMP Linux 10.25-inch | [Manufacturer listing](https://www.pempcar.com/products/bmw-f30-evo-linux-carplay) and [retail reference](https://a.co/d/08gsPsKi). Reported EVO ID5/ID6 six-pin input, resolution selection, touch, wireless CarPlay and Android Auto. Confirm the supplied adapter, F82 mounts and OEM video passthrough. |
| Xtrons QWBX24EVB12THL | [EVO model](https://xtrons.com/product/bmw-3-4-series-android-os-oem-system-qualcomm-685-octa-core-8gb-ram-256gb-rom-qwbx24evb12thl/), previously US$669.99. Reported 12.3-inch touch, Android 14, Snapdragon 685, 8 GB / 256 GB, wireless CarPlay and Android Auto. **Confirmed by manufacturer documentation** for this listing, the original BMW interface still uses the controller and lacks touch operation. F82 mounting unconfirmed. QWBX24NB12THL targets standard NBT. |

An aftermarket screen's own CarPlay interface does not establish native BMW CarPlay activation. Preserve OEM controller access and check switching to the original interface, camera and parking overlays.
