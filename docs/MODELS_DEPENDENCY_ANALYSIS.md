# Models Dependency Analysis

## Scope

`Models/Models.cs` defines five mutable public POCO DTOs in the `GBE_Fork_Manager.Models` namespace. This analysis inventories current C# consumers and Git churn. It does not split files or change public model schemas.

## DTOs and Consumers

| Type | Fields and consumers | Cross-module reach |
|---|---|---|
| `GameInfo` | `GameConfigurationForm` assigns game name, App ID, DLL path, directory, architecture, and detection confidence; dialogs and labels read selected values. `GeneratorForm` reads name/App ID; `GenerationOrchestrator` accepts a `GameInfo`; `ApplyChangesForm` reads directory/DLL path and can update the selected target DLL and directory. | Broadest workflow DTO: configuration, detection, generation, and file operations. `AppId` and `Directory` are particularly consequential. `DetectionConfidence` is assigned but has no current reader; `Confirmed` is unused. |
| `SteamDbResult` | `SteamDbSearchService` constructs results from Steam API data. `SteamDbSearchDialog` stores/displays results and selected items. `GameConfigurationForm` maps selected name/App ID into `GameInfo`. | Search service + dialog + configuration flow. `ImageUrl` is consumed for presentation; `Name` and `AppId` cross into game state. |
| `OperationHistory` | `GenerationOrchestrator` creates entries. `HistoryService` exposes no-op list methods. `HistoryForm` displays entries and uses output directory/log for actions. | Generation-to-history UI handoff; persistence is not implemented. |
| `AppSettings` | `SettingsService` returns defaults and accepts save calls. `SettingsForm` reads/edits theme, generator path, close confirmation, and validation preference; it also resets settings. `AppState` holds the settings instance. | Settings UI and global state. `GeneratorPath` is separately copied into `AppState.GeneratorPath`. `OutputDirectory`, `LastGameDirectory`, and `LastGeneratorDirectory` currently have no C# consumers. |
| `GenerationResult` | `GenerationOrchestrator` creates results; `GeneratorForm` reads status, exit code, and output directory. | Narrow service-to-form contract. Status values currently include `MissingAppId`, `MissingGenerator`, `Success`, and `Failed`. |

`GameInfo.Confirmed` and the settings fields listed as unused above are schema members without current source consumers; removing them would still be a public-contract change and is not recommended without evidence about external/persisted consumers.

## Frequently Modified Types and Git Evidence

- `git log --all --oneline --follow -- Models/Models.cs` returns three reachable history entries: the initial model-file introduction and two equivalent refactor-branch commits. The two refactor commits each add one line for `GenerationResult`; the original file introduced the other DTO declarations.
- This is evidence of low model-file activity and one type addition, not repeated changes to existing DTO fields.
- The Git contention report records three path touches across reachable refs; merge/ref history means that is not a count of independent schema redesigns.
- `GameInfo` is the most workflow-wide type by consumer and field role; `AppSettings.GeneratorPath` has a second global copy in `AppState`. These are dependency observations, not a claim that every property changes frequently.

## Serialization and Persistence Dependencies

- There is no current serializer/deserializer for these DTOs and no JSON serialization attributes in `Models/Models.cs`.
- `SettingsService.Load()` returns a fresh default object and `Save()` is a no-op. `HistoryService.Load()` returns an empty list and its write/clear methods are no-ops.
- `SteamDbSearchService` uses `JsonDocument` to parse remote Steam responses, then explicitly maps selected response fields into `SteamDbResult`. This is remote API parsing, not local DTO persistence.
- Consequently, no current local serialized schema needs migration. Future persistence would make property names, defaults, and nullability part of a durable schema and should include versioning/round-trip tests before model changes.

## Widespread Field Dependencies

- `GameInfo.AppId`: entered/detected in configuration; passed to generator execution; used in output-path/history construction; copied into history and SteamDB result mappings.
- `GameInfo.GameName`: edited/selected in configuration and copied to generation history/display.
- `GameInfo.DllPath` and `Directory`: set during DLL selection, updated for target selection, and consumed by Apply Changes operations.
- `AppSettings.GeneratorPath`: edited in Settings, copied to `AppState.GeneratorPath`, then read by generation and Apply Changes. Reset can leave the global copy stale.
- `OperationHistory.OutputDirectory` and `Log`: produced by generation and consumed by History UI actions/details.
- `SteamDbResult.Name`/`AppId`: selected by the dialog and mapped into `GameInfo`; `ImageUrl` remains primarily a presentation dependency.

## Potential File Grouping

The types belong to distinct concepts and could be grouped as `GameInfo.cs`, `SteamDbResult.cs`, `OperationHistory.cs`, `AppSettings.cs`, and `GenerationResult.cs` while retaining the same namespace and public names. Current evidence does not show enough contention to justify that split: the file has only one established schema addition, and file separation alone would not remove consumer coupling. Keep the current file until a concrete ownership or schema-change need exists.

## Schema Risks and Recommendation

- All DTOs are public and mutable. Renaming/removing a property or changing its type/default can affect several modules even where the type has a modest number of consumers.
- `GameInfo` and `AppSettings` have the largest integration impact; coordinate changes with their form and service consumers. `GenerationResult` is comparatively narrow.
- If settings/history persistence is implemented, first define storage format, null/default semantics, and migration tests. Do not silently treat the current in-memory DTOs as a stable persisted contract.
- Preserve existing names, namespace, defaults, and mutability until an approved change has consumer evidence and tests. No model split or schema change is made by this remediation.
