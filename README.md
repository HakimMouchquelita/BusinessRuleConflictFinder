# Business Rule Conflict Finder 0.3.0
![Plugin icon](assets/logo.png)

Read-only XrmToolBox plugin for Dataverse. Review opposing actions, investigate possible overlaps and compare findings after a change. English interface. [Guide français](README.fr.md)

## Local installation
Close XrmToolBox. Back up the previous DLL outside Plugins. From the release archive copy only BusinessRuleConflictFinder.dll into %APPDATA%\MscrmTools\XrmToolBox\Plugins. Restart and search Tools for Business Rule Conflict Finder. Restore the backup with the application closed to roll back.

## Acceptance checks on Windows
1. Open Demo without a connection. Confirm three sample rules are loaded. Demo resets the comparison.
2. Connect to a sandbox with permission to read processes. Select Scan Dataverse. Filter for cra26_name if using the BRCF test fixture. Verify that BRCF 01 - Afficher Name and BRCF 02 - Masquer Name appear together for opposite visibility actions. Check Open A/B when available against the intended environment.
3. Select Set baseline. Scan again without editing. Changes only should be empty for identical results. In an isolated test solution, change one test action to match the other, activate, scan and check that the previous conflict disappears from current findings. Restore the fixture. The baseline is session-only. Compare within the same environment.
4. Export filtered results to XLSX and CSV. Compare visible rows and check accented text. Treat reports as internal data.
5. Check a denied connection and a table with no matching rules. Record host version, errors and screenshots before submission.

## Interpretation
Analysis depends on available rule definitions and supported expressions. Test input suggests a value for supported numeric comparisons. Check actual field constraints, branches, form scope and execution in the app. Unknown conditions need manual review. A missing finding does not prove a fix. No automatic changes are applied.

## Build
Windows, .NET SDK, .NET Framework 4.8 targeting pack and NuGet CLI on PATH. Run .\Pack.ps1 from PowerShell to build BRCF.sln, execute tests and pack. The NuGet package is a submission candidate pending host testing and review.
