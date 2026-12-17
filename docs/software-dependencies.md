# Remote session software and privacy

[Specialist scope](used-evo-service-research.md) · [Installation checklist](installation-checklist.md)

**Reported by installer.** The proposed Windows session uses the dependencies below. **Pending verification.** The owner recorded file metadata only. No archive contents, provenance, signatures, licenses, safety or local installation are established. This inventory is documentation only. Keep private download references, files and access details outside Git.

## Archive inventory

| Name as supplied | Compressed bytes | Intended use and limits |
| --- | ---: | --- |
| `NBT EVO ID5 Update (007_051_002).7z` | 6,236,002,727 | Leading firmware candidate. [iDriveDeck](apps.md) associates this revision with Y24073J. Filename and internal build still need comparison. |
| `NBT_EVO_ID4_ID6_1803_532.7z` | 5,774,757,423 | 18-03 fallback candidate, exact build unresolved. |
| `E-Sys 24.04.00.zip` | 116,084,967 | Intended for programming, vehicle order coding and head-unit or display configuration. Verify compatibility with the data set. |
| `FeatureInstaller.zip` | 94,833,371 | Proposed feature activation application. Possession does not establish valid licenses or certificates. |
| `v.4.62.32_PSdZData_Lite.7z` | 1,471,891,125 | E-Sys coding data. Treat full ECU firmware payloads as unavailable until verified. |
| **Total** | **13,693,569,613** | **13.69 GB compressed**. Allow additional space for extraction, tool workspace and private backups. Check free storage on the actual session laptop. |

Owner-recorded Drive SHA-256 for the **Lite archive only** is `38998f3a06eb70cb85e2ae9042837a4a73776e9603c43fbc15b624aec49ad949`. A matching local digest would indicate consistency with that metadata. Publisher authenticity and software safety require separate checks.

**Unverified hypothesis.** Lite usually omits the complete flash payloads. The two EVO archives may be supplied to cover that gap. Confirm dependencies and precise versions before scheduling. The previous `PSdzData 4.61.20 Full.7z` was deleted. Its earlier emulator research is preserved on the [apps page](apps.md#first-emulator-contribution).

## Proposed remote access

**Reported by installer.** [Radmin VPN](https://www.radmin-vpn.com/) for virtual network connectivity and [UltraViewer](https://www.ultraviewer.net/) for desktop control. The proposed filenames refer to versions 2.1.4952.2 and 6.6 respectively. These are vendor homepages for identification only.

**Unverified hypothesis.** Specialist workstation → internet → dedicated Windows laptop → ENET → M4. Ask which machine runs each tool, what network resources are reachable, who controls the desktop, whether elevation is needed and who will recover a disconnected session. No remote access has been arranged by this documentation update.

## Session safeguards

**Pending verification.** Use this plan alongside [CISA's remote access guidance](https://www.cisa.gov/sites/default/files/2023-06/guide_to_securing_remote_access_software.pdf) and the [power requirements](retrofit.md#vehicle-programming-power).

- Use a spare laptop or isolated Windows installation with only the required project data. Disconnect personal drives and cloud sync. Sign out of email, financial sites and password managers.
- Confirm the specialist's identity and the work scope independently. Obtain only the agreed software. Verify publishers, digital signatures and checksums against independent trusted sources where available. Scan archives and extracted files locally before execution. Do not upload proprietary material to public scanners.
- Resolve warnings or missing provenance before granting access. Keep endpoint protection enabled. Keep access supervised, temporary and limited to the agreed work. Decline unattended access.
- Keep original FA, build date, SVT, head-unit coding, diagnostic reports and legitimate vehicle-specific backups private and available for rollback. Agree on a recovery plan before programming.
- After a confirmed safe end to programming, revoke access, leave temporary networks, remove unnecessary VPN and desktop software and check for persistent access. Save final reports privately and publish only redacted observations.
