using Consumables;

namespace LivingThings
{
    public class Bird : Animal
    {
        // POLYMORPHISM
        public override string GetTalkText()
        {
            return "tweet tweet";
        }

        // POLYMORPHISM
        public override void Move()
        {
            // INHERITANCE
            Talk("I am not going to fly, and yes, I can speak.");
        }

        // POLYMORPHISM
        protected override bool TryFood(Food food)
        {
            return food.GetType() == typeof(Meat) || food.GetType() == typeof(Seed);
        }
    }
}
