namespace NutritionApp.Models;

public class Ingredient
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public double CaloriesPerUnit { get; set; }
    public string Unit { get; set; } = "g"; // g, ml, pièce, cuillère...
}
