# Firmware decision for the used EVO

[Display electrical checks](display.md) · [Package inventory](software-dependencies.md) · [iDriveDeck evidence](apps.md)

**Pending verification.** The factory ID4's reported `NBTevo_E15501A` and the donor's July 2016 production date do not identify the donor software. First record the installed build and integration level. Preserve a working build when it meets the requirements. No update, patch or downgrade has been performed.

## Y versus 18-03

| Criterion | Y family | 18-03 (1803) family |
| --- | --- | --- |
| Reported by installer | Armen's usual choice and the leading candidate. Possible trouble with APIX1 on HW 3.2 or newer. The suggested compatibility patch remains untested by him and carries no guarantee. | Suggested fallback if APIX1 proves unstable. Installer expects possible limitations with newer apps. |
| Package identity, pending verification | Archive name references `007_051_002`. [Upstream](https://github.com/inotbarnacle/iDriveDeck/blob/9c947a55efd6a197d061fc9aa2828380d62a6ebb/source/docs/COMPATIBILITY.md) matches that revision to the Y24073J framework pair, also shared by T24081I. | Archive name ends in `1803_532`. Exact build unknown. Neither N18032I nor N18092I can be inferred from this name. |
| Community-reported display behavior | Intermittent blank screens reported on some later software. Unknown on this panel and cable. | More encouraging historical APIX1 reports, including a different vehicle with HW 3.2. No guarantee on 9387453. |
| Confirmed by manufacturer documentation for [BimmerCode](https://bimmercode.app/vehicles/f32/) | Its fullscreen setting lists X and Y with CarPlay already available. | Older N firmware falls outside this BimmerCode setting. This says nothing about whether other applications launch. |
| Confirmed by upstream project documentation | Y24073J has a profile and earlier load checks, with clipping and empty-content reports. | N18032I reference menus and N18092I owner success are documented. Test each app on the actual build. |

## Interpreting conflicting reports

**Community-reported.** [F30 discussion](https://f30.bimmerpost.com/forums/showthread/2242323/nbt-evo-retrofit/page/2?p=32834086), [CarTechnology discussion](https://www.cartechnology.co.uk/printthread.php?tid=65853), [BMWFAQ retrofit thread](https://www.bmwfaq.org/threads/retrofit-nbt-evo2-psdz.1059127/) and [additional field report](https://cartechnology.co.uk/showthread.php?pid=681259&tid=91153) raise concerns about APIX1 on newer builds. Hardware, coding, power and symptoms vary. These reports cannot establish a universal last compatible release.

A [2016 F06 640i report](https://github.com/st1ng/nbtevo-carplay-advanced/issues/1) describes HW 3.2 and APIX1 with `NBTevo_ID5_1803_Release`, `ID5_1803-510-1749I Build 66`. That weakens the claim that HW 3.2 always precludes APIX1. The car, panel and firmware differ from the proposed F82/Y combination.

## Choose after identification

1. Verify the display supply independently, read the actual panel configuration and agree on a recovery plan with the specialist. If the installed software works, document a baseline before considering changes.
2. If Y is proposed, confirm exact build, supported hardware, app profile and the response to blank video before authorizing programming. A claimed patch remains an **unverified hypothesis**.
3. If an electrically compatible display blanks, distinguish lost video from an unreachable head unit. Check repeatability after sleep and cold starts. See [troubleshooting](installation-checklist.md#troubleshooting).
4. Evaluate a verified OEM APIX2 screen or a specifically supported 18-03 build. Confirm feasibility and recovery for this exact unit before considering a downgrade. A lower version number alone does not establish a safe downgrade.

## Four CarPlay checks

For the remote service, request **native BMW wireless Apple CarPlay activation** and ask whether the US$85 quote covers it and fullscreen configuration. BMW option `6CP` and the proposed [FSC application mapping](used-evo-service-research.md#vehicle-identity-and-feature-authorization) `0143` refer to different identifiers. Verify the mapping and accepted status on this unit. Feature Installer is among the supplied tools. Its role in this session remains unconfirmed.

- **Pending verification.** Native activation requires a valid entitlement. The original M4 lacked CarPlay. Check [BMW 6CP eligibility](https://www.bmwusa.com/content/dam/bmw/marketUS/common/connected-drive/pdf/ServiceAvailabilityMatrix.pdf#page=7) separately from the donor's status. The owner has declined the quoted £450 route.
- **Confirmed by manufacturer documentation.** [BimmerCode's fullscreen option](https://bimmercode.app/vehicles/f32/) changes presentation on supported builds. Software ownership and coding tools supply no license.
- **Confirmed by physical inspection.** The burgundy WLAN port and Wi-Fi cable are present. Verify the antenna element, install a compatible one if missing and test wireless reconnection.
- **Pending verification.** If using an aftermarket display, test native CarPlay with the BMW interface selected. Screen-provided CarPlay can work independently.
