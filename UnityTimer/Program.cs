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

        Console.WriteLine("TODO: main loop");
        return 0;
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