using System;
using System.IO;
using NUnit.Framework;
using OfficeWorker.Core;

namespace OfficeWorker.Tests.EditMode
{
    public class SaveSystemTests
    {
        private string tempDir;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), "OfficeWorkerSaveTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void SaveAndLoad_RoundTripPreservesState()
        {
            string savePath = Path.Combine(tempDir, "save.json");
            GameState original = GameState.CreateDefault(100);
            original.money = 123_456_789d;
            original.totalEarned = 999_999_999d;
            original.workSkillLevel = 15;
            original.staffLevels[0] = 10;
            original.staffLevels[1] = 3;
            original.assetCounts[2] = 4;
            original.acquiredCompanies[0] = true;
            original.prestigeCount = 2;
            original.prestigeMultiplier = 2.5d;

            SaveSystem.Save(original, savePath, 200);
            GameState loaded = SaveSystem.Load(savePath, 300);

            Assert.AreEqual(original.money, loaded.money);
            Assert.AreEqual(original.totalEarned, loaded.totalEarned);
            Assert.AreEqual(original.workSkillLevel, loaded.workSkillLevel);
            Assert.AreEqual(10, loaded.staffLevels[0]);
            Assert.AreEqual(3, loaded.staffLevels[1]);
            Assert.AreEqual(4, loaded.assetCounts[2]);
            Assert.IsTrue(loaded.acquiredCompanies[0]);
            Assert.AreEqual(2, loaded.prestigeCount);
            Assert.AreEqual(2.5d, loaded.prestigeMultiplier);
            Assert.AreEqual(200, loaded.lastSavedUtcTicks);
        }

        [Test]
        public void Load_CorruptedPrimary_FallsBackToBackup()
        {
            string savePath = Path.Combine(tempDir, "save.json");
            GameState first = GameState.CreateDefault(100);
            first.money = 50_000d;
            SaveSystem.Save(first, savePath, 100);

            GameState second = GameState.CreateDefault(200);
            second.money = 99_000d;
            SaveSystem.Save(second, savePath, 200); // creates .bak with first (50_000d)

            File.WriteAllText(savePath, "{corrupt json!!!");
            GameState recovered = SaveSystem.Load(savePath, 300);

            Assert.AreEqual(50_000d, recovered.money);
        }

        [Test]
        public void Load_MissingFile_ReturnsDefaultState()
        {
            string savePath = Path.Combine(tempDir, "nonexistent.json");
            GameState state = SaveSystem.Load(savePath, 777);

            Assert.NotNull(state);
            Assert.AreEqual(1, state.workSkillLevel);
            Assert.AreEqual(0d, state.money);
            Assert.AreEqual(777, state.lastSavedUtcTicks);
        }
    }
}
