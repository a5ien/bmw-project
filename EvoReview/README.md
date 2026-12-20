# EVO Review for Windows

For the separate Windows utility that reads the original car through installed E-Sys, see [EVO Backup](Backup/README.md).

Offline Windows Forms prototype for the F82 retrofit. It reads a single head-unit text report and compares its reported VIN with an optional 17-character target. All processing stays on the computer. It has no vehicle connection, programming or activation functions.

## Build and try it

From the repo root in Windows PowerShell with the .NET Framework 4.x compiler installed:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:EvoReview\EvoReview.exe EvoReview\HeadUnitReport.cs EvoReview\Program.cs
if ($LASTEXITCODE -eq 0) { .\EvoReview\EvoReview.exe }
```

Select **Preview example** to check the synthetic sample. Expect different VINs, a sample software build, a B7F87A reference and a canceled CarPlay FSC even though the certificate status says accepted. Turn preview off to restore the previous input.

## Review a real report

Paste the text of one HU_NBT2 report or open a UTF-8 `.txt` or `.log` up to 512 KiB. Enter the target VIN locally if you want a comparison. Save the masked summary privately and review it before sharing.

- Recognized fields include a labeled VIN, a literal `NBTevo_…` string, fault code `B7F87A` and an `FSCStatus` line under AppID 323 (0x143). The prototype assumes this denotes CarPlay. [Verify the mapping](../docs/used-evo-service-research.md#vehicle-identity-and-feature-authorization) against the actual head unit.
- A fault mention may be historical. A matching VIN does not prove protection status. The part number in the summary comes from the project notes.
- Missing data stays unknown. Conflicting records require a fresh, single-unit export. Native binary NCD files and scans from multiple modules are outside the parser's scope.
- The summary omits the original log and shows only the last four characters of each VIN. Keep real scan data outside version control.

The example is synthetic. Real donor output still needs validation. Useful future contributions include sanitized parser fixtures, comparison of the five [CID values](../docs/display.md), and an offline framework hash check.
