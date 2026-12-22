# Business Rule Conflict Finder

![Business Rule Conflict Finder icon](assets/logo.png)

**XrmToolBox · Microsoft Dataverse · Version 1.0.0**  
Developed by Hakim MOUCHQUELITA. [Guide français](README.fr.md) · [Validation notes](VALIDATION.md)

Business Rule Conflict Finder helps makers and administrators investigate active business rules that act on the same column. It reads process definitions and compares actions without changing your environment.

## Example

Two rules run when the Name column contains data. One shows Name and the other hides it. The tool flags the pair, identifies a shared test input and suggests how to verify the behavior. Enter a nonempty name in a sandbox and check visibility on form load and after editing. Confirm the intended outcome with the process owner before changing a rule.

## Installation

The release candidate is pending publication. To test a local build, close XrmToolBox, back up any previous plugin DLL outside the Plugins directory, and place only BusinessRuleConflictFinder.dll in `%APPDATA%\MscrmTools\XrmToolBox\Plugins`. Restart XrmToolBox and search the Tools tab for Business Rule Conflict Finder. To roll back, close the host and restore the previous DLL.

## Review a solution

1. Try **Demo** offline to explore sample findings. Demo resets the session baseline.
2. Connect to a Dataverse sandbox with read access to process definitions. Choose **Scan Dataverse**.
3. Filter by table, field or finding. Select a row to inspect the two actions, condition evidence, suggested input and recommendation.
4. Use **Link A** or **Link B** and **Copy link**. Paste into the browser profile signed into the displayed environment. If automatic lookup fails, supply the root environment URL. Never enter credentials in this dialog.
5. Choose **Set baseline** before a controlled change. Rescan the same environment and select **Changes only**. A missing row can reflect access or parsing changes. Verify it manually.
6. Export visible rows to CSV or Excel. The Dashboard summarizes the exported selection. Detailed Analysis lists evidence. Recommendations contains rows with guidance.

## Interpret the results

| Finding | How to use it |
| --- | --- |
| Potential conflict | Compare opposing visibility, locking, requirement or value actions. High indicates a shared candidate input. Review indicates uncertainty. |
| Possible duplicate | Verify conditions and scope before consolidating matching actions. |
| Disjoint predicates | Supported conditions appear mutually exclusive for a stable input. Check scripts and event ordering. |
| Coverage gap | Review the rule manually. Its actions may be unsupported, incomplete or beyond a comparison limit. |

The scanner interprets selected JavaScript and XAML patterns, including simple numeric comparisons and Dataverse Null and NotNull checks. Nested conditions, custom scripts, form scope and execution order can affect results. A clean report does not establish that the environment is conflict-free.

## Data handling

The plugin reads active business rule definitions using the current XrmToolBox connection. Reports can include rule names, identifiers, fields and business logic. Keep them internal. Link copying writes the selected URL to the Windows clipboard. Reconnect and rescan before reviewing a different project.

## Build and test

On Windows install the .NET 8 SDK, .NET Framework 4.8 targeting pack and NuGet CLI. Run `./Pack.ps1` from PowerShell in the repository root. The script builds the solution, runs the test executable and packs the plugin. The optional XlsxWriter generator in assets/template.py rebuilds the embedded workbook. It is not required at runtime.

For a reproducible offline test run use `dotnet run --project Tests -c Release`. Three extra checks run only with a matching private local-fixture.json in the working directory. Do not commit environment exports.

## Support

[Report an issue](https://github.com/HakimMouchquelita/BusinessRuleConflictFinder/issues) with host and plugin versions, reproduction steps and expected behavior. Remove tenant URLs, identifiers, rule definitions and customer data before posting.

## License

[MIT](LICENSE.txt) © 2026 Hakim MOUCHQUELITA.
