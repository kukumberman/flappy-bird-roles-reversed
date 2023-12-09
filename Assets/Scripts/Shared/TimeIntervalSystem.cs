using System;

public sealed class TimeIntervalSystem
{
    public Action IntervalTickHandler;

    public long NowTimestamp;
    public long LastFlooredTimestamp;

    public readonly int SecondsInterval;

    public TimeIntervalSystem(int secondsInterval)
    {
        SecondsInterval = secondsInterval;
    }

    public long GetSecondsToNextReward()
    {
        var next = LastFlooredTimestamp + SecondsInterval;
        return next - NowTimestamp;
    }

    public void Tick()
    {
        NowTimestamp = LocalTimestampSecondsNow();

        var flooredTimestamp = FloorTimestampSeconds(NowTimestamp, SecondsInterval);

        if (LastFlooredTimestamp != flooredTimestamp)
        {
            LastFlooredTimestamp = flooredTimestamp;
            IntervalTickHandler.SafeInvoke();
        }
    }

    public void TickNow()
    {
        NowTimestamp = LocalTimestampSecondsNow();
    }

    public static long FloorTimestampSeconds(long timestamp, long seconds)
    {
        return timestamp - (timestamp % seconds);
    }

    public static long LocalTimestampSecondsNow()
    {
        var ts = DateTimeOffset.UtcNow.Offset - DateTimeOffset.Now.Offset;
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds() - (long)ts.TotalSeconds;
    }

    public static long TimestampSecondsNow()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public static string PrettyTime(double seconds)
    {
        var ts = TimeSpan.FromSeconds(seconds);
        var prettyTime = ts.ToString("c");
        return prettyTime;
    }
}
