using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using OfficeWorker.Core;
using OfficeWorker.Runtime;
using OfficeWorker.Runtime.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OfficeWorker.Tests.PlayMode
{
    public class GameLoopPlayModeTests
    {
        private string tempSavePath;

        [SetUp]
        public void SetUp()
        {
            tempSavePath = Path.Combine(Path.GetTempPath(), $"ow_playtest_{Guid.NewGuid():N}.json");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(tempSavePath)) File.Delete(tempSavePath);
            if (File.Exists(tempSavePath + ".bak")) File.Delete(tempSavePath + ".bak");
        }

        [UnityTest]
        public IEnumerator MainScene_FullCoreLoop_WorksWithoutErrors()
        {
            AsyncOperation loadOp = SceneManager.LoadSceneAsync("MainGame", LoadSceneMode.Single);
            Assert.NotNull(loadOp, "MainGame scene must be registered in EditorBuildSettings.");
            while (!loadOp.isDone)
            {
                yield return null;
            }

            var gm = UnityEngine.Object.FindFirstObjectByType<GameManager>();
            var hud = UnityEngine.Object.FindFirstObjectByType<MainHUDView>();
            var list = UnityEngine.Object.FindFirstObjectByType<UpgradeListView>();
            Assert.NotNull(gm);
            Assert.NotNull(hud);
            Assert.NotNull(list);

            gm.Initialize(tempSavePath, DateTime.UtcNow.Ticks, deleteExistingSave: true);

            // 1. 탭 & 피버 발동 확인 (20회 탭 -> 100% 도달)
            for (int i = 0; i < 20; i++)
            {
                gm.HandleTap(new Vector2(540f, 960f));
            }
            Assert.Greater(gm.State.money, 0d);
            Assert.IsTrue(gm.IsFeverActive);

            // 2. 업무 스킬 강화 & 팀원 채용
            Assert.IsTrue(gm.UpgradeWorkSkill());
            Assert.AreEqual(2, gm.State.workSkillLevel);

            gm.State.money = 100_000_000d;
            Assert.IsTrue(gm.UpgradeStaff(0));
            Assert.Greater(EconomyCalculator.GetIncomePerSecond(gm.State), 0d);

            // 3. 재테크 매수 & 매도
            list.SelectTab(2);
            Assert.IsTrue(gm.BuyAsset(0));
            Assert.AreEqual(1, gm.State.assetCounts[0]);
            Assert.IsTrue(gm.SellAsset(0));
            Assert.AreEqual(0, gm.State.assetCounts[0]);

            // 4. 법인카드 찬스 & 기업 인수 & 이직(프레스티지)
            list.SelectTab(3);
            gm.SetBonusCardActive(true);
            Assert.Greater(gm.ClaimBonusCard(), 0d);
            Assert.IsFalse(gm.BonusCardActive);

            Assert.IsTrue(gm.AcquireCompany(0));
            Assert.IsTrue(gm.State.acquiredCompanies[0]);

            gm.State.totalEarned = GameCatalog.PrestigeThresholdEarned;
            Assert.IsTrue(gm.DoPrestige());
            Assert.AreEqual(1, gm.State.prestigeCount);
            Assert.Greater(gm.State.prestigeMultiplier, 1d);

            // 5. 오프라인 보상 저장/복원 검증
            gm.State.staffLevels[0] = 1;
            long pastTicks = DateTime.UtcNow.AddHours(-2).Ticks;
            SaveSystem.Save(gm.State, tempSavePath, pastTicks);

            gm.Initialize(tempSavePath, DateTime.UtcNow.Ticks);
            Assert.IsTrue(gm.HasPendingOfflineReward);
            double claimed = gm.ClaimOfflineReward();
            Assert.Greater(claimed, 0d);
            Assert.IsFalse(gm.HasPendingOfflineReward);

            yield return null;
        }
    }
}
