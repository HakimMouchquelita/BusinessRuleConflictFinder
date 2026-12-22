# Business Rule Conflict Finder

A read-only XrmToolBox prototype by Hakim MOUCHQUELITA for reviewing active Dataverse business rules. [Guide en français](README.fr.md)

## Try it locally

On Windows with the .NET 8 SDK and .NET Framework 4.8 targeting pack, run:

    dotnet build BRCF.sln -c Release
    dotnet run --project Tests -c Release

Close XrmToolBox. Copy only Plugin/bin/Release/net48/BusinessRuleConflictFinder.dll into the Plugins folder of your test installation (target 1.2026.9.78). Restart and open Business Rule Conflict Finder. Choose **Démo** for two possible conflicts and one possible duplicate. Use **Analyser Dataverse** in a sandbox with permission to read processes. Refresh after changing connections. CSV exports the filtered view and may include sensitive rule values.

## How to interpret results

The scanner compares literal actions from distinct rules on the same table, field and operation. It recognizes selected JavaScript calls and XML attributes. It does not evaluate arbitrary expressions, form scope or branch overlap. Partial extraction can miss actions. Check each alert in Power Apps. An empty report cannot establish that the rules are consistent.

## Validation status

Seven synthetic checks cover the analysis engine. Windows loading and actual Dataverse rule formats still need verification. Before releasing, test opposing visibility actions on the same field and form in a sandbox, then disable one rule and verify that the alert disappears. Check disconnected startup, connection selection, resizing and CSV export.

No public package has been released.
