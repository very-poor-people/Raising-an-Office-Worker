using System;
using OfficeWorker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace OfficeWorker.Runtime.UI
{
    public class UpgradeListView : MonoBehaviour
    {
        private class RowWidgets
        {
            public GameObject Root;
            public Text Title;
            public Text Subtitle;
            public Button PrimaryButton;
            public Text PrimaryButtonLabel;
            public Button SecondaryButton;
            public Text SecondaryButtonLabel;
        }

        [SerializeField] private GameManager gameManager;
        [SerializeField] private RectTransform contentRoot;
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Sprite cardSprite;
        [SerializeField] private Sprite buttonSprite;
        [SerializeField] private Sprite badgeSprite;

        private int currentTab;
        private bool rowsBuilt;

        private RowWidgets workSkillRow;
        private RowWidgets[] staffRows;
        private RowWidgets[] assetRows;
        private RowWidgets[] companyRows;
        private RowWidgets prestigeRow;

        public void Configure(
            GameManager manager,
            RectTransform content,
            Button[] tabs,
            Sprite card = null,
            Sprite button = null,
            Sprite badge = null)
        {
            gameManager = manager;
            contentRoot = content;
            tabButtons = tabs;
            if (card != null) cardSprite = card;
            if (button != null) buttonSprite = button;
            if (badge != null) badgeSprite = badge;

            if (Application.isPlaying)
            {
                BindTabButtons();
                EnsureRowsBuilt();
                if (isActiveAndEnabled && gameManager != null)
                {
                    gameManager.OnStateChanged -= Refresh;
                    gameManager.OnStateChanged += Refresh;
                    SelectTab(0);
                }
            }
        }

        private void Awake()
        {
            if (tabButtons != null && tabButtons.Length > 0 && tabButtons[0] != null)
            {
                var hlg = tabButtons[0].transform.parent != null
                    ? tabButtons[0].transform.parent.GetComponent<HorizontalLayoutGroup>()
                    : null;
                if (hlg != null)
                {
                    hlg.childControlWidth = true;
                    hlg.childControlHeight = true;
                }
            }

            BindTabButtons();
        }

        private void BindTabButtons()
        {
            if (tabButtons == null)
            {
                return;
            }

            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null) continue;
                int idx = i;
                tabButtons[i].onClick.RemoveAllListeners();
                tabButtons[i].onClick.AddListener(() => SelectTab(idx));
            }
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged += Refresh;
                EnsureRowsBuilt();
                Refresh();
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= Refresh;
            }
        }

        public void SelectTab(int tabIndex)
        {
            currentTab = Mathf.Clamp(tabIndex, 0, 3);
            EnsureRowsBuilt();
            UpdateTabVisibility();
            Refresh();
        }

        private void EnsureRowsBuilt()
        {
            if (rowsBuilt || contentRoot == null)
            {
                return;
            }

            workSkillRow = CreateRow("Row_WorkSkill", new Color(0.24f, 0.68f, 0.98f, 1f), hasSecondary: false, () => gameManager?.UpgradeWorkSkill());

            staffRows = new RowWidgets[GameCatalog.StaffDefinitions.Length];
            for (int i = 0; i < staffRows.Length; i++)
            {
                int tier = i;
                staffRows[i] = CreateRow($"Row_Staff_{i}", new Color(0.22f, 0.78f, 0.56f, 1f), hasSecondary: false, () => gameManager?.UpgradeStaff(tier));
            }

            assetRows = new RowWidgets[GameCatalog.AssetDefinitions.Length];
            for (int i = 0; i < assetRows.Length; i++)
            {
                int idx = i;
                assetRows[i] = CreateRow(
                    $"Row_Asset_{i}",
                    new Color(0.96f, 0.72f, 0.20f, 1f),
                    hasSecondary: true,
                    () => gameManager?.BuyAsset(idx),
                    () => gameManager?.SellAsset(idx));
            }

            companyRows = new RowWidgets[GameCatalog.CompanyDefinitions.Length];
            for (int i = 0; i < companyRows.Length; i++)
            {
                int idx = i;
                companyRows[i] = CreateRow($"Row_Company_{i}", new Color(0.68f, 0.42f, 0.94f, 1f), hasSecondary: false, () => gameManager?.AcquireCompany(idx));
            }

            prestigeRow = CreateRow("Row_Prestige", new Color(0.96f, 0.42f, 0.34f, 1f), hasSecondary: false, () => gameManager?.DoPrestige());
            rowsBuilt = true;
            UpdateTabVisibility();
        }

        private void UpdateTabVisibility()
        {
            if (!rowsBuilt)
            {
                return;
            }

            workSkillRow.Root.SetActive(currentTab == 0);
            for (int i = 0; i < staffRows.Length; i++) staffRows[i].Root.SetActive(currentTab == 1);
            for (int i = 0; i < assetRows.Length; i++) assetRows[i].Root.SetActive(currentTab == 2);
            for (int i = 0; i < companyRows.Length; i++) companyRows[i].Root.SetActive(currentTab == 3);
            prestigeRow.Root.SetActive(currentTab == 3);

            if (tabButtons != null)
            {
                for (int i = 0; i < tabButtons.Length; i++)
                {
                    if (tabButtons[i] == null) continue;
                    bool selected = i == currentTab;
                    var img = tabButtons[i].GetComponent<Image>();
                    if (img != null)
                    {
                        img.color = selected
                            ? new Color(0.95f, 0.96f, 0.98f, 1f)
                            : new Color(0.80f, 0.84f, 0.90f, 1f);
                    }

                    var lbl = tabButtons[i].GetComponentInChildren<Text>();
                    if (lbl != null)
                    {
                        lbl.color = selected
                            ? new Color(0.11f, 0.31f, 0.85f, 1f)
                            : new Color(0.32f, 0.38f, 0.48f, 1f);
                    }
                }
            }
        }

        public void Refresh()
        {
            if (!rowsBuilt || gameManager == null || gameManager.State == null)
            {
                return;
            }

            GameState state = gameManager.State;

            if (currentTab == 0)
            {
                string rankName = EconomyCalculator.GetRankName(state.workSkillLevel);
                double cost = EconomyCalculator.GetWorkSkillUpgradeCost(state.workSkillLevel);
                double nextTap = EconomyCalculator.GetClickIncome(
                    new GameState
                    {
                        workSkillLevel = state.workSkillLevel + 1,
                        prestigeMultiplier = state.prestigeMultiplier,
                        acquiredCompanies = state.acquiredCompanies
                    },
                    isFever: false);
                int levelsToNextRank = GameCatalog.LevelsPerRank - ((state.workSkillLevel - 1) % GameCatalog.LevelsPerRank);

                workSkillRow.Title.text = $"업무 스킬 Lv.{state.workSkillLevel} (현재: {rankName})";
                workSkillRow.Subtitle.text = $"다음 승진까지 {levelsToNextRank}레벨 | 업글 시 탭당 {KoreanNumberFormatter.Format(nextTap)}";
                workSkillRow.PrimaryButtonLabel.text = $"강화\n{KoreanNumberFormatter.Format(cost)}";
                workSkillRow.PrimaryButton.interactable = state.money >= cost;
            }
            else if (currentTab == 1)
            {
                for (int i = 0; i < staffRows.Length; i++)
                {
                    var def = GameCatalog.StaffDefinitions[i];
                    int lv = state.staffLevels[i];
                    bool unlocked = EconomyCalculator.IsStaffUnlocked(state, i);
                    double cost = EconomyCalculator.GetStaffUpgradeCost(i, lv);
                    double unitCps = EconomyCalculator.GetStaffUnitCps(i, Math.Max(1, lv)) * EconomyCalculator.GetTotalMultiplier(state, false);

                    staffRows[i].Title.text = $"{def.Name} (Lv.{lv})";
                    if (!unlocked)
                    {
                        staffRows[i].Subtitle.text = $"잠금: {GameCatalog.StaffDefinitions[i - 1].Name} Lv.{def.UnlockPrevLevel} 필요";
                        staffRows[i].PrimaryButtonLabel.text = "잠금됨";
                        staffRows[i].PrimaryButton.interactable = false;
                    }
                    else
                    {
                        staffRows[i].Subtitle.text = $"{def.FlavorText} | 초당 +{KoreanNumberFormatter.Format(lv > 0 ? unitCps : def.BaseCps)}";
                        staffRows[i].PrimaryButtonLabel.text = $"{(lv == 0 ? "채용" : "강화")}\n{KoreanNumberFormatter.Format(cost)}";
                        staffRows[i].PrimaryButton.interactable = state.money >= cost;
                    }
                }
            }
            else if (currentTab == 2)
            {
                for (int i = 0; i < assetRows.Length; i++)
                {
                    var def = GameCatalog.AssetDefinitions[i];
                    int owned = state.assetCounts[i];
                    double price = state.assetCurrentPrices[i];
                    double profitRate = EconomyCalculator.GetAssetProfitRate(state, i) * 100d;
                    string profitText = owned > 0
                        ? $"수익률 {(profitRate >= 0d ? "+" : "")}{profitRate:0.0}%"
                        : "미보유";

                    assetRows[i].Title.text = $"{def.Name} ({owned}주/채)";
                    assetRows[i].Subtitle.text = $"현재가 {KoreanNumberFormatter.Format(price)} | {profitText}";
                    assetRows[i].PrimaryButtonLabel.text = "매수";
                    assetRows[i].PrimaryButton.interactable = state.money >= price;
                    assetRows[i].SecondaryButtonLabel.text = "매도";
                    assetRows[i].SecondaryButton.interactable = owned > 0;
                }
            }
            else if (currentTab == 3)
            {
                for (int i = 0; i < companyRows.Length; i++)
                {
                    var def = GameCatalog.CompanyDefinitions[i];
                    bool acquired = state.acquiredCompanies[i];
                    companyRows[i].Title.text = acquired ? $"{def.Name} [인수 완료]" : def.Name;
                    companyRows[i].Subtitle.text = $"효과: {def.BonusText}";
                    companyRows[i].PrimaryButtonLabel.text = acquired ? "완료" : $"인수\n{KoreanNumberFormatter.Format(def.Cost)}";
                    companyRows[i].PrimaryButton.interactable = !acquired && state.money >= def.Cost;
                }

                bool canPrestige = EconomyCalculator.CanPrestige(state);
                double nextBonus = EconomyCalculator.GetNextPrestigeBonus(state);
                prestigeRow.Title.text = $"이직 / 창업 (현재 {state.prestigeCount}회, x{state.prestigeMultiplier:0.##})";
                prestigeRow.Subtitle.text = canPrestige
                    ? $"지금 이직 시 영구 배수 +{nextBonus:0.##} (누적자산 초기화)"
                    : $"목표 누적수익 {KoreanNumberFormatter.Format(GameCatalog.PrestigeThresholdEarned)} 달성 시 해금";
                prestigeRow.PrimaryButtonLabel.text = canPrestige ? "이직하기" : "잠금됨";
                prestigeRow.PrimaryButton.interactable = canPrestige;
            }
        }

        private RowWidgets CreateRow(string objectName, Color accentColor, bool hasSecondary, Action onPrimary, Action onSecondary = null)
        {
            Font font = KoreanFontProvider.GetFont();

            var rowGo = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            rowGo.transform.SetParent(contentRoot, false);

            var bg = rowGo.GetComponent<Image>();
            if (cardSprite != null)
            {
                bg.sprite = cardSprite;
                bg.type = Image.Type.Sliced;
            }
            bg.color = Color.white;

            var le = rowGo.GetComponent<LayoutElement>();
            le.preferredHeight = 136f;
            le.minHeight = 136f;

            // 좌측 컬러 포인트 바
            var accentGo = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            accentGo.transform.SetParent(rowGo.transform, false);
            var accentRect = accentGo.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0f, 0.16f);
            accentRect.anchorMax = new Vector2(0f, 0.84f);
            accentRect.offsetMin = new Vector2(14f, 0f);
            accentRect.offsetMax = new Vector2(24f, 0f);
            var accentImg = accentGo.GetComponent<Image>();
            if (badgeSprite != null)
            {
                accentImg.sprite = badgeSprite;
                accentImg.type = Image.Type.Sliced;
            }
            accentImg.color = accentColor;
            accentImg.raycastTarget = false;

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(rowGo.transform, false);
            var titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.50f);
            titleRect.anchorMax = new Vector2(hasSecondary ? 0.58f : 0.72f, 1f);
            titleRect.offsetMin = new Vector2(38f, 4f);
            titleRect.offsetMax = new Vector2(-8f, -14f);
            var titleText = titleGo.GetComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 29;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.12f, 0.16f, 0.24f, 1f);
            titleText.alignment = TextAnchor.LowerLeft;

            var subGo = new GameObject("Subtitle", typeof(RectTransform), typeof(Text));
            subGo.transform.SetParent(rowGo.transform, false);
            var subRect = subGo.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0f, 0f);
            subRect.anchorMax = new Vector2(hasSecondary ? 0.58f : 0.72f, 0.50f);
            subRect.offsetMin = new Vector2(38f, 12f);
            subRect.offsetMax = new Vector2(-8f, -4f);
            var subText = subGo.GetComponent<Text>();
            subText.font = font;
            subText.fontSize = 22;
            subText.color = new Color(0.36f, 0.42f, 0.52f, 1f);
            subText.alignment = TextAnchor.UpperLeft;

            Button primaryBtn = CreateRowButton(
                rowGo.transform,
                "PrimaryBtn",
                hasSecondary ? new Vector2(0.60f, 0.15f) : new Vector2(0.73f, 0.15f),
                hasSecondary ? new Vector2(0.78f, 0.85f) : new Vector2(0.97f, 0.85f),
                new Color(0.16f, 0.58f, 0.94f, 1f),
                font,
                out Text primaryLabel);
            primaryBtn.onClick.AddListener(() => onPrimary?.Invoke());

            Button secondaryBtn = null;
            Text secondaryLabel = null;
            if (hasSecondary)
            {
                secondaryBtn = CreateRowButton(
                    rowGo.transform,
                    "SecondaryBtn",
                    new Vector2(0.80f, 0.16f),
                    new Vector2(0.97f, 0.84f),
                    new Color(0.84f, 0.34f, 0.30f, 1f),
                    font,
                    out secondaryLabel);
                secondaryBtn.onClick.AddListener(() => onSecondary?.Invoke());
            }

            return new RowWidgets
            {
                Root = rowGo,
                Title = titleText,
                Subtitle = subText,
                PrimaryButton = primaryBtn,
                PrimaryButtonLabel = primaryLabel,
                SecondaryButton = secondaryBtn,
                SecondaryButtonLabel = secondaryLabel
            };
        }

        private Button CreateRowButton(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Color color,
            Font font,
            out Text label)
        {
            var btnGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);

            var rect = btnGo.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var img = btnGo.GetComponent<Image>();
            if (buttonSprite != null)
            {
                img.sprite = buttonSprite;
                img.type = Image.Type.Sliced;
            }
            img.color = color;

            var btn = btnGo.GetComponent<Button>();
            var colors = btn.colors;
            colors.disabledColor = new Color(0.76f, 0.80f, 0.86f, 0.85f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            btn.colors = colors;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(btnGo.transform, false);
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(6f, 4f);
            labelRect.offsetMax = new Vector2(-6f, -4f);

            label = labelGo.GetComponent<Text>();
            label.font = font;
            label.fontSize = 24;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;

            return btn;
        }
    }
}
