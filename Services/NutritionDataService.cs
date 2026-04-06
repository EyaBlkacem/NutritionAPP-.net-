using NutritionApp.Models;

namespace NutritionApp.Services;

public class NutritionDataService
{
    public List<Ingredient> Ingredients { get; private set; } = new();
    public List<Recipe> Recipes { get; private set; } = new();

    public NutritionDataService()
    {
        SeedData();
    }

    private void SeedData()
    {
        // --- Ingrédients ---
        var oeuf       = new Ingredient { Name = "Œuf",          CaloriesPerUnit = 78,   Unit = "pièce" };
        var farine     = new Ingredient { Name = "Farine",        CaloriesPerUnit = 3.64, Unit = "g" };
        var lait       = new Ingredient { Name = "Lait",          CaloriesPerUnit = 0.61, Unit = "ml" };
        var beurre     = new Ingredient { Name = "Beurre",        CaloriesPerUnit = 7.17, Unit = "g" };
        var sucre      = new Ingredient { Name = "Sucre",         CaloriesPerUnit = 3.87, Unit = "g" };
        var huileOlive = new Ingredient { Name = "Huile d'olive", CaloriesPerUnit = 8.84, Unit = "ml" };
        var tomate     = new Ingredient { Name = "Tomate",        CaloriesPerUnit = 0.18, Unit = "g" };
        var pate       = new Ingredient { Name = "Pâtes",         CaloriesPerUnit = 3.71, Unit = "g" };
        var poulet     = new Ingredient { Name = "Poulet",        CaloriesPerUnit = 1.65, Unit = "g" };
        var riz        = new Ingredient { Name = "Riz",           CaloriesPerUnit = 3.50, Unit = "g" };
        var merguez    = new Ingredient { Name = "Merguez",       CaloriesPerUnit = 2.70, Unit = "g" };
        var harissa    = new Ingredient { Name = "Harissa",       CaloriesPerUnit = 0.50, Unit = "g" };
        var pain       = new Ingredient { Name = "Pain",          CaloriesPerUnit = 2.65, Unit = "g" };
        var fromage    = new Ingredient { Name = "Fromage",       CaloriesPerUnit = 4.02, Unit = "g" };
        var chocolat   = new Ingredient { Name = "Chocolat noir", CaloriesPerUnit = 5.46, Unit = "g" };
        var amande     = new Ingredient { Name = "Amande",        CaloriesPerUnit = 5.79, Unit = "g" };
        var miel       = new Ingredient { Name = "Miel",          CaloriesPerUnit = 3.04, Unit = "g" };

        Ingredients.AddRange(new[] { oeuf, farine, lait, beurre, sucre, huileOlive, tomate,
            pate, poulet, riz, merguez, harissa, pain, fromage, chocolat, amande, miel });

        // --- Recettes ---
        var crêpes = new Recipe
        {
            Name = "Crêpes au beurre", Description = "Crêpes légères et dorées, idéales pour le petit-déjeuner.",
            Servings = 4, Category = MealCategory.PetitDejeuner, CuisineType = CuisineType.Française,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = farine,  IngredientId = farine.Id,  Quantity = 250 },
                new() { Ingredient = lait,    IngredientId = lait.Id,    Quantity = 500 },
                new() { Ingredient = oeuf,    IngredientId = oeuf.Id,    Quantity = 3   },
                new() { Ingredient = beurre,  IngredientId = beurre.Id,  Quantity = 30  },
                new() { Ingredient = sucre,   IngredientId = sucre.Id,   Quantity = 20  },
            }
        };

        var pastaTomate = new Recipe
        {
            Name = "Pâtes à la tomate", Description = "Pâtes fraîches nappées de sauce tomate maison.",
            Servings = 2, Category = MealCategory.Dejeuner, CuisineType = CuisineType.Italienne,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = pate,       IngredientId = pate.Id,       Quantity = 200 },
                new() { Ingredient = tomate,     IngredientId = tomate.Id,     Quantity = 300 },
                new() { Ingredient = huileOlive, IngredientId = huileOlive.Id, Quantity = 20  },
            }
        };

        var pouletRiz = new Recipe
        {
            Name = "Poulet au riz", Description = "Plat complet et nourrissant à base de poulet grillé et riz blanc.",
            Servings = 4, Category = MealCategory.Diner, CuisineType = CuisineType.Méditerranéenne,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = poulet,     IngredientId = poulet.Id,     Quantity = 500 },
                new() { Ingredient = riz,        IngredientId = riz.Id,        Quantity = 300 },
                new() { Ingredient = huileOlive, IngredientId = huileOlive.Id, Quantity = 30  },
                new() { Ingredient = tomate,     IngredientId = tomate.Id,     Quantity = 150 },
            }
        };

        var merguezHarissa = new Recipe
        {
            Name = "Merguez à la harissa", Description = "Saucisses épicées accompagnées de harissa et pain tunisien.",
            Servings = 2, Category = MealCategory.Dejeuner, CuisineType = CuisineType.Tunisienne,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = merguez, IngredientId = merguez.Id, Quantity = 200 },
                new() { Ingredient = harissa, IngredientId = harissa.Id, Quantity = 30  },
                new() { Ingredient = pain,    IngredientId = pain.Id,    Quantity = 100 },
            }
        };

        var moelleuxChocolat = new Recipe
        {
            Name = "Moelleux au chocolat", Description = "Dessert fondant et gourmand au chocolat noir.",
            Servings = 6, Category = MealCategory.Dessert, CuisineType = CuisineType.Française,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = chocolat, IngredientId = chocolat.Id, Quantity = 200 },
                new() { Ingredient = beurre,   IngredientId = beurre.Id,   Quantity = 100 },
                new() { Ingredient = sucre,    IngredientId = sucre.Id,    Quantity = 120 },
                new() { Ingredient = oeuf,     IngredientId = oeuf.Id,     Quantity = 4   },
                new() { Ingredient = farine,   IngredientId = farine.Id,   Quantity = 60  },
            }
        };

        var baklawa = new Recipe
        {
            Name = "Baklawa aux amandes", Description = "Pâtisserie orientale croustillante au miel et aux amandes.",
            Servings = 8, Category = MealCategory.Dessert, CuisineType = CuisineType.Tunisienne,
            Ingredients = new List<RecipeIngredient>
            {
                new() { Ingredient = amande, IngredientId = amande.Id, Quantity = 300 },
                new() { Ingredient = miel,   IngredientId = miel.Id,   Quantity = 150 },
                new() { Ingredient = beurre, IngredientId = beurre.Id, Quantity = 80  },
                new() { Ingredient = sucre,  IngredientId = sucre.Id,  Quantity = 100 },
            }
        };

        Recipes.AddRange(new[] { crêpes, pastaTomate, pouletRiz, merguezHarissa, moelleuxChocolat, baklawa });
    }

    // --- CRUD Ingredients ---
    public void AddIngredient(Ingredient ingredient) => Ingredients.Add(ingredient);
    public void UpdateIngredient(Ingredient ingredient)
    {
        var existing = Ingredients.FirstOrDefault(i => i.Id == ingredient.Id);
        if (existing != null) { existing.Name = ingredient.Name; existing.CaloriesPerUnit = ingredient.CaloriesPerUnit; existing.Unit = ingredient.Unit; }
    }
    public void DeleteIngredient(Guid id) => Ingredients.RemoveAll(i => i.Id == id);

    // --- CRUD Recipes ---
    public void AddRecipe(Recipe recipe) => Recipes.Add(recipe);
    public void UpdateRecipe(Recipe recipe)
    {
        var existing = Recipes.FirstOrDefault(r => r.Id == recipe.Id);
        if (existing != null)
        {
            existing.Name = recipe.Name; existing.Description = recipe.Description;
            existing.Servings = recipe.Servings; existing.Category = recipe.Category;
            existing.CuisineType = recipe.CuisineType; existing.Ingredients = recipe.Ingredients;
        }
    }
    public void DeleteRecipe(Guid id) => Recipes.RemoveAll(r => r.Id == id);

    // --- Analytics ---
    public Dictionary<MealCategory, int> GetRecipesByCategory() =>
        Recipes.GroupBy(r => r.Category).ToDictionary(g => g.Key, g => g.Count());

    public Dictionary<CuisineType, int> GetRecipesByCuisine() =>
        Recipes.GroupBy(r => r.CuisineType).ToDictionary(g => g.Key, g => g.Count());

    public Dictionary<CuisineType, double> GetAvgCaloriesByCuisine() =>
        Recipes.GroupBy(r => r.CuisineType)
               .ToDictionary(g => g.Key, g => g.Average(r => r.TotalCalories));
}
