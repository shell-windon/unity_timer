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