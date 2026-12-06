# Recipe Management System: Part B

Target framework: .NET 10. Test framework: xUnit. Install the .NET 10 SDK to build and test.

Repository: https://github.com/hejiatao6666-hash/recipe-management-part-b-2026

This separate Part B repository starts from the completed Part A version, `part-a-final-en`, and retains its history, five required collections and 56 tests. All seven Part B API methods are implemented in `RecipeManager`.

## Requirements and Evidence

| Requirement | Implementation and test evidence |
| --- | --- |
| B1: Title search | LINQ partial title matching with `OrdinalIgnoreCase`; case variations, partial text, no match and empty catalogue tests. |
| B2: Ingredient search | LINQ over original ingredient strings using `Any`; multiple matching ingredients return each recipe once. |
| B3: Protein report | LINQ filtering, descending ordering and count limit; missing nutrition/protein, zero protein, tied values and non-positive counts tested. |
| B4: Saved recipes | Private `HashSet<int>` supports add, remove, membership and ID retrieval; missing IDs and duplicates are rejected. Rationale and costs are in `Design.md`. |
| B5: Integration | An `IRecipeManager` workflow combines both searches, the report, saved add/remove and Part A shopping, plan/history and instructions. All Part A tests remain passing. |

Null, empty and whitespace-only search queries return all recipes. Other search text is used as provided. Search results do not promise an order. Protein results are ordered by descending protein; ties require no additional order. Saved ID order is unspecified. Behaviour after catalogue deletion of a saved ID is outside the specification's scope.

## Project Structure

- `RecipeManagement.Application`: the supplied console menu; references Core.
- `RecipeManagement.Core`: supplied models, JSON loader and interface, with the Part A and Part B `RecipeManager` implementation.
- `RecipeManagement.Tests/RecipeManagerTests.cs`: the 56 retained Part A tests.
- `RecipeManagement.Tests/RecipeManagerPartBTests.cs`: 39 Part B tests using small, self-contained recipe fixtures.
- `data/recipes.json`: the supplied dataset of 670 recipes.
- `Design.md`: the required collection choice, integration and basic complexity explanations.
- `Repository_Link/GitHub_Repository.txt`: repository, commit history and final version links.

Application and Tests reference Core. Core references neither Application nor Tests. The supplied API, models, loader and menu are unchanged.

## Build, Test and Run

From the repository root:

```powershell
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

All 95 test cases pass: 56 retained Part A cases and 39 Part B cases. No tests are skipped. The build completes with zero warnings and errors.

The supplied interactive console was also checked with all 670 recipes: both searches, the top-three protein report, saved add/list/remove and membership checks completed successfully. The report was compared with an independent ordering of the JSON protein values.

If Windows selects a runtime without an SDK while the SDK is installed in the user directory, use `& "$env:USERPROFILE\.dotnet\dotnet.exe"` in place of `dotnet`. In a restricted local terminal, test-host parent-process monitoring may fail with access denied. The temporary command below handles that local environment issue and still runs every test:

```powershell
dotnet test -p:_MSTestEnableParentProcessQuery=false
```

## Console Demonstration

Run the supplied menu in an interactive terminal. It loads the supplied dataset. A short Part B demonstration is:

1. Select `15` and enter `chicken` to search titles.
2. Select `16` and enter `rice` to search original ingredients.
3. Select `17` and request `3` recipes to display the protein report.
4. Select `18` and enter a recipe ID shown by a search or the report.
5. Select `21` with the same ID to check membership, then `20` to list saved recipes.
6. Select `19` with that ID to remove it and `21` to check that it is no longer saved.
7. Select `0` to exit. Press Enter at each pause between menu operations.

## Submission and Development History

The final Part B version is identified by tag `part-b-final-en`. The submission ZIP includes the hidden `.git` directory, source, project files, tests, data, README, Design and repository links. It excludes `bin`, `obj`, test output and IDE temporary files.

```powershell
git log --date=iso-strict --format="%h %ad %s"
git log part-a-final-en..part-b-final-en --oneline
git show part-b-final-en --stat
```

Part B was implemented and pushed in checkpoints on 6 December 2026: baseline verification, searches, protein report, saved recipes and integration, then final documentation and verification. The inherited November commits belong to Part A. No earlier Part B activity is claimed. Final acceptance of the development evidence is determined by the teaching team.

## AI Acknowledgement

OpenAI Codex assisted with interpreting requirements, implementing Part B methods, writing tests, checking results and preparing documentation. This submission includes AI-assisted material. The student reported instructor permission for this assistance; the written specification states a restriction, so the student should retain that permission for the teaching team. This statement does not claim that the submitted implementation or documentation was independently written without AI.

