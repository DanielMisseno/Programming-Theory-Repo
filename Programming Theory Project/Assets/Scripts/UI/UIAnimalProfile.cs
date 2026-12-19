using Consumables;
using LivingThings;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIAnimalProfile : MonoBehaviour
    {
        [SerializeField] private Animal animal;
        [SerializeField] private Image image;
        [SerializeField] private Text nameText;
        [SerializeField] private Text feelingText;

        public void HandleMoveButtonClick()
        {
            if (animal) animal.Move();
        }

        public void HandleTalkButtonClick()
        {
            if (animal) animal.Talk();
        }

        public void HandleGiveMeat()
        {
            if (animal) animal.Feed(GetComponent<Meat>());
        }

        public void HandleGiveSeed()
        {
            if (animal) animal.Feed(GetComponent<Seed>());
        }

        public void HandleGiveBone()
        {
            if (animal) animal.Feed(GetComponent<Bone>());
        }

        public void HandleGiveMilk()
        {
            if (animal) animal.Drink(GetComponent<Milk>());
        }

        public void HandleGiveWater()
        {
            if (animal) animal.Drink(GetComponent<Water>());
        }

        private void OnEnable()
        {
            if (animal) animal.OnFeelingChange += UpdateText;
            UpdateText();
        }

        private void OnDisable()
        {
            if (animal) animal.OnFeelingChange -= UpdateText;
        }

        private void UpdateText()
        {
            if (!animal) return;

            if (image && !image.sprite)
            {
                image.sprite = animal.Sprite;
            }

            if (nameText)
            {
                nameText.text = $"{animal.CommonName} - {animal.GetType().Name}";
            }

            if (feelingText)
            {
                feelingText.text = animal.FeelingText;
            }
        }
    }
}
