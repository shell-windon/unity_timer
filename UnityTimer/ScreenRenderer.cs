using System.Text;

namespace UnityTimer;

public sealed class ScreenRenderer
{
    private readonly TextWriter _out;
    private readonly ConsoleCapabilities _caps;
    private readonly bool _fixedWidth;
    private int _frameWidth;

    public ScreenRenderer(TextWriter output, ConsoleCapabilities caps, int frameWidth = 70)
    {
        _out = output;
        _caps = caps;
        _frameWidth = frameWidth;
        _fixedWidth = frameWidth != 70;
    }

    public void Draw(long totalSeconds, long sessionSeconds, string status, int huePhaseDegrees)
    {
        if (!_fixedWidth) _frameWidth = _caps.WindowWidth;
        long totalHours = totalSeconds / 3600;
        long totalMinutes = totalSeconds / 60 % 60;
        var session = TimeSpan.FromSeconds(sessionSeconds);
        string digitText = FormatHours(totalHours);

        var sb = new StringBuilder();
        var left = (_frameWidth - 2) / 2;

        sb.AppendLine(HLine());
        sb.AppendLine(HeaderLine($"2021-{DateTime.Now.Year}"));

        var rows = DigitFont.Render(digitText);
        for (int r = 0; r < 5; r++)
        {
            sb.Append(_caps.V);
            var line = new StringBuilder();
            for (int i = 0; i < digitText.Length; i++)
            {
                if (i > 0) line.Append(' ');
                var row = DigitFont.Render(digitText.Substring(i, 1))[r];
                if (_caps.Rgb)
                {
                    int hue = (i * 60 + huePhaseDegrees) % 360;
                    var (rr, gg, bb) = Rainbow.HsvToRgb(hue, 1.0, 0.95);
                    line.Append(Ansi(rr, gg, bb) + row + Reset());
                }
                else
                {
                    line.Append(row);
                }
            }
            sb.Append(LeftPad(line.ToString(), left));
            sb.Append(_caps.V);
            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine(CenterLine($"ЧАСОВ · {totalMinutes} МИН"));
        sb.AppendLine();
        sb.AppendLine(CenterLine($"СЕССИЯ: {session:hh\\:mm\\:ss} · {totalMinutes} мин"));
        sb.AppendLine(CenterStatus(status, huePhaseDegrees));
        sb.AppendLine(HLine());

        _out.Write(sb.ToString());
        _out.Flush();
    }

    private string HeaderLine(string text)
    {
        var inner = _frameWidth - 2;
        int pad = Math.Max(0, inner - text.Length);
        return _caps.V + new string(' ', pad) + text + _caps.V;
    }

    private string CenterLine(string text)
    {
        var inner = _frameWidth - 2;
        int pad = Math.Max(0, (inner - VisibleLength(text)) / 2);
        return _caps.V + new string(' ', pad) + text + _caps.V;
    }

    private string CenterStatus(string status, int phase)
    {
        if (_caps.Rgb)
        {
            int hue = phase % 360;
            var (r, g, b) = Rainbow.HsvToRgb(hue, 1.0, 0.95);
            return CenterLine(Ansi(r, g, b) + $"░░░░ {status} ░░░░" + Reset());
        }
        return CenterLine($"░░░░ {status} ░░░░");
    }

    private string LeftPad(string text, int center)
    {
        int pad = Math.Max(0, center - VisibleLength(text) / 2);
        return new string(' ', pad) + text;
    }

    private static int VisibleLength(string s)
    {
        int len = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '\x1b')
            {
                while (i < s.Length && s[i] != 'm') i++;
            }
            else
            {
                len++;
            }
        }
        return len;
    }

    private string HLine()
    {
        return _caps.TL + new string(_caps.H, _frameWidth - 2) + _caps.TR;
    }

    internal static string FormatHours(long hours)
    {
        var s = hours.ToString();
        var sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            if (i > 0 && (s.Length - i) % 3 == 0) sb.Append(' ');
            sb.Append(s[i]);
        }
        return sb.ToString();
    }

    private string Ansi(int r, int g, int b) => $"\x1b[38;2;{r};{g};{b}m";

    private static string Reset() => "\x1b[0m";
}