using Consumables;

namespace LivingThings
{
    public abstract class Mammal : Animal
    {
        // POLYMORPHISM
        protected override bool TryDrink(Drink drink)
        {
            return base.TryDrink(drink) || drink.GetType() == typeof(Milk);
        }
    }
}
