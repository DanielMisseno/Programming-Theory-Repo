using Consumables;
using UnityEngine;

namespace LivingThings
{
    public class Dog : Mammal
    {
        // ENCAPSULATION
        private static readonly int IsMoving = Animator.StringToHash("isMoving");
        // ENCAPSULATION
        private Animator _animator;

        // POLYMORPHISM
        public override string GetTalkText()
        {
            // INHERITANCE
            return Feeling == Feelings.Angry ? "grrr": "woof woof";
        }

        // POLYMORPHISM
        protected override bool TryFood(Food food)
        {
            return food.GetType() == typeof(Bone) || food.GetType() == typeof(Meat);
        }

        private void HandleStartMoving()
        {
            _animator.SetBool(IsMoving, true);
        }

        private void HandleStopMoving()
        {
            _animator.SetBool(IsMoving, false);
        }

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponent<Animator>();
        }

        protected void OnEnable()
        {
            OnStartMoving += HandleStartMoving;
            OnStopMoving += HandleStopMoving;
        }

        protected void OnDisable()
        {
            OnStartMoving -= HandleStartMoving;
            OnStopMoving -= HandleStopMoving;
        }
    }
}
