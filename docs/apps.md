# Emulator and native ID6 apps

[Firmware decision](firmware-compatibility.md) · [Acceptance checklist](installation-checklist.md)

## iDriveDeck evidence

**Confirmed by upstream project documentation.** Reviewed [iDriveDeck's compatibility matrix at 9c947a5](https://github.com/inotbarnacle/iDriveDeck/blob/9c947a55efd6a197d061fc9aa2828380d62a6ebb/source/docs/COMPATIBILITY.md) and [installer at that revision](https://github.com/inotbarnacle/iDriveDeck/blob/9c947a55efd6a197d061fc9aa2828380d62a6ebb/Installer.md). The matrix records different levels of evidence. Owner results below are **community-reported**. No application has been validated on our donor.

| NBTevo build | Evidence and limits |
| --- | --- |
| `N18032I` | Reference unit opened the documented dashboard menus. |
| `N18092I` | Same framework pair. An owner [reported success](https://github.com/inotbarnacle/iDriveDeck/issues/31) with an earlier package. |
| `Y24073J` | The matrix maps revision `007_051_002` to this profile. Earlier QNX loading passed. [Issue 56](https://github.com/inotbarnacle/iDriveDeck/issues/56) describes clipping at 1440 × 540 and [issue 77](https://github.com/inotbarnacle/iDriveDeck/issues/77) describes empty menus. [Issue 105](https://github.com/inotbarnacle/iDriveDeck/issues/105) contributed a profile match and reports freezing after initial use. Retest at 1280 × 480 on the actual car. Treat in-car rendering as beta until tested. |
| `K17052I` | [Issue 117](https://github.com/inotbarnacle/iDriveDeck/issues/117) reports four apps running with a manually added profile on a 2018 split-node F82 at 1280 × 480. The hashes match the M17345I pair. The owner also reported a blank S55 coolant gauge, so check signal accuracy separately from menu launch. |

Before implementation, recheck the [live matrix](https://github.com/inotbarnacle/iDriveDeck/blob/main/source/docs/COMPATIBILITY.md) and [installer documentation](https://github.com/inotbarnacle/iDriveDeck/blob/main/Installer.md). The latter references Bavarian SSH Client for temporary access. No access was established here. Record the actual pair of framework hashes, firmware, app release, display size and diagnostic gateway. A matching pair does not demonstrate correct pixels, S55 signals or display electrical compatibility.

## Keep the builds separate

| Source | Status |
| --- | --- |
| Factory M4 | Pending verification. `NBTevo_E15501A` recorded in the original notes. |
| Used Harman 65126841693 | Pending verification. Record an actual diagnostic reading or version screen. |
| Earlier ID6 dashboard reference | `NBTevo_N18032I`, 1280 × 480. This is a reference for comparison only. |
| QEMU | Pending verification. Partial build and extracted reference firmware reported by the team. Record source revision, successful boot and input hashes separately. |

## First emulator contribution

The old `PSdzData 4.61.20 Full.7z` archive was deleted. Its historical index listed three candidate files. The listing established filenames only. For any retained extracted inputs, record the emulator repository and commit, the three required filenames, and the expected SHA-256 values from that revision. Compare local bytes with expectations and record results in a [separate observation](../observations/TEMPLATE.md). Keep the files private.

Example for a directory containing just the three extracted inputs on Windows:

```powershell
Get-ChildItem -LiteralPath .\private\emulator-inputs -File | ForEach-Object {
    [PSCustomObject]@{
        File = $_.Name
        Bytes = $_.Length
        SHA256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    }
}
```

The historical hashes below match the upstream N18032I pair at the reviewed revision. Recheck them against the intended release. They serve a different check from the three emulator inputs.

| Framework | Historical SHA-256 |
| --- | --- |
| `libAppFramework.A.so` | `93f4c7ab7e59c0adf7923b9b491de06165ba9d97bbe7412292e7ddc418ca2123` |
| `libCoreFramework.A.so` | `64ba154c68c772f9ca779fc18507f5b34715be58ded4a198b8a62b90d16c3ee0` |

## In-car app milestone

1. Check [iDriveDeck](https://github.com/inotbarnacle/iDriveDeck) release requirements for NBT EVO ID6. Record the release, supported framework pair, display layout and rollback method. Preserve backups privately.
2. Start with WarmDeck or BoostDeck. Verify the My Vehicle entry opens and responds to the factory controller after restart.
3. Compare coolant temperature with an independent diagnostic reading at the same time while parked. Record both values and units. Validate additional S55 signals individually. An emulator screenshot proves rendering only.

Other sources for development include [MGD4096's native gauge app](https://github.com/MGD4096/Gauge-App-for-NBTEvo-and-EntryNav2) and [NBTFoundry Manager](https://github.com/NBTFoundry/manager). Check licenses, firmware support and potential overlapping menu changes before combining projects. The initial scope is read-only gauges on a stock rear-wheel-drive M4.
