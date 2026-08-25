using System.Collections.Generic;

namespace BlazingPizza
{
    public class OrderState
    {
        public bool ShowingConfigureDialog { get; private set; }
        public Pizza ConfiguringPizza { get; private set; }
        public Order Order { get; private set; } = new Order();

        // -1 when adding a new pizza; otherwise the index in Order.Pizzas being edited
        private int editingIndex = -1;

        public void ShowConfigurePizzaDialog(PizzaSpecial special)
        {
            editingIndex = -1;
            ConfiguringPizza = new Pizza()
            {
                Special = special,
                SpecialId = special.Id,
                Size = Pizza.DefaultSize,
                Toppings = new List<PizzaTopping>(),
            };

            ShowingConfigureDialog = true;
        }

        public void ShowEditConfiguredPizzaDialog(Pizza pizza)
        {
            editingIndex = Order.Pizzas.IndexOf(pizza);
            if (editingIndex < 0)
            {
                // Fall back to showing add dialog for the pizza's special
                ShowConfigurePizzaDialog(pizza.Special);
                return;
            }

            // Clone so changes don't affect the cart until confirmed
            ConfiguringPizza = new Pizza()
            {
                Special = pizza.Special,
                SpecialId = pizza.SpecialId,
                Size = pizza.Size,
                Toppings = new List<PizzaTopping>(pizza.Toppings),
            };

            ShowingConfigureDialog = true;
        }

        public void CancelConfigurePizzaDialog()
        {
            ConfiguringPizza = null;
            editingIndex = -1;

            ShowingConfigureDialog = false;
        }

        public void ConfirmConfigurePizzaDialog()
        {
            if (editingIndex >= 0 && editingIndex < Order.Pizzas.Count)
            {
                // Replace the existing configured pizza to avoid duplicates
                Order.Pizzas[editingIndex] = ConfiguringPizza;
            }
            else
            {
                Order.Pizzas.Add(ConfiguringPizza);
            }

            ConfiguringPizza = null;
            editingIndex = -1;
            ShowingConfigureDialog = false;
        }

        public void RemoveConfiguredPizza(Pizza pizza)
        {
            Order.Pizzas.Remove(pizza);
        }
        
        public void ResetOrder()
        {
            Order = new Order();
        }
    }
}
