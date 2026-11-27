using System;
using System.IO;
using OfficeWorker.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OfficeWorker.Runtime
{
    public class GameManager : MonoBehaviour
    {
        public const float FeverDurationSeconds = 10f;
        public const float FeverFillPerTap = 0.05f;
        public const float FeverDecayPerSecond = 0.08f;
        public const float AutoSaveIntervalSeconds = 30f;

        private GameState state;
        private string saveFilePath;
        private bool initialized;
        private readonly System.Random rng = new System.Random();

        private float secondTickTimer;
        private float autoSaveTimer;
        private float cpsFractionBuffer;

        private float feverGauge;
        private bool isFeverActive;
        private float feverRemainingSeconds;

        private bool bonusCardActive;
        private float bonusCardSpawnTimer = 35f;
        private float bonusCardVisibleTimer;

        private double pendingOfflineReward;
        private long pendingOfflineSeconds;

        public GameState State => state;
        public float FeverGauge => feverGauge;
        public bool IsFeverActive => isFeverActive;
        public float FeverRemainingSeconds => feverRemainingSeconds;
        public bool BonusCardActive => bonusCardActive;
        public double PendingOfflineReward => pendingOfflineReward;
        public long PendingOfflineSeconds => pendingOfflineSeconds;
        public bool HasPendingOfflineReward => pendingOfflineReward > 0d;

        public event Action OnStateChanged;
        public event Action<Vector2, double, bool> OnTapFeedback;
        public event Action<double, long> OnOfflineRewardReady;
        public event Action<bool> OnBonusCardStateChanged;

        private void Awake()
        {
            if (!initialized)
            {
                string path = Path.Combine(Application.persistentDataPath, "office_worker_save.json");
                Initialize(path, DateTime.UtcNow.Ticks);
            }
        }

        public void Initialize(string customSavePath, long nowUtcTicks, bool deleteExistingSave = false)
        {
            saveFilePath = customSavePath;
            if (deleteExistingSave && !string.IsNullOrEmpty(saveFilePath))
            {
                if (File.Exists(saveFilePath)) File.Delete(saveFilePath);
                if (File.Exists(saveFilePath + ".bak")) File.Delete(saveFilePath + ".bak");
            }

            state = SaveSystem.Load(saveFilePath, nowUtcTicks);
            initialized = true;

            double reward = EconomyCalculator.CalculateOfflineReward(state, nowUtcTicks, out long elapsedSeconds);
            if (elapsedSeconds >= 60 && reward > 0d)
            {
                pendingOfflineReward = reward;
                pendingOfflineSeconds = elapsedSeconds;
                OnOfflineRewardReady?.Invoke(reward, elapsedSeconds);
            }
            else
            {
                pendingOfflineReward = 0d;
                pendingOfflineSeconds = 0;
            }

            bonusCardSpawnTimer = 35f;
            OnStateChanged?.Invoke();
        }

        private void Update()
        {
            if (!initialized || state == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            // 초당 자동 수익 누적
            double cps = EconomyCalculator.GetIncomePerSecond(state);
            if (cps > 0d)
            {
                double deltaMoney = cps * dt + cpsFractionBuffer;
                double whole = Math.Floor(deltaMoney);
                cpsFractionBuffer = (float)(deltaMoney - whole);
                if (whole > 0d)
                {
                    AddMoney(whole);
                }
            }

            // 피버 타이머 / 게이지 감쇠
            if (isFeverActive)
            {
                feverRemainingSeconds -= dt;
                feverGauge = Mathf.Clamp01(feverRemainingSeconds / FeverDurationSeconds);
                if (feverRemainingSeconds <= 0f)
                {
                    isFeverActive = false;
                    feverRemainingSeconds = 0f;
                    feverGauge = 0f;
                }
            }
            else if (feverGauge > 0f)
            {
                feverGauge = Mathf.Max(0f, feverGauge - FeverDecayPerSecond * dt);
            }

            // 1초 주기: 재테크 시세 갱신 + UI 갱신
            secondTickTimer += dt;
            if (secondTickTimer >= 1f)
            {
                secondTickTimer -= 1f;
                EconomyCalculator.TickAssetPrices(state, rng);
                OnStateChanged?.Invoke();
            }

            // 법인카드 찬스(보물거지 역할) 타이머
            UpdateBonusCardTimer(dt);

            // 30초 자동 저장
            autoSaveTimer += dt;
            if (autoSaveTimer >= AutoSaveIntervalSeconds)
            {
                autoSaveTimer = 0f;
                SaveNow();
            }

            // Android 뒤로가기 키 처리
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (HasPendingOfflineReward)
                {
                    ClaimOfflineReward();
                }
                else
                {
                    SaveNow();
                }
            }
        }

        private void UpdateBonusCardTimer(float dt)
        {
            if (bonusCardActive)
            {
                bonusCardVisibleTimer -= dt;
                if (bonusCardVisibleTimer <= 0f)
                {
                    SetBonusCardActive(false);
                    bonusCardSpawnTimer = rng.Next(35, 61);
                }
            }
            else
            {
                bonusCardSpawnTimer -= dt;
                if (bonusCardSpawnTimer <= 0f)
                {
                    SetBonusCardActive(true);
                    bonusCardVisibleTimer = 12f;
                }
            }
        }

        public void SetBonusCardActive(bool active)
        {
            if (bonusCardActive == active)
            {
                return;
            }

            bonusCardActive = active;
            if (active)
            {
                bonusCardVisibleTimer = 12f;
            }

            OnBonusCardStateChanged?.Invoke(active);
        }

        public double HandleTap(Vector2 screenPosition)
        {
            if (!initialized || state == null)
            {
                return 0d;
            }

            if (!isFeverActive)
            {
                feverGauge = Mathf.Clamp01(feverGauge + FeverFillPerTap);
                if (feverGauge >= 1f)
                {
                    isFeverActive = true;
                    feverRemainingSeconds = FeverDurationSeconds;
                }
            }

            double earned = EconomyCalculator.GetClickIncome(state, isFeverActive);
            AddMoney(earned);
            OnTapFeedback?.Invoke(screenPosition, earned, isFeverActive);
            OnStateChanged?.Invoke();
            return earned;
        }

        public bool UpgradeWorkSkill()
        {
            if (!EconomyCalculator.TryUpgradeWorkSkill(state))
            {
                return false;
            }

            OnStateChanged?.Invoke();
            return true;
        }

        public bool UpgradeStaff(int tier)
        {
            if (!EconomyCalculator.TryUpgradeStaff(state, tier))
            {
                return false;
            }

            OnStateChanged?.Invoke();
            return true;
        }

        public bool BuyAsset(int assetIndex, int quantity = 1)
        {
            if (!EconomyCalculator.TryBuyAsset(state, assetIndex, quantity))
            {
                return false;
            }

            OnStateChanged?.Invoke();
            return true;
        }

        public bool SellAsset(int assetIndex, int quantity = 1)
        {
            if (!EconomyCalculator.TrySellAsset(state, assetIndex, quantity))
            {
                return false;
            }

            OnStateChanged?.Invoke();
            return true;
        }

        public bool AcquireCompany(int companyIndex)
        {
            if (!EconomyCalculator.TryAcquireCompany(state, companyIndex))
            {
                return false;
            }

            SaveNow();
            OnStateChanged?.Invoke();
            return true;
        }

        public double ClaimBonusCard()
        {
            if (!bonusCardActive || state == null)
            {
                return 0d;
            }

            double clickPart = EconomyCalculator.GetClickIncome(state, isFeverActive) * 25d;
            double cpsPart = EconomyCalculator.GetIncomePerSecond(state) * 15d;
            double reward = Math.Floor(Math.Max(clickPart, cpsPart));

            AddMoney(reward);
            SetBonusCardActive(false);
            bonusCardSpawnTimer = rng.Next(35, 61);
            OnStateChanged?.Invoke();
            return reward;
        }

        public double ClaimOfflineReward()
        {
            if (!HasPendingOfflineReward)
            {
                return 0d;
            }

            double reward = pendingOfflineReward;
            pendingOfflineReward = 0d;
            pendingOfflineSeconds = 0;
            AddMoney(reward);
            SaveNow();
            OnStateChanged?.Invoke();
            return reward;
        }

        public bool DoPrestige()
        {
            if (!EconomyCalculator.TryPrestige(state, DateTime.UtcNow.Ticks))
            {
                return false;
            }

            isFeverActive = false;
            feverGauge = 0f;
            feverRemainingSeconds = 0f;
            cpsFractionBuffer = 0f;
            SaveNow();
            OnStateChanged?.Invoke();
            return true;
        }

        public void SaveNow()
        {
            if (initialized && state != null && !string.IsNullOrEmpty(saveFilePath))
            {
                SaveSystem.Save(state, saveFilePath, DateTime.UtcNow.Ticks);
            }
        }

        private void AddMoney(double amount)
        {
            if (amount <= 0d || double.IsNaN(amount) || double.IsInfinity(amount))
            {
                return;
            }

            state.money += amount;
            state.totalEarned += amount;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveNow();
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }
    }
}
