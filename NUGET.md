# Business Rule Conflict Finder

Review conflicting Microsoft Dataverse business rules in XrmToolBox. The tool reads active process definitions through the current connection and does not change your environment.

## First scan

1. Open Business Rule Conflict Finder in XrmToolBox. Use Demo to explore sample rules without a connection.
2. Connect to a sandbox and choose **Scan Dataverse**. Filter by table, field or finding.
3. Select a conflict to compare the rule conditions and actions. Use **Link A** or **Link B** to copy the rule URL into the appropriate browser profile.
4. Export the visible selection to Excel for a priority dashboard, detailed evidence and recommendations. Use **Set baseline** to compare subsequent scans within the same session.

## Example

Two rules show and hide the same field when it contains data. The report suggests a nonempty test value. Check the form on load and after editing the value, then decide which rule should control visibility.

## Limits and privacy

This is static analysis. A potential conflict is a review prompt. Complex conditions, execution order and form scope may require manual verification. Coverage gaps indicate incomplete analysis. Reports may contain internal names, identifiers and business logic. Review them before sharing.

[Documentation](https://github.com/HakimMouchquelita/BusinessRuleConflictFinder) · [Report an issue](https://github.com/HakimMouchquelita/BusinessRuleConflictFinder/issues)

## License

MIT © 2026 Hakim MOUCHQUELITA. See LICENSE.txt in the package.
