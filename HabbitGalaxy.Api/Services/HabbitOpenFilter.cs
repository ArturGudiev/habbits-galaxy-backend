namespace HabbitGalaxy.Api.Services;

public static class HabbitOpenFilter
{
    public static bool IsOpen(int? daysToCheck, DateTimeOffset? lastCheck, DateOnly today)
    {
        if (daysToCheck is null)
        {
            return true;
        }

        if (lastCheck is null)
        {
            return true;
        }

        var lastCheckDate = DateOnly.FromDateTime(lastCheck.Value.UtcDateTime);
        var daysSinceLastCheck = today.DayNumber - lastCheckDate.DayNumber;

        return daysSinceLastCheck >= daysToCheck.Value;
    }
}
