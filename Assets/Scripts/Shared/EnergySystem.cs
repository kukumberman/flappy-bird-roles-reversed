using System;

public struct EnergyData
{
    public int CurrentAmount;
    public long LastProducedTimestamp;
}

public sealed class EnergySystem
{
    public int MaxAmount;
    public int DelayInSeconds;

    public EnergyData Data;

    private long _nextTimestamp;
    private long _currentTimestamp;

    public int SecondsToNextClaim => (int)(_nextTimestamp - _currentTimestamp);

    public bool ConsumeNow(int amount)
    {
        return Consume(DateTime.Now, amount);
    }

    public bool TickNow(out int amountProduced)
    {
        return Tick(DateTime.Now, out amountProduced);
    }

    public bool Consume(DateTime now, int amount)
    {
        if (amount > Data.CurrentAmount)
        {
            return false;
        }

        if (Data.CurrentAmount == MaxAmount)
        {
            Data.LastProducedTimestamp = DateTimeExtensions.GetTimestamp(now);
            CalculateNextTimestamp();
        }

        Data.CurrentAmount -= amount;

        return true;
    }

    public bool Tick(DateTime now, out int amountProduced)
    {
        amountProduced = 0;

        _currentTimestamp = DateTimeExtensions.GetTimestamp(now);
        var timeDifference = _currentTimestamp - Data.LastProducedTimestamp;

        if (timeDifference <= 0)
        {
            return false;
        }

        if (Data.CurrentAmount >= MaxAmount)
        {
            return false;
        }

        amountProduced = (int)timeDifference / DelayInSeconds;

        if (amountProduced <= 0)
        {
            return false;
        }

        Data.CurrentAmount = Math.Min(MaxAmount, Data.CurrentAmount + amountProduced);
        Data.LastProducedTimestamp += amountProduced * DelayInSeconds;

        CalculateNextTimestamp();

        return true;
    }

    public void CalculateNextTimestamp()
    {
        _nextTimestamp = Data.LastProducedTimestamp + DelayInSeconds;
    }

    public static string FormatSecondsToMinutesSeconds(int seconds)
    {
        TimeSpan ts = TimeSpan.FromSeconds(seconds);
        return string.Format("{0:D2}:{1:D2}", ts.Minutes, ts.Seconds);
    }

    public static string FormatSecondsToHoursMinutesSeconds(int seconds)
    {
        TimeSpan ts = TimeSpan.FromSeconds(seconds);
        return string.Format("{0:D2}:{1:D2}:{2:D2}", ts.Hours, ts.Minutes, ts.Seconds);
    }
}

public static class DateTimeExtensions
{
    private static readonly DateTime UNIX_EPOCH = new DateTime(
        1970,
        1,
        1,
        0,
        0,
        0,
        0,
        DateTimeKind.Utc
    );

    public static long GetTimestamp(DateTime dt)
    {
        return (long)dt.Subtract(UNIX_EPOCH).TotalSeconds;
    }

    public static DateTime FromTimestamp(long timestamp)
    {
        var dt = UNIX_EPOCH;
        return dt.AddSeconds(timestamp);
    }
}
