# What a used NBT EVO service can deliver for the F82

Research updated December 16, 2026 · US 2016 M4 · original EVO ID4 · used Harman 65126841693-01 · original 8.8-inch APIX1 display · iDriveDeck and wireless CarPlay goals

[Inventory](retrofit.md) · [Community cases](research-findings.md) · [Session dependencies](software-dependencies.md)

## Specialists contacted

**Reported by installer.** These are the owner's summaries of estimates. **Pending verification.** No payment is confirmed, no session has taken place and no firmware has been flashed.

| Specialist | Scope discussed | Unresolved |
| --- | --- | --- |
| **Armen Hovh, preferred · US$85** | Recommended by multiple BMW Coding members. Offered retrofit help while excluding a guarantee for the original screen. Normally uses Y, suggested 1803 as a fallback, recommends a converter and requests a minimum 10 A charger. Says programming can proceed with the screen disconnected. | Confirm vehicle assignment, protection recovery, FSC origin and authenticity, North American navigation, native wireless and fullscreen CarPlay, support duration, future coding and recovery costs. His APIX1 patch is untested by him. His charger minimum alone cannot establish [power adequacy](retrofit.md#vehicle-programming-power). |
| [Up North Coding](https://www.facebook.com/UpNorthCoding/), Oliver | £250 for the original ID4 flash, then £150 for the donor request. Advised a full genuine FSC set and said the US unit avoids regional conversion costs. Quoted £450 for a genuine CarPlay FSC and offered separate aftermarket activation. | Exact £150 inclusions unclear. Owner does not want the £450 option. Separate feature entitlement, region and coding in any revised quote. |

See the [F82 installation example](research-findings.md#installer-examples) for the important difference between standard NBT and the M4's original EVO ID4. The earlier public offers below remain comparison points.

## Vehicle identity and feature authorization

**Confirmed by manufacturer documentation.** [SI B65 13 16, April 2018](https://static.nhtsa.gov/odi/tsbs/2018/MC-10138404-9999.pdf#page=2) identifies the ISTA function “Initialization of head unit component protection” and BMW's replacement enable-code process. The [June 2018 revision](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) explicitly adds F82. Detection of another VIN can activate Trusted VIN protection, set `B7F87A` and cancel existing FSC/SWT codes. Navigation, voice and satellite radio can be lost.

**Pending verification.** These application identifiers are research leads only. Verify each mapping and status in the actual HU configuration before interpreting it.

| Discussed application ID | Working reference |
| --- | --- |
| `0170` | Component protection |
| `0143` | Apple CarPlay, also the assumption used by [EVO Review](../EvoReview/README.md) |
| `00A0` | Navigation-related, exact role unresolved |

The earlier 1AA/170 service listing did not establish the correct application, method or eligibility for this donor. These identifiers are distinct from the diagnostic fault code. [BMW's repair-kit guidance](https://bmwtechinfo.bmwgroup.com/sib_attachments/B65%2013%2012%20Attachment%205.pdf#page=1) covers existing vehicle entitlements. **Unverified hypothesis.** With no original CarPlay and no later purchase established, the M4's repair kit is unlikely to contain a CarPlay entitlement. Confirm with the provider. Check [activation, fullscreen and antenna](firmware-compatibility.md#four-carplay-checks) individually.

**Recommendation.** Keep the original HU installed for the baseline. Request a compatibility assessment before paying for adaptation or connecting the donor to the car. No reviewed listing explicitly guarantees a customer-supplied 65126841693 on an F82 with the original display, factory telematics and recovery of canceled authorizations. The project has no diagnostic report confirming this donor's software or protection state.

## Is protection removal alone enough?

For a permanent installation, ask for the donor to be accepted by the M4 under the M4's own vehicle identity. A provider may include this in the same service. No reviewed source establishes a mandatory separate manual VIN write, or documents this F82 setup retaining a different donor VIN with normal protection, working licensed features and a successful full sleep/wake test. The donor has no recorded active fault yet.

| Offer | Evidence needed before accepting it |
| --- | --- |
| Clear B7F87A | Obtain current fault status, the assignment outcome and feature status after restart. A cleared fault log only records the state of the log. |
| Reset a previous association | Establish who completes the vehicle assignment and how it will be verified. |
| Change the VIN shown in diagnostics | Ask whether the HU is accepted by the car and which vehicle-specific features work. |
| Complete integration | Specify the M4's VIN as the target, all included features, firmware changes, rollback terms and the final diagnostic and functional tests. |

### Why search results disagree

**Confirmed by manufacturer documentation** for the BMW procedures below. Owner experiences are **community-reported**. Applicability to a permanent used-unit conversion is **pending verification**.

- The [November 2016 bulletin](https://static.nhtsa.gov/odi/tsbs/2016/MC-10146964-9999.pdf#page=1) prescribed replacement after lockout. The [June 2018 revision](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) adds the F82 and documents recovery. The recovery described after a swap does not grant eligibility to reuse another car's module.
- The June revision dates Trusted VIN on NBT EVO to the November 2015 software release. The separate November 2016 production reference in its attachment discusses specified BDC vehicles. The donor's July 2016 date code cannot establish an exemption.
- [ISTA 4.34.2x release notes, pp. 6–7, German copy hosted by Motor-Talk](https://www.motor-talk.de/forum/aktion/Attachment.html?attachmentId=792928#page=6) distinguish releasing an existing association and pairing the head unit again when a BDC is replaced. Page 7 separately lists the F82 among cars with FEM. The BDC example changes the vehicle controller and retains the HU. Our project keeps the FEM and changes the HU.
- In an [October 10, 2020 follow-up](https://f80.bimmerpost.com/forums/showthread/1606599/what-do-i-need-to-upgrade-id4-gt-id6/page/2), a 2016 M4 owner reports sourcing most components from a forum member and having the head unit coded to the M4's VIN. The owner also changed to an 8.8-inch touchscreen. The account supports a VIN-specific retrofit but does not disclose the underlying procedure.
- [BMW SI B65 22 14, p. 2](https://static.nhtsa.gov/odi/tsbs/2020/MC-10174032-9999.pdf#page=2) identifies the initial navigation authorization as VIN-specific. This is a delivery procedure. It illustrates why a functioning display or a cleared fault does not establish authorization for navigation. [Bimmerfit's used-unit guide](https://www.bimmerfit.de/en/blogs/ratgeber/bmw-headunit-navi-gebraucht-nach-tausch-anlernen) also separates vehicle identification from activation and equipment coding.

## What “programmed to your VIN” can mean

| Work | What to verify | DIY scope |
| --- | --- | --- |
| Identification | Actual hardware and software inventory, current faults, existing display settings | Record the stock car first. A part number or file from a reference firmware archive cannot identify the installed software. |
| Equipment coding | Display, audio, controller, HUD, cameras and telematics work with the M4's equipment | Preserve the original vehicle order and coding. Review supported configuration options once the replacement is communicating reliably. |
| Programming | Exact software level before and after, and reason for any change | Defer the flash decision until the original screen and app requirements have been checked. |
| Vehicle assignment and initialization | Correct vehicle identity reported by the HU and no active component protection after a sleep/wake cycle | A matching VIN in a diagnostic report alone cannot verify a trusted association. No public BMW self-service procedure for this used donor was identified. |
| Feature authorization | Separate status and functional tests for navigation, voice, satellite radio and CarPlay as applicable | A repair package can restore existing entitlements. Request the basis for any new feature separately. |

## Which resources actually matter

**Confirmed by manufacturer documentation** for the tools and service routes described by their publishers. The specific independent service implementation is **pending verification**.

1. **Connection and tools.** An ENET cable is useful for compatible F-series software. [BimmerCode's guide](https://bimmercode.app/manual/) documents ENET connections. [BimmerLink](https://bimmerlink.app/) lists M4 support and diagnostic fault reads. Its feature list does not promise a complete FSC report. BMW North America's [TIS guide, pages 3 and 7](https://bmwtechinfo.bmwgroup.com/tisUI/assets/site_information.pdf#page=3) lists ICOM Next or a compatible J2534 interface for its official workflow. Page 7 excludes used-part installation from release-code and technical support. Buying an interface or subscription does not resolve that exclusion.
2. **Manufacturer involvement.** [BMW SI B65 13 16, pages 1–3](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=2) includes the F82. A different VIN can trigger B7F87A and cancel FSC/SWT feature codes. BMW advises against diagnostic swaps. The [attached release notes, section 4.1](https://static.nhtsa.gov/odi/tsbs/2018/MC-10145316-9999.pdf#page=12) discuss automatic pairing of a new part on specified BDC cars and direct non-BDC vehicles to technical support through IRAP at that time. The [US F82 parts catalog](https://www.realoem.com/bmw/enUS/showparts?diagId=61_2801&id=3R93-USA---F82-BMW-M4) lists FEM for this period. Confirm the gateway in the vehicle inventory. A demonstration on a BDC vehicle does not establish the procedure for this car.
3. **What a file can do.** [BMW's repair-kit instructions](https://bmwtechinfo.bmwgroup.com/sib_attachments/B65%2013%2012%20Attachment%205.pdf#page=1) describe a downloadable archive of active vehicle-specific authorizations for module replacement. The navigation procedure excludes upgrades. [BMW USA's service matrix](https://www.bmwusa.com/content/dam/bmw/marketUS/common/connected-drive/pdf/ServiceAvailabilityMatrix.pdf#page=7) identifies CarPlay as option 6CP, factory-equipped or purchased for eligible vehicles. A provider offering a file should identify the covered feature, target car, origin and recovery conditions. The file format alone establishes none of these.
4. **Independent software.** The providers below describe outcomes and connection requirements. Their public pages do not establish which proprietary software, supplier, or backend they use for this exact donor. A remote desktop session proves only that a technician can operate a connected computer.

## Three public offers compared

**Reported by installer.** Publicly advertised prices observed December 14, before options or taxes. Confirm availability and scope directly.

| Provider | Public scope | What is unresolved for this M4 |
| --- | --- | --- |
| [Bimmerfit](https://www.bimmerfit.de/en/products/bmw-gebrauchte-headunit-navi-anlernen-cic-nbt-nbt-evo) · €199 for NBT EVO | Checks a used unit, compares equipment, backs up agreed data and codes the configuration. Programming or initialization requires advance confirmation. | Explicitly excludes bypassing component protection. Can require a manufacturer procedure or shipment. Navigation and CarPlay are separate. Ask whether it can complete this specific used-unit assignment. |
| [Code My Bimmer](https://codemybimmer.ca/product/nbt-evo-retrofit-wiring-remote-programming/) · US$279.99 | Explicitly accepts compatible owner-sourced used EVO units. Lists wiring, remote programming, VIN matching, FSC activation and flashing where required. | Fitment lists F32/F33 and omits F82. Its FAQ requires a blue GPS port for factory navigation. Ask about the existing ATM/OABR configuration, recovery if B7F87A appears and a programming-only quote. |
| [BimmerTech](https://www.bimmer-tech.net/products-nbt-evo-remote-software-activation) · US$269.10 advertised base | Remote setup of a replacement EVO after installation. Fullscreen CarPlay is optional. | The page does not promise used-donor protection recovery. Obtain written acceptance before following its install-first instruction. |

### Evidence from owners

**Community-reported.** These are examples from other vehicles.

- A [2016 M4 owner](https://f80.bimmerpost.com/forums/showthread/1606599/what-do-i-need-to-upgrade-id4-gt-id6) reported a replacement HU with VIN-specific programming. A [second conversion report](https://f80.bimmerpost.com/forums/showthread/1606599/what-do-i-need-to-upgrade-id4-gt-id6/page/2) describes a preconfigured Harman unit with GPS, ConnectedDrive and SiriusXM retained. Neither demonstrates a protection-only solution with a mismatched VIN.
- A [March 2016 F83 discussion](https://f80.bimmerpost.com/forums/showthread/2028564/nbo-evo-id4-to-id6-retrofit-4g-gps-cable-question) describes the same missing blue GPS input and suggests GPS via ATM over OABR. This is forum advice. Confirm the M4's actual telematics module and working native location before accepting a navigation limitation.

## Preserve future DIY access

**Confirmed by manufacturer documentation** for BimmerCode and **confirmed by upstream project documentation** for iDriveDeck. Recheck against the installed versions.

- [BimmerCode's FAQ](https://bimmercode.app/faq/) documents coding restrictions after some third-party CarPlay or navigation modifications and on critical software levels. Ask what remains editable, how a software update affects the work and who handles recovery. This restriction is specific to BimmerCode.
- [BimmerCode for F82](https://bimmercode.app/vehicles/f32/) lists its fullscreen setting for NBTevo X and Y. This is a display setting for CarPlay, separate from the 6CP entitlement. It does not establish a minimum version for other tools or for gauges.
- [iDriveDeck's compatibility matrix](https://github.com/inotbarnacle/iDriveDeck/blob/main/source/docs/COMPATIBILITY.md) has evidence for N18032I, N18092I, P18362I and several later builds. Evidence varies by app. Match the actual framework pair and display through the [installer's compatibility check](https://github.com/inotbarnacle/iDriveDeck/blob/main/Installer.md) before selecting a build. An app report cannot establish the electrical compatibility of the [factory display](display.md).

## Request a written scope

> For a US 2016 F82 with EVO ID4 and an uninstalled US Harman 65126841693 HW 3.2, does the $85 cover authorized assignment, recovery if B7F87A appears, and restoration of existing features? What is the source of each FSC? Are North American maps, GPS via the original ATM, native wireless CarPlay and fullscreen included? Can you identify the build before changing it and specify the fallback if my 8.8-inch APIX1 screen stays blank? What power support, advance preparation or bench work is needed? Please confirm backup files, reports, future coding access, support after updates and costs if integration fails.

## Evidence to keep

1. Before removal, follow the [stock baseline](retrofit.md) and record which features actually work, including current native GPS position. Keep identifiers and raw exports private.
2. Before any change to the donor, obtain its software IDs, active versus historical faults, available authorization states and display configuration. Use [EVO Review](../EvoReview/README.md) only for the fields it supports. A fault mention in a log could be historical.
3. After integration, repeat the report following a full vehicle sleep and wake. Confirm identity, absence of active B7F87A, agreed feature statuses, repeated display start-up, controller, audio, HUD, cameras, GPS and wireless iPhone reconnection. Test before adding custom apps. A successful wake cycle cannot predict the effect of a later update.
