using System;

namespace OfficeWorker.Core
{
    [Serializable]
    public class GameState
    {
        public double money;
        public double totalEarned;
        public int workSkillLevel;
        public int[] staffLevels;
        public int[] assetCounts;
        public double[] assetBuyAvgPrices;
        public double[] assetCurrentPrices;
        public bool[] acquiredCompanies;
        public int prestigeCount;
        public double prestigeMultiplier;
        public long lastSavedUtcTicks;

        public static GameState CreateDefault(long nowUtcTicks)
        {
            var state = new GameState
            {
                money = 0d,
                totalEarned = 0d,
                workSkillLevel = 1,
                staffLevels = new int[GameCatalog.StaffDefinitions.Length],
                assetCounts = new int[GameCatalog.AssetDefinitions.Length],
                assetBuyAvgPrices = new double[GameCatalog.AssetDefinitions.Length],
                assetCurrentPrices = new double[GameCatalog.AssetDefinitions.Length],
                acquiredCompanies = new bool[GameCatalog.CompanyDefinitions.Length],
                prestigeCount = 0,
                prestigeMultiplier = 1d,
                lastSavedUtcTicks = nowUtcTicks
            };
            state.Normalize();
            return state;
        }

        public void Normalize()
        {
            if (double.IsNaN(money) || double.IsInfinity(money) || money < 0d)
            {
                money = 0d;
            }

            if (double.IsNaN(totalEarned) || double.IsInfinity(totalEarned) || totalEarned < 0d)
            {
                totalEarned = 0d;
            }

            if (workSkillLevel < 1)
            {
                workSkillLevel = 1;
            }

            if (prestigeCount < 0)
            {
                prestigeCount = 0;
            }

            if (double.IsNaN(prestigeMultiplier) || double.IsInfinity(prestigeMultiplier) || prestigeMultiplier < 1d)
            {
                prestigeMultiplier = 1d;
            }

            ResizeIntArray(ref staffLevels, GameCatalog.StaffDefinitions.Length);
            ResizeIntArray(ref assetCounts, GameCatalog.AssetDefinitions.Length);
            ResizeDoubleArray(ref assetBuyAvgPrices, GameCatalog.AssetDefinitions.Length, 0d);
            ResizeDoubleArray(ref assetCurrentPrices, GameCatalog.AssetDefinitions.Length, 0d);

            for (int i = 0; i < GameCatalog.AssetDefinitions.Length; i++)
            {
                if (assetCounts[i] < 0)
                {
                    assetCounts[i] = 0;
                }

                if (double.IsNaN(assetBuyAvgPrices[i]) || double.IsInfinity(assetBuyAvgPrices[i]) || assetBuyAvgPrices[i] < 0d)
                {
                    assetBuyAvgPrices[i] = 0d;
                }

                if (double.IsNaN(assetCurrentPrices[i]) || double.IsInfinity(assetCurrentPrices[i]) || assetCurrentPrices[i] <= 0d)
                {
                    assetCurrentPrices[i] = GameCatalog.AssetDefinitions[i].BasePrice;
                }
            }

            if (acquiredCompanies == null || acquiredCompanies.Length != GameCatalog.CompanyDefinitions.Length)
            {
                var next = new bool[GameCatalog.CompanyDefinitions.Length];
                if (acquiredCompanies != null)
                {
                    Array.Copy(acquiredCompanies, next, Math.Min(acquiredCompanies.Length, next.Length));
                }

                acquiredCompanies = next;
            }
        }

        private static void ResizeIntArray(ref int[] array, int targetLength)
        {
            if (array == null || array.Length != targetLength)
            {
                var next = new int[targetLength];
                if (array != null)
                {
                    Array.Copy(array, next, Math.Min(array.Length, targetLength));
                }

                array = next;
            }

            for (int i = 0; i < targetLength; i++)
            {
                if (array[i] < 0)
                {
                    array[i] = 0;
                }
            }
        }

        private static void ResizeDoubleArray(ref double[] array, int targetLength, double defaultValue)
        {
            if (array == null || array.Length != targetLength)
            {
                var next = new double[targetLength];
                for (int i = 0; i < targetLength; i++)
                {
                    next[i] = defaultValue;
                }

                if (array != null)
                {
                    Array.Copy(array, next, Math.Min(array.Length, targetLength));
                }

                array = next;
            }
        }
    }
}
