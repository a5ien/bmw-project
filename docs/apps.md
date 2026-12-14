# Emulator and native ID6 apps

## Keep the builds separate

| Source | Status |
| --- | --- |
| Factory M4 | `NBTevo_E15501A` recorded in the original notes |
| Used Harman 65126841693 | Installed build unknown. Record an actual diagnostic reading or version screen. |
| Earlier ID6 dashboard reference | `NBTevo_N18032I`, 1280 × 480. This is a reference for comparison only. |
| QEMU | Partial build and extracted reference firmware reported by the team. Source revision, successful boot and input hashes still need evidence. |

## First emulator contribution

The team previously identified three candidate files in an archive labeled `PSdzData 4.61.20 Full.7z`. An archive listing establishes filenames only. First record the emulator repository and commit, the three required filenames, and the expected SHA-256 values from that revision. Compare the local bytes of each file, then record results in a [separate observation](../observations/TEMPLATE.md).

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

The earlier app compatibility notes recorded these two framework hashes. Recheck them against the chosen upstream revision before using them. The relationship to the emulator's three inputs is unresolved.

| Framework | Historical SHA-256 |
| --- | --- |
| `libAppFramework.A.so` | `93f4c7ab7e59c0adf7923b9b491de06165ba9d97bbe7412292e7ddc418ca2123` |
| `libCoreFramework.A.so` | `64ba154c68c772f9ca779fc18507f5b34715be58ded4a198b8a62b90d16c3ee0` |

## In-car app milestone

1. Check [iDriveDeck](https://github.com/inotbarnacle/iDriveDeck) release requirements for NBT EVO ID6. Record the release, supported framework pair, display layout and rollback method. Preserve backups privately.
2. Start with WarmDeck or BoostDeck. Verify the My Vehicle entry opens and responds to the factory controller after restart.
3. Compare coolant temperature with an independent diagnostic reading at the same time while parked. Record both values and units. Validate additional S55 signals individually. An emulator screenshot proves rendering only.

Other sources for development include [MGD4096's native gauge app](https://github.com/MGD4096/Gauge-App-for-NBTEvo-and-EntryNav2) and [NBTFoundry Manager](https://github.com/NBTFoundry/manager). Check licenses, firmware support and potential overlapping menu changes before combining projects. The initial scope is read-only gauges on a stock rear-wheel-drive M4.
