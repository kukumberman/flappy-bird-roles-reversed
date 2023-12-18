using System;
using Injection;
using Project;

public sealed class DailyBonusManager
{
    public event Action OnIntervalTick;
    public event Action OnRewardClaimed;

    public event Action OnFreeRewardEnergyProduced;

    [Inject]
    private Context _context;

    [Inject]
    private GameConfigScriptableObject _config;

    [Inject]
    private ProjectGameModel _gameModel;

    private TimeIntervalSystem _timeSystem;

    private EnergySystem _freeRewardEnergySystem;

    public int NextRewardIndex => _gameModel.DailyBonusRewardIndex;

    public EnergySystem FreeRewardEnergySystem => _freeRewardEnergySystem;

    public DailyBonusManager(int secondsInterval)
    {
        _timeSystem = new TimeIntervalSystem(secondsInterval);
        _timeSystem.IntervalTickHandler = IntervalTickHandler;
    }

    public void Setup()
    {
        _timeSystem.TickNow();
        ValidateComboIfNeeded();

        var props = _config.GameSettings.FreeReward;
        var seconds = UnityEngine.Application.isEditor
            ? props.IntervalSecondsEditor
            : props.IntervalSecondsProduction;

        if (_gameModel.FreeRewardEnergyData == null)
        {
            _gameModel.FreeRewardEnergyData = new EnergyData
            {
                CurrentAmount = 0,
                LastProducedTimestamp = 0,
            };
        }

        _freeRewardEnergySystem = new EnergySystem()
        {
            MaxAmount = 1,
            DelayInSeconds = seconds,
            Data = _gameModel.FreeRewardEnergyData
        };

        _freeRewardEnergySystem.CalculateNextTimestamp();
        _freeRewardEnergySystem.TickNow(out var _);
    }

    public long GetSecondsToNextReward()
    {
        return _timeSystem.GetSecondsToNextReward();
    }

    public bool IsTodayRewardClaimed()
    {
        return TimeIntervalSystem.FloorTimestampSeconds(
                _timeSystem.NowTimestamp,
                _timeSystem.SecondsInterval
            )
            == TimeIntervalSystem.FloorTimestampSeconds(
                _gameModel.DailyBonusLastClaimedTimestamp,
                _timeSystem.SecondsInterval
            );
    }

    public bool TryClaimReward(int index)
    {
        if (IsTodayRewardClaimed())
        {
            return false;
        }

        if (index < 0 || index >= _config.DailyBonusRewards.Length)
        {
            return false;
        }

        if (index != NextRewardIndex)
        {
            return false;
        }

        var reward = _config.DailyBonusRewards[index];
        reward.Claim(_context);

        _gameModel.DailyBonusLastClaimedTimestamp = TimeIntervalSystem.LocalTimestampSecondsNow();
        _gameModel.DailyBonusRewardIndex =
            (_gameModel.DailyBonusRewardIndex + 1) % _config.DailyBonusRewards.Length;
        _gameModel.Save();

        OnRewardClaimed.SafeInvoke();

        return true;
    }

    public void ProcessTick()
    {
        _timeSystem.Tick();

        if (_freeRewardEnergySystem.TickNow(out var _))
        {
            _gameModel.Save();

            OnFreeRewardEnergyProduced.SafeInvoke();
        }
    }

    public bool IsFreeRewardAvailable()
    {
        return _freeRewardEnergySystem.Data.CurrentAmount > 0;
    }

    private void ValidateComboIfNeeded()
    {
        if (!_config.GameSettings.DailyBonus.ValidateCombo)
        {
            return;
        }

        if (IsRewardSkipped())
        {
            if (_gameModel.DailyBonusRewardIndex > 0)
            {
                UnityEngine.Debug.LogWarning("oops you skipped a reward combo");

                _gameModel.DailyBonusRewardIndex = 0;
                _gameModel.Save();
            }
        }
    }

    private bool IsRewardSkipped()
    {
        var interval = _timeSystem.SecondsInterval;
        var t1 = TimeIntervalSystem.FloorTimestampSeconds(_timeSystem.NowTimestamp, interval);
        var t2 = TimeIntervalSystem.FloorTimestampSeconds(
            _gameModel.DailyBonusLastClaimedTimestamp,
            interval
        );
        var differenceInSeconds = t1 - t2;
        return differenceInSeconds > interval;
    }

    private void IntervalTickHandler()
    {
        ValidateComboIfNeeded();

        OnIntervalTick.SafeInvoke();
    }
}
