using System.Diagnostics;

namespace UnityTimer;

internal static class Program
{
    public static string ProcessName = "Unity";

    public static int Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--process" && i + 1 < args.Length)
                ProcessName = args[i + 1];
            else if (args[i] == "--selftest")
                return RunSelfTests();
        }

        var dataPath = Path.Combine(AppContext.BaseDirectory, "timer.json");
        long baseTotal = TimerStore.Load(dataPath).TotalSeconds;

        try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }

        if (!IsProcessRunning(ProcessName))
        {
            Console.WriteLine($"Процесс «{ProcessName}» не запущен. Запустите из Unity или передайте --process <имя>.");
            return 0;
        }

        Console.Clear();
        var caps = ConsoleCapabilities.Detect();
        var renderer = new ScreenRenderer(Console.Out, caps);

        var started = DateTime.UtcNow;
        long lastSave = 0;
        int huePhase = 0;
        bool finalized = false;

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            TryFinalize(ref baseTotal, ref finalized, dataPath, ref started);
            Environment.Exit(0);
        };

        while (true)
        {
            long session = (long)(DateTime.UtcNow - started).TotalSeconds;

            if (!IsProcessRunning(ProcessName))
            {
                TryFinalize(ref baseTotal, ref finalized, dataPath, ref started);
                Console.WriteLine();
                Console.WriteLine($"Итог: {baseTotal / 3600} ч {baseTotal / 60 % 60} мин. Нажмите любую клавишу...");
                Console.ReadKey(true);
                return 0;
            }

            if (session - lastSave >= 60)
            {
                TimerStore.Save(dataPath, baseTotal + session);
                lastSave = session;
            }

            Console.SetCursorPosition(0, 0);
            renderer.Draw(baseTotal + session, session, StatusProvider.GetStatus((int)(session / 60)), huePhase);
            huePhase = (huePhase + 2) % 360;

            Thread.Sleep(1000);
        }
    }

    private static void TryFinalize(ref long baseTotal, ref bool finalized, string dataPath, ref DateTime started)
    {
        if (finalized) return;
        finalized = true;
        long session = (long)(DateTime.UtcNow - started).TotalSeconds;
        baseTotal += session;
        TimerStore.Save(dataPath, baseTotal);
    }

    private static bool IsProcessRunning(string name)
    {
        try { return Process.GetProcessesByName(name).Length > 0; }
        catch { return false; }
    }

    public static int RunSelfTests()
    {
        int failed = 0;

        failed += Expect("ProcessName default", ProcessName == "Unity");
        failed += Expect("status 0 min", StatusProvider.GetStatus(0) == "Только Размялся");
        failed += Expect("status 30 min", StatusProvider.GetStatus(30) == "Втянулся");
        failed += Expect("status 480 min", StatusProvider.GetStatus(480) == "Слишком много работает");

        var zero = DigitFont.Render("0");
        failed += Expect("digit font 5 rows", zero.Length == 5);
        failed += Expect("digit 0 row0", zero[0] == " ██ ");
        failed += Expect("digit 0 row1", zero[1] == "█  █");
        var three = DigitFont.Render("3");
        failed += Expect("digit 3 row4", three[4] == "███ ");
        var digits = DigitFont.Render("12");
        failed += Expect("digit separator", digits[0].Length == 4 + 1 + 4);

        var tmp = Path.Combine(Path.GetTempPath(), "ut-selftest-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            TimerStore.Save(tmp, 42);
            failed += Expect("store roundtrip", TimerStore.Load(tmp).TotalSeconds == 42);
        }
        finally { File.Delete(tmp); }

        var missing = Path.Combine(Path.GetTempPath(), "ut-missing-" + Guid.NewGuid().ToString("N") + ".json");
        failed += Expect("store seed on missing", TimerStore.Load(missing).TotalSeconds == TimerStore.SeedSeconds);

        var corrupt = Path.Combine(Path.GetTempPath(), "ut-corrupt-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(corrupt, "{not json");
            var state = TimerStore.Load(corrupt);
            failed += Expect("store corrupt -> 0", state.TotalSeconds == 0);
            failed += Expect("store corrupt -> bak", File.Exists(corrupt + ".bak"));
        }
        finally { File.Delete(corrupt); File.Delete(corrupt + ".bak"); }

        var caps = ConsoleCapabilities.Detect();
        failed += Expect("caps detect non-null", caps is not null);
        failed += Expect("caps block char set", caps!.Block.Length > 0);

        var (r1, g1, b1) = Rainbow.HsvToRgb(0, 1.0, 0.95);
        failed += Expect("hue 0 -> red", r1 == 242 && g1 == 0 && b1 == 0);
        var (r2, g2, b2) = Rainbow.HsvToRgb(120, 1.0, 0.95);
        failed += Expect("hue 120 -> green", r2 == 0 && g2 == 242 && b2 == 0);

        var sw = new StringWriter();
        var renderer = new ScreenRenderer(sw, caps, frameWidth: 70);
        renderer.Draw(totalSeconds: 19_339_200, sessionSeconds: 753, status: "Работает", huePhaseDegrees: 0);
        var lines = sw.ToString().Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        failed += Expect("draw has top border", lines[0].TrimStart().StartsWith('╔'));
        failed += Expect("draw has status", Array.Exists(lines, l => l.Contains("Работает")));
        failed += Expect("draw has year header", Array.Exists(lines, l => l.Contains("2021-2026")));
        failed += Expect("draw has session", Array.Exists(lines, l => l.Contains("00:12:33")));
        failed += Expect("draw has hours label", Array.Exists(lines, l => l.Contains("ЧАСОВ · 0 МИН")));
        failed += Expect("draw digits", lines.Any(l => l.Count(c => c == '█') >= 8));
        failed += Expect("format hours separator", ScreenRenderer.FormatHours(5372) == "5 372");
        failed += Expect("format hours short", ScreenRenderer.FormatHours(42) == "42");

        if (failed == 0)
            Console.WriteLine("All self-tests passed.");
        else
            Console.WriteLine($"{failed} self-test(s) FAILED.");
        return failed == 0 ? 0 : 1;
    }

    private static int Expect(string name, bool ok)
    {
        if (!ok) Console.WriteLine($"FAIL: {name}");
        return ok ? 0 : 1;
    }
}