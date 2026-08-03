using System.Text.Json;

namespace UnityTimer;

public sealed class TimerState
{
    public long TotalSeconds { get; set; }
}

public static class TimerStore
{
    public const long SeedSeconds = 19_339_200; // 5372 часа

    public static TimerState Load(string path)
    {
        try
        {
            if (!File.Exists(path))
                return new TimerState { TotalSeconds = SeedSeconds };
            var state = JsonSerializer.Deserialize<TimerState>(File.ReadAllText(path));
            if (state is null || state.TotalSeconds < 0)
                throw new InvalidDataException("invalid state");
            return state;
        }
        catch
        {
            try
            {
                if (File.Exists(path))
                    File.Move(path, path + ".bak", true);
            }
            catch { }
            return new TimerState { TotalSeconds = 0 };
        }
    }

    public static void Save(string path, long totalSeconds)
    {
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(new TimerState { TotalSeconds = totalSeconds }));
        File.Move(tmp, path, true);
    }
}