namespace NutritionApp.Models;

public enum MealCategory
{
    PetitDejeuner,
    Dejeuner,
    Diner,
    Dessert
}

public enum CuisineType
{
    Tunisienne,
    Française,
    Italienne,
    Méditerranéenne,
    Orientale,
    Internationale
}

public class RecipeIngredient
{
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public double Quantity { get; set; }
}

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Servings { get; set; } = 4;
    public MealCategory Category { get; set; }
    public CuisineType CuisineType { get; set; }
    public List<RecipeIngredient> Ingredients { get; set; } = new();

    public double TotalCalories =>
        Ingredients.Sum(ri => ri.Quantity * (ri.Ingredient?.CaloriesPerUnit ?? 0));

    public double CaloriesPerServing =>
        Servings > 0 ? TotalCalories / Servings : 0;
}
