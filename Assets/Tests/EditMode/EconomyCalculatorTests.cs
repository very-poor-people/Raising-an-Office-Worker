using System;
using NUnit.Framework;
using OfficeWorker.Core;

namespace OfficeWorker.Tests.EditMode
{
    public class EconomyCalculatorTests
    {
        [Test]
        public void WorkSkillAndRankPromotion_IncreaseClickIncome()
        {
            GameState state = GameState.CreateDefault(0);
            Assert.AreEqual("인턴", EconomyCalculator.GetRankName(state.workSkillLevel));
            double lv1Click = EconomyCalculator.GetClickIncome(state);

            state.workSkillLevel = 11; // 10레벨마다 승진 -> 사원
            Assert.AreEqual("사원", EconomyCalculator.GetRankName(state.workSkillLevel));
            Assert.Greater(EconomyCalculator.GetClickIncome(state), lv1Click);
            Assert.AreEqual(lv1Click * 2d, EconomyCalculator.GetClickIncome(GameState.CreateDefault(0), isFever: true));
        }

        [Test]
        public void StaffUnlock_RequiresPreviousTierLevel10()
        {
            GameState state = GameState.CreateDefault(0);
            Assert.IsTrue(EconomyCalculator.IsStaffUnlocked(state, 0));
            Assert.IsFalse(EconomyCalculator.IsStaffUnlocked(state, 1));

            state.staffLevels[0] = 9;
            Assert.IsFalse(EconomyCalculator.IsStaffUnlocked(state, 1));

            state.staffLevels[0] = 10;
            Assert.IsTrue(EconomyCalculator.IsStaffUnlocked(state, 1));
            Assert.Greater(EconomyCalculator.GetIncomePerSecond(state), 0d);
        }

        [Test]
        public void AssetBuyAndSell_CalculatesWeightedAverageAndProfit()
        {
            GameState state = GameState.CreateDefault(0);
            state.money = 1_000_000d;
            state.assetCurrentPrices[0] = 50_000d;

            Assert.IsTrue(EconomyCalculator.TryBuyAsset(state, 0, 1));
            state.assetCurrentPrices[0] = 70_000d;
            Assert.IsTrue(EconomyCalculator.TryBuyAsset(state, 0, 1));

            Assert.AreEqual(2, state.assetCounts[0]);
            Assert.AreEqual(60_000d, state.assetBuyAvgPrices[0], 0.01d);

            state.assetCurrentPrices[0] = 90_000d;
            Assert.AreEqual(0.5d, EconomyCalculator.GetAssetProfitRate(state, 0), 0.001d);

            double moneyBeforeSell = state.money;
            Assert.IsTrue(EconomyCalculator.TrySellAsset(state, 0, 2));
            Assert.AreEqual(moneyBeforeSell + 180_000d, state.money);
            Assert.AreEqual(0, state.assetCounts[0]);
            Assert.AreEqual(0d, state.assetBuyAvgPrices[0]);
        }

        [Test]
        public void TickAssetPrices_StaysWithinMinAndMaxBounds()
        {
            GameState state = GameState.CreateDefault(0);
            var rng = new Random(42);
            for (int tick = 0; tick < 500; tick++)
            {
                EconomyCalculator.TickAssetPrices(state, rng);
                for (int i = 0; i < GameCatalog.AssetDefinitions.Length; i++)
                {
                    var def = GameCatalog.AssetDefinitions[i];
                    Assert.GreaterOrEqual(state.assetCurrentPrices[i], Math.Floor(def.BasePrice * def.MinPriceRatio));
                    Assert.LessOrEqual(state.assetCurrentPrices[i], Math.Floor(def.BasePrice * def.MaxPriceRatio));
                }
            }
        }

        [Test]
        public void OfflineReward_CapsAt8HoursAndGuardsNegativeTime()
        {
            GameState state = GameState.CreateDefault(1_000_000_000L);
            state.staffLevels[0] = 1;
            double cps = EconomyCalculator.GetIncomePerSecond(state);

            // 음수 시간 방어
            double negReward = EconomyCalculator.CalculateOfflineReward(state, 500_000_000L, out long negSec);
            Assert.AreEqual(0d, negReward);
            Assert.AreEqual(0L, negSec);

            // 20시간 경과 -> 8시간(28800초) 캡
            long twentyHoursLater = state.lastSavedUtcTicks + TimeSpan.FromHours(20).Ticks;
            double cappedReward = EconomyCalculator.CalculateOfflineReward(state, twentyHoursLater, out long cappedSec);
            Assert.AreEqual(GameCatalog.MaxOfflineSeconds, cappedSec);
            Assert.AreEqual(Math.Floor(cps * GameCatalog.MaxOfflineSeconds * GameCatalog.OfflineRewardRate), cappedReward);
        }

        [Test]
        public void CompanyAndPrestige_WorkAsExpected()
        {
            GameState state = GameState.CreateDefault(0);
            state.money = 10_000_000d;
            Assert.IsTrue(EconomyCalculator.TryAcquireCompany(state, 0));
            Assert.AreEqual(1.5d, EconomyCalculator.GetCompanyMultiplier(state), 0.001d);

            Assert.IsFalse(EconomyCalculator.CanPrestige(state));
            state.totalEarned = GameCatalog.PrestigeThresholdEarned;
            Assert.IsTrue(EconomyCalculator.CanPrestige(state));

            Assert.IsTrue(EconomyCalculator.TryPrestige(state, 12345L));
            Assert.AreEqual(1, state.prestigeCount);
            Assert.Greater(state.prestigeMultiplier, 1d);
            Assert.AreEqual(0d, state.money);
            Assert.AreEqual(1, state.workSkillLevel);
            Assert.IsFalse(state.acquiredCompanies[0]);
        }
    }
}
