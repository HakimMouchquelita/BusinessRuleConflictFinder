# Release review · 1.0.0

[Official checklist](https://www.xrmtoolbox.com/documentation/for-developers/deploy-your-plugin-in-plugins-store/plugin-validation-check-list/) · [Publication guide](https://www.xrmtoolbox.com/documentation/for-developers/deploy-your-plugin-in-plugins-store/)

## Package and evidence

- Package ID `HakimMouchquelita.BusinessRuleConflictFinder`. Assembly 1.0.0.0, package 1.0.0. Target .NET Framework 4.8. Dependency XrmToolBox 1.2025.10.74.
- The package contains the DLL under lib/net48/Plugins, a PNG icon, project URL and icon URL. Verify anonymous access to both URLs before publishing.
- Small and large icons are provided through plugin metadata. Scan uses ExecuteMethod and WorkAsync. These code checks do not replace interactive testing.
- User screenshots on XrmToolBox 1.2025.10.74 show a connected scan of 74 active rules, a high priority visibility conflict, link A copied and an Excel report with 11 filtered conflicts. The host also displayed a Tool Library initialization error. Retest on a clean host.
- The exported report showed one high priority row and ten requiring review. These counts describe the test environment only.

## Remaining Windows checks

1. Start disconnected. Open the tool, run Demo and try filtering and exporting. Scan Dataverse should prompt for a connection. Cancel and retry.
2. Resize the host and check both icon sizes. Verify the interface remains responsive during a scan.
3. Connect to a test environment, scan, and copy both links for a pair. Check that the selected browser profile opens the correct records.
4. Set a baseline, rescan without edits and expect an empty comparison. Test a controlled change in a sandbox and restore the fixture.
5. Check CSV and all three Excel sheets. Verify that only filtered rows are exported.

## Portal submission

Publish the reviewed package to NuGet, wait until the version is available, then [register the package ID](https://www.xrmtoolbox.com/plugins/new/). Record the resulting status separately. Only the XrmToolBox team can approve publication in the Tool Library.
