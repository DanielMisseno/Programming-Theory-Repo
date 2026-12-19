using Consumables;

namespace LivingThings
{
    public abstract class Mammal : Animal
    {
        protected override bool TryDrink(Drink drink)
        {
            return base.TryDrink(drink) || drink.GetType() == typeof(Milk);
        }
    }
}
