using Consumables;

namespace LivingThings
{
    public class Bird : Animal
    {
        public override string GetTalkText()
        {
            return "tweet tweet";
        }

        public override void Move()
        {
            Talk("I am not going to fly, and yes, I can speak.");
        }

        protected override bool TryFood(Food food)
        {
            return food.GetType() == typeof(Meat) || food.GetType() == typeof(Seed);
        }
    }
}
