using OfficeWorker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace OfficeWorker.Runtime.UI
{
    public class MainHUDView : MonoBehaviour
    {
        private static readonly Color[] RankColors =
        {
            new Color(0.45f, 0.52f, 0.62f, 1f), // 인턴
            new Color(0.24f, 0.56f, 0.85f, 1f), // 사원
            new Color(0.18f, 0.68f, 0.56f, 1f), // 대리
            new Color(0.35f, 0.68f, 0.25f, 1f), // 과장
            new Color(0.84f, 0.56f, 0.16f, 1f), // 차장
            new Color(0.82f, 0.34f, 0.25f, 1f), // 부장
            new Color(0.62f, 0.28f, 0.78f, 1f), // 이사
            new Color(0.92f, 0.72f, 0.12f, 1f)  // 대표이사
        };

        [SerializeField] private GameManager gameManager;
        [SerializeField] private Text rankBadgeText;
        [SerializeField] private Text moneyText;
        [SerializeField] private Text cpsText;
        [SerializeField] private Text tapIncomeText;
        [SerializeField] private Text prestigeBadgeText;
        [SerializeField] private Image feverFillImage;
        [SerializeField] private Text feverStatusText;
        [SerializeField] private Image characterBodyImage;
        [SerializeField] private Text characterCaptionText;
        [SerializeField] private OfficeWorkerCharacterView characterView;
        [SerializeField] private Button bonusCardButton;

        public void Configure(
            GameManager manager,
            Text rankBadge,
            Text money,
            Text cps,
            Text tapIncome,
            Text prestigeBadge,
            Image feverFill,
            Text feverStatus,
            Image characterBody,
            Text characterCaption,
            Button bonusCard,
            OfficeWorkerCharacterView workerCharacter = null)
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= Refresh;
                gameManager.OnBonusCardStateChanged -= HandleBonusCardChanged;
            }

            gameManager = manager;
            rankBadgeText = rankBadge;
            moneyText = money;
            cpsText = cps;
            tapIncomeText = tapIncome;
            prestigeBadgeText = prestigeBadge;
            feverFillImage = feverFill;
            feverStatusText = feverStatus;
            characterBodyImage = characterBody;
            characterCaptionText = characterCaption;
            bonusCardButton = bonusCard;
            if (workerCharacter != null)
            {
                characterView = workerCharacter;
            }

            if (bonusCardButton != null)
            {
                bonusCardButton.onClick.RemoveListener(OnClickBonusCard);
                bonusCardButton.onClick.AddListener(OnClickBonusCard);
            }

            if (isActiveAndEnabled && gameManager != null)
            {
                gameManager.OnStateChanged += Refresh;
                gameManager.OnBonusCardStateChanged += HandleBonusCardChanged;
                Refresh();
            }
        }

        private void Awake()
        {
            if (bonusCardButton != null)
            {
                bonusCardButton.onClick.RemoveListener(OnClickBonusCard);
                bonusCardButton.onClick.AddListener(OnClickBonusCard);
            }
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged += Refresh;
                gameManager.OnBonusCardStateChanged += HandleBonusCardChanged;
                Refresh();
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= Refresh;
                gameManager.OnBonusCardStateChanged -= HandleBonusCardChanged;
            }
        }

        private void Update()
        {
            if (gameManager == null)
            {
                return;
            }

            if (feverFillImage != null)
            {
                feverFillImage.fillAmount = gameManager.FeverGauge;
                feverFillImage.color = gameManager.IsFeverActive
                    ? new Color(1f, 0.72f, 0.12f, 1f)
                    : new Color(0.24f, 0.78f, 0.92f, 1f);
            }

            if (feverStatusText != null)
            {
                feverStatusText.text = gameManager.IsFeverActive
                    ? $"칼퇴 피버 x2! ({gameManager.FeverRemainingSeconds:0.0}초)"
                    : $"칼퇴 게이지 {Mathf.RoundToInt(gameManager.FeverGauge * 100f)}%";
            }
        }

        public void Refresh()
        {
            if (gameManager == null || gameManager.State == null)
            {
                return;
            }

            GameState state = gameManager.State;
            int rankIndex = EconomyCalculator.GetRankIndex(state.workSkillLevel);
            string rankName = EconomyCalculator.GetRankName(state.workSkillLevel);

            if (rankBadgeText != null)
            {
                rankBadgeText.text = $"[{rankName}] Lv.{state.workSkillLevel}";
            }

            if (moneyText != null)
            {
                moneyText.text = KoreanNumberFormatter.Format(state.money);
            }

            if (cpsText != null)
            {
                cpsText.text = $"초당 +{KoreanNumberFormatter.Format(EconomyCalculator.GetIncomePerSecond(state))}";
            }

            if (tapIncomeText != null)
            {
                tapIncomeText.text = $"탭당 +{KoreanNumberFormatter.Format(EconomyCalculator.GetClickIncome(state, gameManager.IsFeverActive))}";
            }

            if (prestigeBadgeText != null)
            {
                prestigeBadgeText.text = $"이직 x{state.prestigeMultiplier:0.##}";
            }

            if (characterView != null)
            {
                characterView.SetRank(rankIndex);
            }
            else if (characterBodyImage != null)
            {
                characterBodyImage.color = RankColors[Mathf.Clamp(rankIndex, 0, RankColors.Length - 1)];
            }

            if (characterCaptionText != null)
            {
                characterCaptionText.text = $"{rankName} · 화면을 터치해 업무!";
            }

            HandleBonusCardChanged(gameManager.BonusCardActive);
        }

        private void HandleBonusCardChanged(bool active)
        {
            if (bonusCardButton != null)
            {
                bonusCardButton.gameObject.SetActive(active);
            }
        }

        private void OnClickBonusCard()
        {
            gameManager?.ClaimBonusCard();
        }
    }
}
