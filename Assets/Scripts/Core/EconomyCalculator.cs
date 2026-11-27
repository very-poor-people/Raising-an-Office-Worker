using System;

namespace OfficeWorker.Core
{
    public static class EconomyCalculator
    {
        public static int GetRankIndex(int workSkillLevel)
        {
            int idx = Math.Max(0, (workSkillLevel - 1) / GameCatalog.LevelsPerRank);
            return Math.Min(idx, GameCatalog.RankNames.Length - 1);
        }

        public static string GetRankName(int workSkillLevel)
        {
            return GameCatalog.RankNames[GetRankIndex(workSkillLevel)];
        }

        public static double GetCompanyMultiplier(GameState state)
        {
            if (state?.acquiredCompanies == null)
            {
                return 1d;
            }

            double mult = 1d;
            int count = Math.Min(state.acquiredCompanies.Length, GameCatalog.CompanyDefinitions.Length);
            for (int i = 0; i < count; i++)
            {
                if (state.acquiredCompanies[i])
                {
                    mult *= GameCatalog.CompanyDefinitions[i].IncomeMultiplier;
                }
            }

            return mult;
        }

        public static double GetTotalMultiplier(GameState state, bool isFever)
        {
            double prestige = state != null ? Math.Max(1d, state.prestigeMultiplier) : 1d;
            double company = GetCompanyMultiplier(state);
            double fever = isFever ? 2d : 1d;
            return prestige * company * fever;
        }

        public static double GetClickIncome(GameState state, bool isFever = false)
        {
            if (state == null)
            {
                return 0d;
            }

            int level = Math.Max(1, state.workSkillLevel);
            int rankBonus = 1 + GetRankIndex(level);
            double baseClick = 100d * Math.Pow(1.18d, level - 1) * rankBonus;
            return Math.Floor(baseClick * GetTotalMultiplier(state, isFever));
        }

        public static double GetWorkSkillUpgradeCost(int currentLevel)
        {
            int level = Math.Max(1, currentLevel);
            return Math.Floor(500d * Math.Pow(1.24d, level - 1));
        }

        public static bool IsStaffUnlocked(GameState state, int tier)
        {
            if (state == null || tier < 0 || tier >= GameCatalog.StaffDefinitions.Length)
            {
                return false;
            }

            if (tier == 0)
            {
                return true;
            }

            if (state.staffLevels == null || tier - 1 >= state.staffLevels.Length)
            {
                return false;
            }

            return state.staffLevels[tier - 1] >= GameCatalog.StaffDefinitions[tier].UnlockPrevLevel;
        }

        public static double GetStaffUpgradeCost(int tier, int currentLevel)
        {
            if (tier < 0 || tier >= GameCatalog.StaffDefinitions.Length)
            {
                return double.PositiveInfinity;
            }

            var def = GameCatalog.StaffDefinitions[tier];
            int level = Math.Max(0, currentLevel);
            return Math.Floor(def.BaseCost * Math.Pow(def.CostGrowth, level));
        }

        public static double GetStaffUnitCps(int tier, int level)
        {
            if (tier < 0 || tier >= GameCatalog.StaffDefinitions.Length || level <= 0)
            {
                return 0d;
            }

            // 마일스톤(10레벨마다 1.5배 보너스)으로 거지키우기 특유의 육성 재미 제공
            int milestoneCount = level / 10;
            double milestoneBonus = Math.Pow(1.5d, milestoneCount);
            return GameCatalog.StaffDefinitions[tier].BaseCps * level * milestoneBonus;
        }

        public static double GetIncomePerSecond(GameState state)
        {
            if (state?.staffLevels == null)
            {
                return 0d;
            }

            double sum = 0d;
            int count = Math.Min(state.staffLevels.Length, GameCatalog.StaffDefinitions.Length);
            for (int i = 0; i < count; i++)
            {
                sum += GetStaffUnitCps(i, state.staffLevels[i]);
            }

            return Math.Floor(sum * GetTotalMultiplier(state, isFever: false));
        }

        public static bool TryUpgradeWorkSkill(GameState state)
        {
            if (state == null)
            {
                return false;
            }

            double cost = GetWorkSkillUpgradeCost(state.workSkillLevel);
            if (state.money < cost)
            {
                return false;
            }

            state.money -= cost;
            state.workSkillLevel++;
            return true;
        }

        public static bool TryUpgradeStaff(GameState state, int tier)
        {
            if (!IsStaffUnlocked(state, tier))
            {
                return false;
            }

            int level = state.staffLevels[tier];
            double cost = GetStaffUpgradeCost(tier, level);
            if (state.money < cost)
            {
                return false;
            }

            state.money -= cost;
            state.staffLevels[tier] = level + 1;
            return true;
        }

        public static bool TryBuyAsset(GameState state, int assetIndex, int quantity = 1)
        {
            if (state == null || quantity <= 0 || assetIndex < 0 || assetIndex >= GameCatalog.AssetDefinitions.Length)
            {
                return false;
            }

            double price = state.assetCurrentPrices[assetIndex];
            if (price <= 0d)
            {
                return false;
            }

            double totalCost = price * quantity;
            if (state.money < totalCost)
            {
                return false;
            }

            int oldCount = state.assetCounts[assetIndex];
            double oldAvg = state.assetBuyAvgPrices[assetIndex];
            int newCount = oldCount + quantity;
            state.assetBuyAvgPrices[assetIndex] = (oldAvg * oldCount + totalCost) / newCount;
            state.assetCounts[assetIndex] = newCount;
            state.money -= totalCost;
            return true;
        }

        public static bool TrySellAsset(GameState state, int assetIndex, int quantity = 1)
        {
            if (state == null || quantity <= 0 || assetIndex < 0 || assetIndex >= GameCatalog.AssetDefinitions.Length)
            {
                return false;
            }

            int owned = state.assetCounts[assetIndex];
            if (owned < quantity)
            {
                return false;
            }

            double price = state.assetCurrentPrices[assetIndex];
            double revenue = price * quantity;
            double avgCostBasis = state.assetBuyAvgPrices[assetIndex] * quantity;

            state.money += revenue;
            if (revenue > avgCostBasis)
            {
                state.totalEarned += revenue - avgCostBasis;
            }

            state.assetCounts[assetIndex] = owned - quantity;
            if (state.assetCounts[assetIndex] == 0)
            {
                state.assetBuyAvgPrices[assetIndex] = 0d;
            }

            return true;
        }

        public static double GetAssetProfitRate(GameState state, int assetIndex)
        {
            if (state == null || assetIndex < 0 || assetIndex >= GameCatalog.AssetDefinitions.Length)
            {
                return 0d;
            }

            if (state.assetCounts[assetIndex] <= 0 || state.assetBuyAvgPrices[assetIndex] <= 0d)
            {
                return 0d;
            }

            return (state.assetCurrentPrices[assetIndex] - state.assetBuyAvgPrices[assetIndex])
                / state.assetBuyAvgPrices[assetIndex];
        }

        public static void TickAssetPrices(GameState state, Random rng)
        {
            if (state?.assetCurrentPrices == null || rng == null)
            {
                return;
            }

            for (int i = 0; i < GameCatalog.AssetDefinitions.Length; i++)
            {
                var def = GameCatalog.AssetDefinitions[i];
                double current = state.assetCurrentPrices[i] > 0d ? state.assetCurrentPrices[i] : def.BasePrice;
                double shock = (rng.NextDouble() * 2d - 1d) * def.Volatility;
                double next = current * (1d + def.DriftPerSec + shock);

                double minPrice = def.BasePrice * def.MinPriceRatio;
                double maxPrice = def.BasePrice * def.MaxPriceRatio;
                if (next < minPrice)
                {
                    next = minPrice;
                }
                else if (next > maxPrice)
                {
                    next = maxPrice;
                }

                state.assetCurrentPrices[i] = Math.Floor(next);
            }
        }

        public static bool TryAcquireCompany(GameState state, int companyIndex)
        {
            if (state?.acquiredCompanies == null || companyIndex < 0 || companyIndex >= GameCatalog.CompanyDefinitions.Length)
            {
                return false;
            }

            if (state.acquiredCompanies[companyIndex])
            {
                return false;
            }

            double cost = GameCatalog.CompanyDefinitions[companyIndex].Cost;
            if (state.money < cost)
            {
                return false;
            }

            state.money -= cost;
            state.acquiredCompanies[companyIndex] = true;
            return true;
        }

        public static bool CanPrestige(GameState state)
        {
            return state != null && state.totalEarned >= GameCatalog.PrestigeThresholdEarned;
        }

        public static double GetNextPrestigeBonus(GameState state)
        {
            if (!CanPrestige(state))
            {
                return 0d;
            }

            double ratio = state.totalEarned / GameCatalog.PrestigeThresholdEarned;
            return Math.Max(0.5d, Math.Round(Math.Log10(ratio) * 0.5d + 0.5d, 2));
        }

        public static bool TryPrestige(GameState state, long nowUtcTicks)
        {
            if (!CanPrestige(state))
            {
                return false;
            }

            double bonus = GetNextPrestigeBonus(state);
            int nextCount = state.prestigeCount + 1;
            double nextMult = state.prestigeMultiplier + bonus;

            var reset = GameState.CreateDefault(nowUtcTicks);
            state.money = reset.money;
            state.totalEarned = reset.totalEarned;
            state.workSkillLevel = reset.workSkillLevel;
            state.staffLevels = reset.staffLevels;
            state.assetCounts = reset.assetCounts;
            state.assetBuyAvgPrices = reset.assetBuyAvgPrices;
            state.assetCurrentPrices = reset.assetCurrentPrices;
            state.acquiredCompanies = reset.acquiredCompanies;
            state.prestigeCount = nextCount;
            state.prestigeMultiplier = nextMult;
            state.lastSavedUtcTicks = nowUtcTicks;
            return true;
        }

        public static double CalculateOfflineReward(
            GameState state,
            long nowUtcTicks,
            out long clampedSeconds,
            int maxOfflineSeconds = GameCatalog.MaxOfflineSeconds,
            double rate = GameCatalog.OfflineRewardRate)
        {
            clampedSeconds = 0;
            if (state == null || state.lastSavedUtcTicks <= 0 || nowUtcTicks <= state.lastSavedUtcTicks)
            {
                return 0d;
            }

            long elapsedSeconds = (nowUtcTicks - state.lastSavedUtcTicks) / TimeSpan.TicksPerSecond;
            if (elapsedSeconds <= 0)
            {
                return 0d;
            }

            clampedSeconds = Math.Min(elapsedSeconds, maxOfflineSeconds);
            double cps = GetIncomePerSecond(state);
            if (cps <= 0d)
            {
                return 0d;
            }

            return Math.Floor(cps * clampedSeconds * rate);
        }
    }
}
