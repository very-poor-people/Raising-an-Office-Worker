using OfficeWorker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace OfficeWorker.Runtime.UI
{
    public class OfflineRewardPopup : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private Text messageText;
        [SerializeField] private Button claimButton;

        public void Configure(GameManager manager, GameObject root, Text message, Button claim)
        {
            gameManager = manager;
            popupRoot = root;
            messageText = message;
            claimButton = claim;
            BindButton();
        }

        private void Awake()
        {
            BindButton();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnOfflineRewardReady += Show;
                if (gameManager.HasPendingOfflineReward)
                {
                    Show(gameManager.PendingOfflineReward, gameManager.PendingOfflineSeconds);
                }
                else if (popupRoot != null)
                {
                    popupRoot.SetActive(false);
                }
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnOfflineRewardReady -= Show;
            }
        }

        private void BindButton()
        {
            if (claimButton != null)
            {
                claimButton.onClick.RemoveListener(OnClickClaim);
                claimButton.onClick.AddListener(OnClickClaim);
            }
        }

        private void Show(double reward, long seconds)
        {
            if (popupRoot == null || messageText == null)
            {
                return;
            }

            long mins = seconds / 60;
            long hours = mins / 60;
            long remMins = mins % 60;
            string timeLabel = hours > 0 ? $"{hours}시간 {remMins}분" : $"{mins}분";

            messageText.text = $"퇴근 후 {timeLabel} 동안 팀원들이 일했습니다!\n수익: {KoreanNumberFormatter.Format(reward)}";
            popupRoot.SetActive(true);
        }

        private void OnClickClaim()
        {
            gameManager?.ClaimOfflineReward();
            if (popupRoot != null)
            {
                popupRoot.SetActive(false);
            }
        }
    }
}
