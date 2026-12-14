# F82 M4 · NBT EVO retrofit

The goal is native iDrive 6, wireless Apple CarPlay and [iDriveDeck](https://github.com/inotbarnacle/iDriveDeck) on a 2016 US M4. The first app milestone is to open a gauge with the original iDrive controller and verify its coolant reading against an independent S55 diagnostic reading.

**Project status · December 14, 2026** — The used Harman donor is in hand and uninstalled. Its installed firmware, VIN pairing, feature authorizations and current display settings are unknown. No hardware tests have been recorded yet.

| Area | What's here | Next contribution |
| --- | --- | --- |
| [Car and donor](docs/retrofit.md) | Hardware inventory, bench vs. remote setup, BMW service bulletin | Capture the original car's baseline and verify the adaptation route before first boot |
| [Display](docs/display.md) | APIX profiles and part-specific voltage evidence | Add the factory head unit's actual CID values |
| [Emulator and apps](docs/apps.md) | Reference hashes, QEMU status, gauge projects | Identify the emulator revision and verify each input locally |
| [EVO Review](EvoReview/README.md) | Windows report reader with synthetic preview | Test with a redacted, single-head-unit text report |

## Working together

Start each change on a branch from the latest merged `main`. Put one observation per file in `observations/` using [the template](observations/TEMPLATE.md). Keep the stock head unit, donor and emulator results separate. A source link, a measurement and an assumption carry different weight.

```sh
git switch main
git pull --ff-only
git switch -c research/factory-display
# Copy the template to observations/factory-display.md and fill it in.
git add observations/factory-display.md
git diff --cached
git commit -m "Record factory display configuration"
git push -u origin research/factory-display
```

Open a pull request against `main` for the other person to review. For work before the initial handoff merges, branch from `retrofit/f82-evo-review` instead.

Keep raw scans, VINs, serials, account details, certificates, FA/SVT/NCD backups, proprietary firmware and third-party binaries off GitHub. Use a local `private/` directory for sensitive material. Share source, links, version strings, hashes and sanitized results. Review the staged diff even when using the ignore rules.
