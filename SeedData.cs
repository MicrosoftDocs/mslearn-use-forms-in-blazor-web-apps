namespace BlazingPizza
{
    public static class SeedData
    {
        public static void Initialize(PizzaStoreContext db)
        {
            var specials = new PizzaSpecial[]
            {
                new PizzaSpecial()
                {
                    Name = "Basic Cheese Pizza",
                    Description = "It's cheesy and delicious. Why wouldn't you want one?",
                    BasePrice = 9.99m,
                    ImageUrl = "img/pizzas/cheese.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 2,
                    Name = "The Baconatorizor",
                    Description = "It has EVERY kind of bacon",
                    BasePrice = 11.99m,
                    ImageUrl = "img/pizzas/bacon.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 3,
                    Name = "Classic pepperoni",
                    Description = "It's the pizza you grew up with, but Blazing hot!",
                    BasePrice = 10.50m,
                    ImageUrl = "img/pizzas/pepperoni.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 4,
                    Name = "Buffalo chicken",
                    Description = "Spicy chicken, hot sauce and bleu cheese, guaranteed to warm you up",
                    BasePrice = 12.75m,
                    ImageUrl = "img/pizzas/meaty.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 5,
                    Name = "Mushroom Lovers",
                    Description = "It has mushrooms. Isn't that obvious?",
                    BasePrice = 11.00m,
                    ImageUrl = "img/pizzas/mushroom.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 7,
                    Name = "Veggie Delight",
                    Description = "It's like salad, but on a pizza",
                    BasePrice = 11.50m,
                    ImageUrl = "img/pizzas/salad.jpg",
                },
                new PizzaSpecial()
                {
                    Id = 8,
                    Name = "Margherita",
                    Description = "Traditional Italian pizza with tomatoes and basil",
                    BasePrice = 9.99m,
                    ImageUrl = "img/pizzas/margherita.jpg",
                },
            };
            db.Specials.AddRange(specials);

            var toppings = new Topping[]
            {
                new Topping { Id = 1, Name = "Pepperoni", Price = 0.99m },
                new Topping { Id = 2, Name = "Mushrooms", Price = 0.50m },
                new Topping { Id = 3, Name = "Onions", Price = 0.35m },
                new Topping { Id = 4, Name = "Sausage", Price = 1.10m },
                new Topping { Id = 5, Name = "Bacon", Price = 1.25m },
                new Topping { Id = 6, Name = "Extra cheese", Price = 0.75m },
                new Topping { Id = 7, Name = "Black olives", Price = 0.60m },
                new Topping { Id = 8, Name = "Green peppers", Price = 0.45m },
                new Topping { Id = 9, Name = "Pineapple", Price = 0.90m },
                new Topping { Id = 10, Name = "Spinach", Price = 0.55m },
            };

            db.Toppings.AddRange(toppings);
            db.SaveChanges();
        }
    }
}
