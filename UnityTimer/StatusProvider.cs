namespace UnityTimer;

public static class StatusProvider
{
    private static readonly (int Minutes, string Text)[] Thresholds =
    {
        (30, "Только Размялся"),
        (120, "Втянулся"),
        (240, "Уже весь в проекте"),
        (360, "Работает"),
        (480, "Много работает"),
        (int.MaxValue, "Слишком много работает"),
    };

    public static string GetStatus(int sessionMinutes)
    {
        foreach (var t in Thresholds)
            if (sessionMinutes < t.Minutes)
                return t.Text;
        return Thresholds[^1].Text;
    }
}
