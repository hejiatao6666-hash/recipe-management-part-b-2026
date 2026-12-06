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
