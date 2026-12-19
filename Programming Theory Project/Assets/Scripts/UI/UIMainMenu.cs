using Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class UIMainMenu : MonoBehaviour
    {
        [SerializeField]
        private InputField playerNameField;

        public void HandleStartClick()
        {
            if (playerNameField)
            {
                GameManager.Instance.playerName = playerNameField.text;
            }

            SceneManager.LoadScene(1);
        }
    }
}
