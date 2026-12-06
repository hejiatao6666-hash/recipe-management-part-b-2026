using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class RecipeManagerPartBTests
{
    [Theory]
    [InlineData("apple")]
    [InlineData("APPLE")]
    [InlineData("ApPlE")]
    public void SearchByTitle_MatchesCaseInsensitively(string searchText)
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByTitle(searchText);

        Assert.Equal(new[] { 10, 30 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void SearchByTitle_MatchesPartOfTitle()
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByTitle("rice b"));

        Assert.Same(manager.FindRecipe(20), match);
    }

    [Fact]
    public void SearchByTitle_DoesNotSearchIngredients()
    {
        Assert.Empty(CreateManager().SearchByTitle("milk"));
    }

    [Fact]
    public void SearchByTitle_ReturnsEmptyForNoMatch()
    {
        Assert.Empty(CreateManager().SearchByTitle("not present"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SearchByTitle_BlankQueryReturnsAllRecipes(string? searchText)
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByTitle(searchText!);

        Assert.Equal(new[] { 10, 20, 30, 40, 50 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Theory]
    [InlineData("chicken")]
    [InlineData("CHICKEN")]
    [InlineData("ChIcKeN")]
    public void SearchByIngredient_MatchesCaseInsensitively(string searchText)
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByIngredient(searchText));

        Assert.Same(manager.FindRecipe(20), match);
    }

    [Fact]
    public void SearchByIngredient_MatchesOriginalStringsAndReturnsEachRecipeOnce()
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByIngredient("apple");

        Assert.Equal(new[] { 10, 30 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
        Assert.Equal(10, Assert.Single(manager.SearchByIngredient("TBSP APPLE")).Id);
        Assert.Equal(new[] { "1 apple", "200 ml milk", "1 tbsp apple juice" },
            manager.FindRecipe(10)!.Ingredients);
    }

    [Fact]
    public void SearchByIngredient_DoesNotSearchTitles()
    {
        Assert.Empty(CreateManager().SearchByIngredient("breakfast"));
    }

    [Fact]
    public void SearchByIngredient_ReturnsEmptyForNoMatch()
    {
        Assert.Empty(CreateManager().SearchByIngredient("not present"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SearchByIngredient_BlankQueryReturnsAllRecipes(string? searchText)
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByIngredient(searchText!);

        Assert.Equal(new[] { 10, 20, 30, 40, 50 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void Searches_HandleEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.SearchByTitle("apple"));
        Assert.Empty(manager.SearchByIngredient("apple"));
        Assert.Empty(manager.SearchByTitle(string.Empty));
        Assert.Empty(manager.SearchByIngredient(string.Empty));
    }

    [Fact]
    public void Searches_ReflectCatalogueChanges()
    {
        IRecipeManager manager = CreateManager();
        var recipe = new Recipe
        {
            Id = 60,
            Title = "Peach dessert",
            Ingredients = new() { "2 peaches" }
        };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.SearchByTitle("peach")));
        Assert.Same(recipe, Assert.Single(manager.SearchByIngredient("peach")));
        Assert.True(manager.RemoveRecipe(60));
        Assert.Empty(manager.SearchByTitle("peach"));
        Assert.Empty(manager.SearchByIngredient("peach"));
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsRequestedNumberInDescendingOrder()
    {
        IRecipeManager manager = CreateManager();

        var report = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 20, 10 }, report.Select(recipe => recipe.Id));
        Assert.Equal(new double?[] { 42, 12.5 }, report.Select(recipe => recipe.Nutrition!.ProteinG));
        Assert.Same(manager.FindRecipe(20), report[0]);
        Assert.Equal(5, manager.RecipeCount);
    }

    [Fact]
    public void GetHighestProteinRecipes_ExcludesMissingDataAndIncludesZeroProtein()
    {
        IRecipeManager manager = CreateManager();

        var report = manager.GetHighestProteinRecipes(int.MaxValue);

        Assert.Equal(new[] { 20, 10, 30 }, report.Select(recipe => recipe.Id));
        Assert.Equal(0.0, report[2].Nutrition!.ProteinG);
        Assert.DoesNotContain(report, recipe => recipe.Id == 40 || recipe.Id == 50);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void GetHighestProteinRecipes_NonPositiveCountReturnsEmpty(int count)
    {
        Assert.Empty(CreateManager().GetHighestProteinRecipes(count));
    }

    [Fact]
    public void GetHighestProteinRecipes_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    [Fact]
    public void GetHighestProteinRecipes_HandlesCatalogueWithNoProteinValues()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 10, Title = "No nutrition", Nutrition = null },
            new Recipe { Id = 20, Title = "No protein", Nutrition = new NutritionInfo() }
        });

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    [Fact]
    public void GetHighestProteinRecipes_KeepsDistinctRecipesWithEqualProtein()
    {
        IRecipeManager manager = CreateManager();
        manager.AddRecipe(new Recipe
        {
            Id = 60,
            Title = "Another high-protein recipe",
            Nutrition = new NutritionInfo { ProteinG = 42 }
        });

        var report = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 20, 60 }, report.Select(recipe => recipe.Id).OrderBy(id => id));
        Assert.All(report, recipe => Assert.Equal(42.0, recipe.Nutrition!.ProteinG));
    }

    [Fact]
    public void GetHighestProteinRecipes_ReflectsCatalogueChanges()
    {
        IRecipeManager manager = CreateManager();
        var recipe = new Recipe
        {
            Id = 60,
            Title = "New high-protein recipe",
            Nutrition = new NutritionInfo { ProteinG = 60 }
        };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.GetHighestProteinRecipes(1)));
        Assert.True(manager.RemoveRecipe(60));
        Assert.Equal(20, Assert.Single(manager.GetHighestProteinRecipes(1)).Id);
    }

    [Fact]
    public void GetSavedRecipes_IsInitiallyEmpty()
    {
        IRecipeManager manager = CreateManager();

        Assert.Empty(manager.GetSavedRecipes());
        Assert.False(manager.IsRecipeSaved(10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void AddSavedRecipe_RejectsMissingIds(int recipeId)
    {
        IRecipeManager manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(recipeId));
        Assert.False(manager.IsRecipeSaved(recipeId));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_StoresExistingIdAndPreventsDuplicates()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.False(manager.AddSavedRecipe(10));
        Assert.Equal(10, Assert.Single(manager.GetSavedRecipes()));
        Assert.Equal(5, manager.RecipeCount);
    }

    [Fact]
    public void GetSavedRecipes_ReturnsAllDistinctSavedIds()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(30));
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));
        Assert.False(manager.AddSavedRecipe(10));

        Assert.Equal(new[] { 10, 20, 30 }, manager.GetSavedRecipes().OrderBy(id => id));
        Assert.False(manager.IsRecipeSaved(40));
    }

    [Fact]
    public void RemoveSavedRecipe_RemovesMembershipAndAllowsSavingAgain()
    {
        IRecipeManager manager = CreateManager();
        manager.AddSavedRecipe(10);

        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.IsRecipeSaved(10));
        Assert.Empty(manager.GetSavedRecipes());
        Assert.False(manager.RemoveSavedRecipe(10));
        Assert.NotNull(manager.FindRecipe(10));
        Assert.True(manager.AddSavedRecipe(10));
        Assert.Equal(10, Assert.Single(manager.GetSavedRecipes()));
    }

    [Fact]
    public void RemoveSavedRecipe_UnsavedOrMissingIdLeavesOtherSavedRecipesUnchanged()
    {
        IRecipeManager manager = CreateManager();
        manager.AddSavedRecipe(10);

        Assert.False(manager.RemoveSavedRecipe(20));
        Assert.False(manager.RemoveSavedRecipe(999));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.Equal(10, Assert.Single(manager.GetSavedRecipes()));
    }

    [Fact]
    public void SavedRecipes_AreIndependentBetweenManagers()
    {
        IRecipeManager firstManager = CreateManager();
        IRecipeManager secondManager = CreateManager();

        Assert.True(firstManager.AddSavedRecipe(10));

        Assert.True(firstManager.IsRecipeSaved(10));
        Assert.False(secondManager.IsRecipeSaved(10));
        Assert.Empty(secondManager.GetSavedRecipes());
    }

    [Fact]
    public void PartBWorkflow_CombinesSearchReportSavedRecipesAndPartAOperations()
    {
        IRecipeManager manager = CreateManager();
        Recipe recipe = Assert.Single(manager.SearchByIngredient("CHICKEN"));

        Assert.Equal(20, recipe.Id);
        Assert.Same(manager.FindRecipe(20), recipe);
        Assert.Same(recipe, Assert.Single(manager.GetHighestProteinRecipes(1)));
        Assert.Same(recipe, Assert.Single(manager.SearchByTitle("rice bowl")));
        Assert.True(manager.AddSavedRecipe(recipe.Id));
        Assert.True(manager.IsRecipeSaved(20));
        Assert.Equal(20, Assert.Single(manager.GetSavedRecipes()));

        Assert.Equal(2, manager.AddIngredientsToShoppingList(20));
        Assert.Equal(new[] { "200 g chicken", "1 cup rice" }, manager.GetShoppingList());
        Assert.True(manager.AddRecipeToCookingPlan(20));
        Assert.True(manager.RemoveRecipeFromCookingPlan(20));
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.True(manager.StartCooking(20));
        Assert.Equal("Cook rice", manager.PeekNextInstruction());
        Assert.Equal("Cook rice", manager.CompleteNextInstruction());
        Assert.Equal("Add chicken", manager.CompleteNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());

        Assert.True(manager.RemoveSavedRecipe(20));
        Assert.False(manager.IsRecipeSaved(20));
        Assert.Empty(manager.GetSavedRecipes());
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Equal(0, manager.PendingInstructionCount);
        Assert.Equal(5, manager.RecipeCount);
    }

    private static IRecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Apple and Oat Breakfast",
                Ingredients = new() { "1 apple", "200 ml milk", "1 tbsp apple juice" },
                Instructions = new() { "Mix ingredients", "Cook and serve" },
                Nutrition = new NutritionInfo { ProteinG = 12.5 }
            },
            new Recipe
            {
                Id = 20,
                Title = "CHICKEN Rice Bowl",
                Ingredients = new() { "200 g chicken", "1 cup rice" },
                Instructions = new() { "Cook rice", "Add chicken" },
                Nutrition = new NutritionInfo { ProteinG = 42 }
            },
            new Recipe
            {
                Id = 30,
                Title = "Apple Salad",
                Ingredients = new() { "1 apple", "2 tbsp yoghurt" },
                Instructions = new() { "Slice and toss" },
                Nutrition = new NutritionInfo { ProteinG = 0 }
            },
            new Recipe
            {
                Id = 40,
                Title = "Vegetable Soup",
                Ingredients = new() { "2 carrots", "500 ml water" },
                Instructions = new() { "Simmer" },
                Nutrition = null
            },
            new Recipe
            {
                Id = 50,
                Title = "Bread Roll",
                Instructions = new() { "Bake" },
                Nutrition = new NutritionInfo { ProteinG = null }
            }
        });
    }
}
