using UnityEngine;
using UnityEngine.UI;

namespace OfficeWorker.Runtime.UI
{
    public class OfficeWorkerCharacterView : MonoBehaviour
    {
        private static readonly Color[] SuitColors =
        {
            new Color(0.48f, 0.54f, 0.62f, 1f), // 인턴: 캐주얼 그레이
            new Color(0.24f, 0.36f, 0.56f, 1f), // 사원: 네이비 블루
            new Color(0.20f, 0.32f, 0.48f, 1f), // 대리: 다크 네이비
            new Color(0.22f, 0.30f, 0.36f, 1f), // 과장: 슬레이트
            new Color(0.28f, 0.25f, 0.38f, 1f), // 차장: 딥 인디고
            new Color(0.34f, 0.20f, 0.24f, 1f), // 부장: 버건디 차콜
            new Color(0.20f, 0.18f, 0.28f, 1f), // 이사: 로열 다크
            new Color(0.14f, 0.16f, 0.24f, 1f)  // 대표이사: 프리미엄 블랙네이비
        };

        private static readonly Color[] TieColors =
        {
            new Color(0.32f, 0.72f, 0.96f, 1f), // 인턴: 스카이블루
            new Color(0.20f, 0.62f, 0.92f, 1f), // 사원: 블루
            new Color(0.18f, 0.78f, 0.58f, 1f), // 대리: 민트
            new Color(0.45f, 0.80f, 0.28f, 1f), // 과장: 그린
            new Color(0.95f, 0.65f, 0.20f, 1f), // 차장: 앰버
            new Color(0.90f, 0.32f, 0.30f, 1f), // 부장: 레드
            new Color(0.75f, 0.38f, 0.92f, 1f), // 이사: 퍼플
            new Color(1.00f, 0.82f, 0.22f, 1f)  // 대표이사: 골드
        };

        private static readonly string[] NormalLines =
        {
            "오늘도 칼퇴 기원...",
            "아메리카노 수혈 시급!",
            "타닥타닥... 열일 중!",
            "월급날 언제 오지?",
            "법인카드 긁고 싶다!",
            "보고서 한 줄만 더...",
            "팀원들이 일하고 있어요!"
        };

        private static readonly string[] FeverLines =
        {
            "칼퇴 피버 가즈아!!",
            "초고속 타자 모드!!",
            "야근은 없다! 풀파워!",
            "수익 2배 폭발 중!!"
        };

        [SerializeField] private GameManager gameManager;
        [SerializeField] private RectTransform characterRoot;
        [SerializeField] private RectTransform headRect;
        [SerializeField] private RectTransform leftHandRect;
        [SerializeField] private RectTransform rightHandRect;
        [SerializeField] private Image suitImage;
        [SerializeField] private Image tieImage;
        [SerializeField] private Image eyesImage;
        [SerializeField] private Image mouthImage;
        [SerializeField] private Image glassesImage;
        [SerializeField] private Image crownImage;
        [SerializeField] private Image feverAuraImage;
        [SerializeField] private GameObject speechBubbleRoot;
        [SerializeField] private Text speechBubbleText;

        [SerializeField] private Sprite eyesOpenSprite;
        [SerializeField] private Sprite eyesBlinkSprite;
        [SerializeField] private Sprite eyesHappySprite;
        [SerializeField] private Sprite mouthSmileSprite;
        [SerializeField] private Sprite mouthFeverSprite;

        private Vector2 rootBasePos;
        private Vector2 headBasePos;
        private Vector2 leftHandBasePos;
        private Vector2 rightHandBasePos;
        private bool basePositionsCaptured;

        private float blinkCountdown = 3f;
        private float blinkDuration;
        private float tapAnimTimer;
        private bool tapHandToggle;
        private int tapBubbleCounter;
        private float bubbleTimer;
        private int currentRankIndex;

        public void Configure(
            GameManager manager,
            RectTransform root,
            RectTransform head,
            RectTransform leftHand,
            RectTransform rightHand,
            Image suit,
            Image tie,
            Image eyes,
            Image mouth,
            Image glasses,
            Image crown,
            Image feverAura,
            GameObject bubbleRoot,
            Text bubbleText,
            Sprite eyesOpen,
            Sprite eyesBlink,
            Sprite eyesHappy,
            Sprite mouthSmile,
            Sprite mouthFever)
        {
            if (gameManager != null)
            {
                gameManager.OnTapFeedback -= HandleTap;
            }

            gameManager = manager;
            characterRoot = root;
            headRect = head;
            leftHandRect = leftHand;
            rightHandRect = rightHand;
            suitImage = suit;
            tieImage = tie;
            eyesImage = eyes;
            mouthImage = mouth;
            glassesImage = glasses;
            crownImage = crown;
            feverAuraImage = feverAura;
            speechBubbleRoot = bubbleRoot;
            speechBubbleText = bubbleText;
            eyesOpenSprite = eyesOpen;
            eyesBlinkSprite = eyesBlink;
            eyesHappySprite = eyesHappy;
            mouthSmileSprite = mouthSmile;
            mouthFeverSprite = mouthFever;

            CaptureBasePositions();

            if (isActiveAndEnabled && gameManager != null)
            {
                gameManager.OnTapFeedback += HandleTap;
            }
        }

        private void Awake()
        {
            CaptureBasePositions();
        }

        private void OnEnable()
        {
            CaptureBasePositions();
            if (gameManager != null)
            {
                gameManager.OnTapFeedback += HandleTap;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnTapFeedback -= HandleTap;
            }
        }

        private void CaptureBasePositions()
        {
            if (basePositionsCaptured) return;
            if (characterRoot != null) rootBasePos = characterRoot.anchoredPosition;
            if (headRect != null) headBasePos = headRect.anchoredPosition;
            if (leftHandRect != null) leftHandBasePos = leftHandRect.anchoredPosition;
            if (rightHandRect != null) rightHandBasePos = rightHandRect.anchoredPosition;
            basePositionsCaptured = characterRoot != null;
        }

        public void SetRank(int rankIndex)
        {
            currentRankIndex = Mathf.Clamp(rankIndex, 0, SuitColors.Length - 1);

            if (suitImage != null)
            {
                suitImage.color = SuitColors[currentRankIndex];
            }

            if (tieImage != null)
            {
                tieImage.color = TieColors[currentRankIndex];
            }

            if (glassesImage != null)
            {
                glassesImage.gameObject.SetActive(currentRankIndex >= 3); // 과장 이상 안경 착용
            }

            UpdateCrownVisibility();
        }

        private void UpdateCrownVisibility()
        {
            if (crownImage == null) return;
            bool isFever = gameManager != null && gameManager.IsFeverActive;
            crownImage.gameObject.SetActive(currentRankIndex >= 7 || isFever);
        }

        private void HandleTap(Vector2 screenPos, double amount, bool isFever)
        {
            tapAnimTimer = 0.14f;
            tapHandToggle = !tapHandToggle;

            tapBubbleCounter++;
            if (tapBubbleCounter >= 8 || (isFever && bubbleTimer <= 0f))
            {
                tapBubbleCounter = 0;
                ShowSpeechBubble(isFever
                    ? FeverLines[Random.Range(0, FeverLines.Length)]
                    : NormalLines[Random.Range(0, NormalLines.Length)]);
            }
        }

        private void ShowSpeechBubble(string line)
        {
            if (speechBubbleRoot == null || speechBubbleText == null) return;
            speechBubbleText.text = line;
            speechBubbleRoot.SetActive(true);
            bubbleTimer = 2.4f;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            bool isFever = gameManager != null && gameManager.IsFeverActive;

            // 1. 숨쉬기 & 타자 바운스
            float breath = Mathf.Sin(Time.time * (isFever ? 6.5f : 2.5f)) * (isFever ? 4f : 2.5f);
            float tapBounce = 0f;
            if (tapAnimTimer > 0f)
            {
                tapAnimTimer = Mathf.Max(0f, tapAnimTimer - dt);
                tapBounce = Mathf.Sin((tapAnimTimer / 0.14f) * Mathf.PI) * 8f;
            }

            if (characterRoot != null)
            {
                characterRoot.anchoredPosition = rootBasePos + new Vector2(0f, breath + tapBounce * 0.4f);
            }

            if (headRect != null)
            {
                headRect.anchoredPosition = headBasePos + new Vector2(0f, breath * 0.5f - tapBounce * 0.3f);
            }

            // 2. 양손 타자 모션
            float leftOffset = 0f;
            float rightOffset = 0f;
            if (tapAnimTimer > 0f)
            {
                float strike = Mathf.Sin((tapAnimTimer / 0.14f) * Mathf.PI) * 14f;
                if (tapHandToggle) leftOffset = strike;
                else rightOffset = strike;
            }
            else if (isFever)
            {
                leftOffset = Mathf.Max(0f, Mathf.Sin(Time.time * 22f)) * 10f;
                rightOffset = Mathf.Max(0f, -Mathf.Sin(Time.time * 22f)) * 10f;
            }

            if (leftHandRect != null) leftHandRect.anchoredPosition = leftHandBasePos + new Vector2(0f, leftOffset);
            if (rightHandRect != null) rightHandRect.anchoredPosition = rightHandBasePos + new Vector2(0f, rightOffset);

            // 3. 눈 깜빡임 & 피버 표정
            if (isFever)
            {
                if (eyesImage != null && eyesHappySprite != null) eyesImage.sprite = eyesHappySprite;
                if (mouthImage != null && mouthFeverSprite != null) mouthImage.sprite = mouthFeverSprite;
            }
            else
            {
                if (mouthImage != null && mouthSmileSprite != null) mouthImage.sprite = mouthSmileSprite;

                if (blinkDuration > 0f)
                {
                    blinkDuration -= dt;
                    if (eyesImage != null && eyesBlinkSprite != null) eyesImage.sprite = eyesBlinkSprite;
                }
                else
                {
                    if (eyesImage != null && eyesOpenSprite != null) eyesImage.sprite = eyesOpenSprite;
                    blinkCountdown -= dt;
                    if (blinkCountdown <= 0f)
                    {
                        blinkCountdown = Random.Range(2.6f, 4.8f);
                        blinkDuration = 0.12f;
                    }
                }
            }

            // 4. 피버 오라 & 왕관
            UpdateCrownVisibility();
            if (feverAuraImage != null)
            {
                if (isFever)
                {
                    feverAuraImage.gameObject.SetActive(true);
                    float alpha = 0.22f + 0.14f * Mathf.Sin(Time.time * 8f);
                    feverAuraImage.color = new Color(1f, 0.80f, 0.18f, alpha);
                }
                else
                {
                    feverAuraImage.gameObject.SetActive(false);
                }
            }

            // 5. 말풍선 타이머
            if (bubbleTimer > 0f)
            {
                bubbleTimer -= dt;
                if (bubbleTimer <= 0f && speechBubbleRoot != null)
                {
                    speechBubbleRoot.SetActive(false);
                }
            }
        }
    }
}
