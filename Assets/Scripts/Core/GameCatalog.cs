namespace OfficeWorker.Core
{
    public readonly struct StaffDefinition
    {
        public readonly string Name;
        public readonly string FlavorText;
        public readonly double BaseCost;
        public readonly double CostGrowth;
        public readonly double BaseCps;
        public readonly int UnlockPrevLevel;

        public StaffDefinition(
            string name,
            string flavorText,
            double baseCost,
            double costGrowth,
            double baseCps,
            int unlockPrevLevel)
        {
            Name = name;
            FlavorText = flavorText;
            BaseCost = baseCost;
            CostGrowth = costGrowth;
            BaseCps = baseCps;
            UnlockPrevLevel = unlockPrevLevel;
        }
    }

    public readonly struct AssetDefinition
    {
        public readonly string Name;
        public readonly double BasePrice;
        public readonly double MinPriceRatio;
        public readonly double MaxPriceRatio;
        public readonly double DriftPerSec;
        public readonly double Volatility;

        public AssetDefinition(
            string name,
            double basePrice,
            double minPriceRatio,
            double maxPriceRatio,
            double driftPerSec,
            double volatility)
        {
            Name = name;
            BasePrice = basePrice;
            MinPriceRatio = minPriceRatio;
            MaxPriceRatio = maxPriceRatio;
            DriftPerSec = driftPerSec;
            Volatility = volatility;
        }
    }

    public readonly struct CompanyDefinition
    {
        public readonly string Name;
        public readonly string BonusText;
        public readonly double Cost;
        public readonly double IncomeMultiplier;

        public CompanyDefinition(string name, string bonusText, double cost, double incomeMultiplier)
        {
            Name = name;
            BonusText = bonusText;
            Cost = cost;
            IncomeMultiplier = incomeMultiplier;
        }
    }

    public static class GameCatalog
    {
        public const int LevelsPerRank = 10;
        public const double PrestigeThresholdEarned = 1_000_000_000d; // 10억원
        public const int MaxOfflineSeconds = 28800; // 8시간
        public const double OfflineRewardRate = 0.5d;

        public static readonly string[] RankNames =
        {
            "인턴",
            "사원",
            "대리",
            "과장",
            "차장",
            "부장",
            "이사",
            "대표이사"
        };

        public static readonly StaffDefinition[] StaffDefinitions =
        {
            new StaffDefinition("열정페이 인턴", "커피 타기와 복사 마스터", 1_500d, 1.15d, 120d, 0),
            new StaffDefinition("눈치빠른 신입", "카톡 답장 0.3초 컷", 18_000d, 1.15d, 1_100d, 10),
            new StaffDefinition("만능 김대리", "엑셀 VLOOKUP 장인", 220_000d, 1.16d, 12_500d, 10),
            new StaffDefinition("야근요정 박과장", "포괄임금제의 산증인", 3_200_000d, 1.16d, 150_000d, 10),
            new StaffDefinition("커피수혈 개발자", "아메리카노를 코드로 변환", 48_000_000d, 1.17d, 1_900_000d, 10),
            new StaffDefinition("PPT장인 팀장", "한 장으로 임원 설득", 750_000_000d, 1.17d, 25_000_000d, 10),
            new StaffDefinition("초지능 AI 비서", "회의록·보고서 1초 생성", 12_000_000_000d, 1.18d, 360_000_000d, 10),
            new StaffDefinition("낙하산 전무이사", "존재만으로 매출 급상승", 220_000_000_000d, 1.18d, 5_500_000_000d, 10)
        };

        public static readonly AssetDefinition[] AssetDefinitions =
        {
            new AssetDefinition("청년 적금", 50_000d, 0.98d, 1.50d, 0.004d, 0.008d),
            new AssetDefinition("국장 우량주", 500_000d, 0.70d, 2.20d, 0.006d, 0.030d),
            new AssetDefinition("미장 빅테크", 5_000_000d, 0.65d, 3.00d, 0.009d, 0.045d),
            new AssetDefinition("도지 밈코인", 20_000_000d, 0.30d, 5.00d, 0.012d, 0.110d),
            new AssetDefinition("역세권 오피스텔", 250_000_000d, 0.85d, 2.80d, 0.010d, 0.025d),
            new AssetDefinition("강남 꼬마빌딩", 5_000_000_000d, 0.90d, 3.50d, 0.012d, 0.020d)
        };

        public static readonly CompanyDefinition[] CompanyDefinitions =
        {
            new CompanyDefinition("사내 커피 트럭", "전 수익 x1.5", 10_000_000d, 1.5d),
            new CompanyDefinition("인디 게임 스튜디오", "전 수익 x2", 300_000_000d, 2.0d),
            new CompanyDefinition("유니콘 스타트업", "전 수익 x3", 10_000_000_000d, 3.0d),
            new CompanyDefinition("국내 10대 대기업", "전 수익 x5", 500_000_000_000d, 5.0d),
            new CompanyDefinition("글로벌 테크 그룹", "전 수익 x10", 25_000_000_000_000d, 10.0d)
        };
    }
}
