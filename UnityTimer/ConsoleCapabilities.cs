using System.Runtime.InteropServices;
using System.Text;

namespace UnityTimer;

public sealed class ConsoleCapabilities
{
    public bool Rgb { get; }
    public bool Utf8 { get; }
    public int WindowWidth { get; }
    public string Block { get; }
    public char H { get; }
    public char V { get; }
    public char TL { get; }
    public char TR { get; }
    public char BL { get; }
    public char BR { get; }

    private ConsoleCapabilities(bool rgb, bool utf8)
    {
        Rgb = rgb;
        Utf8 = utf8;
        WindowWidth = DetectWindowWidth();
        Block = utf8 ? "█" : "#";
        H = utf8 ? '═' : '-';
        V = utf8 ? '║' : '|';
        TL = utf8 ? '╔' : '+';
        TR = utf8 ? '╗' : '+';
        BL = utf8 ? '╚' : '+';
        BR = utf8 ? '╝' : '+';
    }

    public static ConsoleCapabilities Detect()
    {
        var utf8 = false;
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            utf8 = Console.OutputEncoding.CodePage == 65001;
        }
        catch { }
        return new ConsoleCapabilities(EnableVt(), utf8);
    }

    private static int DetectWindowWidth()
    {
        try
        {
            if (Console.IsOutputRedirected) return 70;
            int w = Console.WindowWidth - 1;
            return w >= 20 ? w : 70;
        }
        catch
        {
            return 70;
        }
    }

    private static bool EnableVt()
    {
        const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;
        var handle = GetStdHandle(-11); // STD_OUTPUT_HANDLE
        if (handle == IntPtr.Zero || handle == new IntPtr(-1)) return false;
        if (!GetConsoleMode(handle, out uint mode)) return false;
        return SetConsoleMode(handle, mode | ENABLE_VIRTUAL_TERMINAL_PROCESSING);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
}