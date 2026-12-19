using Managers;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIPlayerName : MonoBehaviour
    {
        [SerializeField] private Text playerNameText;

        private void Start()
        {
            if (playerNameText && !string.IsNullOrEmpty(GameManager.Instance.playerName))
            {
                playerNameText.text = GameManager.Instance.playerName;
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
