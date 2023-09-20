using System;
using Injection;
using Project;

public sealed class DailyBonusManager
{
    public event Action OnIntervalTick;
    public event Action OnRewardClaimed;

    [Inject]
    private Context _context;

    [Inject]
    private GameConfigScriptableObject _config;

    [Inject]
    private ProjectGameModel _gameModel;

    private long _nowTimestamp;
    private long _lastFlooredTimestamp;

    private readonly int _secondsInterval;

    public int NextRewardIndex => _gameModel.DailyBonusRewardIndex;

    public DailyBonusManager(int secondsInterval)
    {
        _secondsInterval = secondsInterval;
    }

    public static long FloorTimestampSeconds(long timestamp, long seconds)
    {
        return timestamp - (timestamp % seconds);
    }

    public static long TimestampSecondsNow()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public static long LocalTimestampSecondsNow()
    {
        var ts = DateTimeOffset.UtcNow.Offset - DateTimeOffset.Now.Offset;
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds() - (long)ts.TotalSeconds;
    }

    public long GetSecondsToNextReward()
    {
        var next = _lastFlooredTimestamp + _secondsInterval;
        return next - _nowTimestamp;
    }

    public bool IsTodayRewardClaimed()
    {
        return FloorTimestampSeconds(_nowTimestamp, _secondsInterval)
            == FloorTimestampSeconds(_gameModel.DailyBonusLastClaimedTimestamp, _secondsInterval);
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

        _gameModel.DailyBonusLastClaimedTimestamp = LocalTimestampSecondsNow();
        _gameModel.DailyBonusRewardIndex =
            (_gameModel.DailyBonusRewardIndex + 1) % _config.DailyBonusRewards.Length;
        _gameModel.Save();

        OnRewardClaimed.SafeInvoke();

        return true;
    }

    public void ProcessTick()
    {
        _nowTimestamp = LocalTimestampSecondsNow();

        var flooredTimestamp = FloorTimestampSeconds(_nowTimestamp, _secondsInterval);

        if (_lastFlooredTimestamp != flooredTimestamp)
        {
            _lastFlooredTimestamp = flooredTimestamp;
            OnIntervalTick.SafeInvoke();
            //UnityEngine.Debug.Log(DateTimeOffset.FromUnixTimeSeconds(flooredTimestamp).UtcDateTime);
        }
    }
}
