using System;
using System.Collections;
using Consumables;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LivingThings
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract partial class Animal : Thing
    {
        private bool _isMoving;
        private Feelings _feeling = Feelings.Happy;

        protected Feelings Feeling
        {
            get => _feeling;
            private set
            {
                _feeling = value;
                OnFeelingChange?.Invoke();
            }
        }

        protected Rigidbody RigidBody;

        public string FeelingText => FeelingTexts[Feeling];

        public event Action OnFeelingChange;
        public event Action OnStartMoving;
        public event Action OnStopMoving;

        public void Talk()
        {
            Talk(GetTalkText());
        }

        // ABSTRACTION
        // POLYMORPHISM
        protected void Talk(string message)
        {
            var textObject = new GameObject("Text", typeof(TextMesh))
            {
                transform =
                {
                    position = new  Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z),
                }
            };
            var textComponent = textObject.GetComponent<TextMesh>();
            textComponent.anchor = TextAnchor.LowerCenter;
            textComponent.transform.localScale = new Vector3(0.125f, 0.125f, 1f);
            textComponent.text = message;
            textComponent.color = Color.indigo;
            Destroy(textObject, 1.5f);
        }

        public virtual string GetTalkText()
        {
            return "...";
        }

        // ABSTRACTION
        public virtual void Feed(Food food)
        {
            if (food) Feeling = TryFood(food) ? Feelings.Happy : Feelings.Hungry;
        }

        // ABSTRACTION
        public virtual void Drink(Drink drink)
        {
            if (drink) Feeling = TryDrink(drink) ? Feelings.Happy : Feelings.Thirsty;
        }

        // ABSTRACTION
        public virtual void Move()
        {
            if (!_isMoving && RigidBody.linearVelocity == Vector3.zero)
            {
                StartCoroutine(KeepMoving());
            }
        }

        // ABSTRACTION
        private IEnumerator KeepMoving()
        {
            _isMoving  = true;

            var distance = 3.0f;
            var destination = transform.position + Vector3.back * distance;
            var time = 0.0f;

            OnStartMoving?.Invoke();

            while (transform.position - destination != Vector3.zero && time < 1.0f)
            {
                RigidBody.AddForce(transform.forward * 100, ForceMode.Force);
                yield return new WaitForSeconds(0.1f);
                time += 0.1f;
            }

            _isMoving  = false;

            OnStopMoving?.Invoke();
        }

        protected abstract bool TryFood(Food food);

        protected virtual bool TryDrink(Drink drink)
        {
            return drink.GetType() == typeof(Water);
        }

        protected virtual void Awake()
        {
            RigidBody = GetComponent<Rigidbody>();
        }
    }

    public abstract partial class Animal
    {
        public enum Feelings
        {
            Afraid,
            Angry,
            Happy,
            Hungry,
            Sad,
            Sleepy,
            Thirsty,
        }

        [AutoStaticsCleanup] public static readonly ReadOnlyDictionary<Feelings, string> FeelingTexts = new(
            new Dictionary<Feelings, string>
            {
                { Feelings.Afraid, "Afraid" },
                { Feelings.Angry, "Angry" },
                { Feelings.Happy, "Happy" },
                { Feelings.Hungry, "Hungry" },
                { Feelings.Sad, "Sad" },
                { Feelings.Sleepy, "Sleepy" },
                { Feelings.Thirsty, "Thirsty" },
            }
        );
    }
}
