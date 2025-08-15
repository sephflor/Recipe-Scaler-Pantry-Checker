using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_36
{
    internal class Ingredient
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }

        public Ingredient(string name, decimal quantity, string unit)
        {
            Name = name;
            Quantity = quantity;
            Unit = unit;
        }

        public Ingredient Scale(decimal factor)
        {
            return new Ingredient(Name, Quantity * factor, Unit);
        }
        static void Main(string[] args)
        {
            List<Ingredient> ingredients = new List<Ingredient>
        {
            new Ingredient("Flour", 2, "cups"),
            new Ingredient("Sugar", 1, "cups"),
            new Ingredient("Eggs", 3, "pieces")
        };

            decimal targetServings = 6;
            decimal baseServings = 4;
            decimal scalingFactor = targetServings / baseServings;

            List<Ingredient> shoppingList = new List<Ingredient>();

            foreach (var ingredient in ingredients)
            {
                var scaledIngredient = ingredient.Scale(scalingFactor);
                Console.WriteLine($"Scaled {ingredient.Name}: {scaledIngredient.Quantity} {scaledIngredient.Unit}");
            }

        }

    }
}