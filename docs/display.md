# Factory display and donor output

The catalog screenshot for the 07/2015–07/2016 F82 shows **65509387453**, an 8.8-inch panel. [A specialist listing](https://naviandbmwparts.com/bmw-f30-3er-4er-apix1-nbt-display-88-monitor-40.html) identifies it as APIX1. Confirm the physical label in case the car has had a screen replacement.

**Keeping this panel means checking the donor for APIX1 output.** Selecting APIX2 on the donor only makes sense with an APIX2 display. The panel's physical interface is fixed. The values below are community references for the head unit. Neither column is a read from our donor.

| CID parameter | 8.8-inch APIX1 reference | 8.8-inch APIX2 reference |
| --- | --- | --- |
| `CID_APIX_MODE` | `apix1` | `apix2` |
| `CID_COM_MODE` | `spi` | `mii` |
| `CID_COLOR_DEPTH` | `18` | `24` |
| `CID_DISPLAY_RES` | `1280_480` | `1280_480` |
| `CID_DISPLAY_SIZE` | `8_8` | `8_8` |

An [F-series owner, post 4](https://www.f30-forum.de/forum/thread/13133-retrofit-auf-nbtevo-id5-6/) reported restoring the original 8.8-inch screen after a head-unit swap. A [second retrofit thread](https://f22.bimmerpost.com/forums/showthread/1998819/retrofitting-nbt-evo-id6-unit-into-a-2015-f22-stock-equip-w-entrynav-connecteddrive/page/2) lists both signal profiles. Record the actual field names and values from the installed coding data, which may vary by version.

## Questions to resolve before buying parts

- **Power.** An [owner-compiled table](https://www.f30-forum.de/forum/thread/246-kleines-display-durch-gro%C3%9Fes-ersetzen/?pageNo=42) lists 65509387453 as 12 V APIX1. Earlier notes assumed 8.5 V based on other panels. Confirm the panel specification and donor display supply independently. The head-unit input label cannot settle this. A [step-down cable](https://integratedautomotive.co.uk/product/nbt-evo-apix1-to-apix2-voltage-converter-display-cable/) changes supply voltage only.
- **Reliability.** [Owners report intermittent black screens](https://x3.xbimmers.com/forums/showthread/1811605/is-my-nbt-screen-compatible-with-nbt-evo-id6-headunit) with some converter setups. A universal firmware cutoff and the need to downgrade this donor have not been established. Check the donor build and repeat cold-start and wake tests.
- **Replacement screen.** Candidates are [6822626, non-touch](https://alpincars.com/en/displays/25507-oe-bmw-f30-f32-f36-f80-m3-nbt-evo-88-cid-central-information-display-apix2-6822626.html) and [8709339, touch](https://navi4bimmer.com/products/cid-apix2-touchscreen-for-nbt-evo-entrynav2-8709339). Verify F82 mounts, connectors, cable and coding before ordering. For an aftermarket Linux display, verify native EVO video passthrough and controller support separately from the screen's own CarPlay interface.

## Tool evidence

The [HU Engineering Tool 2.6 PRE listing](https://binunlock.com/r/bmw-hu-engineering-tool-for-cic-nbt-evo.472/) describes diagnostics, FSC/SWT work and USB project preparation. The listing does not establish CID coding, permanent donor pairing or compatibility with our firmware. The download was not tested. Use the stock coding export as the display baseline. Keep the original configuration for rollback.
