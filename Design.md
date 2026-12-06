# Part B Design

## 1. Saved recipe collection

The saved/favourite feature uses a private `HashSet<int>` named `_savedRecipes`. `AddSavedRecipe` checks the recipe dictionary before calling `Add`, which rejects duplicate IDs. `Remove` and `Contains` directly implement removal and membership checks. Expected membership/removal costs are O(1); insertion is expected amortized O(1). A `List<int>` would need a linear membership scan, while a sorted collection would maintain an unnecessary order. The set stores IDs rather than duplicating recipes. `GetSavedRecipes` returns a read-only list copy with unspecified order. Behaviour after catalogue deletion of a saved ID is outside scope.

## 2. Integration

The seven Part B methods extend `RecipeManager` and its existing recipe dictionary. Searches use LINQ `Where`, case-insensitive original-text matching and ingredient `Any` to return each recipe once. The protein report filters missing nutrition/protein values, then uses `OrderByDescending` and `Take`. Searches and reports return materialized read-only lists. The supplied models, loader, interface and menu remain unchanged. The integrated xUnit test searches, reports, saves a result, uses the Part A shopping list, plan/history and instruction queue, then removes the saved ID. All 56 retained Part A tests pass.

## 3. Basic complexity

Let n count catalogue recipes, p count planned recipes and s count saved IDs.

| Operation | Structure | Expected time | Reason |
| --- | --- | --- | --- |
| Look up a recipe by ID | `Dictionary<int, Recipe>` | Average O(1) | `TryGetValue` uses the ID hash to find the entry. |
| Traverse the cooking plan | `LinkedList<int>` | O(p) | Each planned ID is visited once when copying the plan. |
| Complete the next instruction | `Queue<string>` | O(1) | `TryDequeue` removes the front item without shifting the remaining items. |
| LINQ title/ingredient search | Recipe dictionary values | O(n) | Each recipe may be checked; `Any` stops at the first matching ingredient for that recipe. |
| Check whether a recipe is saved | `HashSet<int>` | Average O(1) | `Contains` uses the ID hash to locate a matching set entry. |
| Add a saved recipe | Dictionary and `HashSet<int>` | Expected amortized O(1) | One dictionary membership check and one set insertion; resizing is occasional. |
| Remove a saved recipe | `HashSet<int>` | Average O(1) | `Remove` locates the ID by its hash. |
| Return saved IDs | `HashSet<int>` and list copy | O(s) | Each saved ID is copied to the returned read-only list. |
| Highest-protein report | LINQ over dictionary values | O(n log n) upper bound | Filtering is linear; sorting eligible recipes dominates the general bound before limiting the result. |

Search O(n) assumes bounded text per recipe; otherwise cost also depends on text examined. Hash costs are expected: collisions or set resizing can make individual operations linear. The report returns an empty result for non-positive counts and excludes missing values, including a null nutrition object; zero protein remains valid.

