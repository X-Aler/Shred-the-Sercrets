#if !PLATFORM_CRAZYGAMES
using System;
using System.Collections;
using UnityEngine;
using YG;
using YG.Utils;

namespace GamePlatform
{
    public sealed class YandexPlatformService : IPlatformService
    {
        private const float CloudIntervalSeconds = 4f;
        private bool _cloudWriteQueued;
        private bool _cloudWriterRunning;
        private string _localKey;
        private bool _rewardPending;
        private int _rewardRequest;

        public bool IsReady => YG2.isSDKEnabled && YG2.IsProgressLoaded;
        public string Language => YG2.envir?.language ?? "en";

        public void Initialize(Action ready, Action<string> error)
        {
            if (IsReady)
            {
                ready();
                return;
            }

            YG2.sendMessage.StartCoroutine(WaitForProgress(ready, error));
        }

        private IEnumerator WaitForProgress(Action ready, Action<string> error)
        {
            bool reportedFailure = false;
            while (!IsReady)
            {
                if (!YG2.isSDKEnabled || !YG2.HasProgressLoadFailed)
                {
                    yield return null;
                    continue;
                }

                if (!reportedFailure)
                {
                    error("Yandex progress could not be loaded. Retrying before starting gameplay.");
                    reportedFailure = true;
                }

                yield return new WaitForSecondsRealtime(10f);
                if (YG2.HasProgressLoadFailed) YG2.LoadCloud();
            }

            ready();
        }

        public PlayerProgress LoadProgress()
        {
            if (!Application.isEditor)
            {
                // The plugin's default local key is shared by every account in the browser.
                string playerId = YG2.player.id;
                _localKey = "shred.yandex.v1." + (string.IsNullOrEmpty(playerId) ? "unauthorized" : playerId);
                RestoreNewerLocalSave();
            }

            return new PlayerProgress
            {
                coins = YG2.saves.coins,
                upgradeLevels = YG2.saves.upgradeLevels == null
                    ? new int[6]
                    : (int[])YG2.saves.upgradeLevels.Clone()
            };
        }

        private void RestoreNewerLocalSave()
        {
            string json = LocalStorage.GetKey(_localKey);
            if (string.IsNullOrEmpty(json)) return;

            SavesYG local;
            try
            {
                local = JsonUtility.FromJson<SavesYG>(json);
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("Invalid local Yandex save. Keeping the SDK progress.");
                return;
            }

            if (local == null || local.idSave <= YG2.saves.idSave || local.coins < 0 ||
                local.upgradeLevels == null || local.upgradeLevels.Length < 6)
                return;

            YG2.saves = local;
            QueueCloudWrite();
        }

        public void SaveProgress(PlayerProgress data)
        {
            if (!IsReady) return;

            var saves = YG2.saves;
            if (saves.coins == data.coins && saves.upgradeLevels != null &&
                saves.upgradeLevels.AsSpan().SequenceEqual(data.upgradeLevels))
                return;

            saves.coins = data.coins;
            saves.upgradeLevels = (int[])data.upgradeLevels.Clone();
            if (Application.isEditor)
            {
                YG2.SaveProgress();
                return;
            }

            // Keep the entire transaction available to a reload even during the cloud cooldown.
            saves.idSave++;
            if (!LocalStorage.TrySetKey(_localKey, JsonUtility.ToJson(saves)))
                Debug.LogWarning("Local progress storage unavailable. Relying on Yandex cloud saves.");
            QueueCloudWrite();
        }

        private void QueueCloudWrite()
        {
            if (!YG2.infoYG.Storage.saveCloud) return;
            _cloudWriteQueued = true;
            if (!_cloudWriterRunning)
                YG2.sendMessage.StartCoroutine(WriteCloudProgress());
        }

        private IEnumerator WriteCloudProgress()
        {
            _cloudWriterRunning = true;
            while (_cloudWriteQueued && IsReady)
            {
                _cloudWriteQueued = false;
                bool? saved = null;
                try
                {
                    // SaveProgress increments idSave. Upload the exact revision already stored locally.
                    YG2.iPlatform.SaveCloud(success => saved = success);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    saved = false;
                }

                yield return new WaitForSecondsRealtime(CloudIntervalSeconds);
                while (!saved.HasValue) yield return null;
                if (!saved.Value) _cloudWriteQueued = true;
            }
            _cloudWriterRunning = false;
        }

        public void GameReady()
        {
            YG2.GameReadyAPI();
            YG2.StickyAdActivity(true);
        }

        public void GameplayStart() => YG2.GameplayStart();
        public void GameplayStop() => YG2.GameplayStop();

        public void ShowInterstitial(Action finished)
        {
            if (!_rewardPending) YG2.InterstitialAdvShow();
            finished?.Invoke();
        }

        public void ShowRewarded(string placement, Action<bool> finished)
        {
            if (!IsReady || _rewardPending || YG2.nowAdsShow)
            {
                finished(false);
                return;
            }

            _rewardPending = true;
            string requestId = $"{placement}-{++_rewardRequest}";
            bool rewarded = false;
            bool done = false;

            void Finish(bool success)
            {
                if (done) return;
                done = true;
                _rewardPending = false;
                YG2.onRewardAdv -= Reward;
                YG2.onErrorRewardedAdv -= Error;
                YG2.onCloseRewardedAdv -= Close;
                finished(success);
            }

            void Reward(string id)
            {
                if (id == requestId) rewarded = true;
            }

            void Error() => Finish(false);

            void Close() => Finish(rewarded);

            YG2.onCloseRewardedAdv += Close;
            YG2.onRewardAdv += Reward;
            YG2.onErrorRewardedAdv += Error;
            YG2.RewardedAdvShow(requestId);
        }
    }
}
#endif
