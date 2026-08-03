using System.Text;

namespace UnityTimer;

public static class DigitFont
{
    private static readonly string[][] Digits =
    {
        new[] { " ██ ", "█  █", "█  █", "█  █", " ██ " }, // 0
        new[] { " █  ", "██  ", " █  ", " █  ", " █  " }, // 1
        new[] { " ██ ", "█  █", "  █ ", " █  ", "████" }, // 2
        new[] { "███ ", "   █", " ██ ", "   █", "███ " }, // 3
        new[] { "█  █", "█  █", "████", "   █", "   █" }, // 4
        new[] { "████", "█   ", "███ ", "   █", "████" }, // 5
        new[] { " ██ ", "█   ", "████", "█  █", " ██ " }, // 6
        new[] { "████", "   █", "  █ ", " █  ", " █  " }, // 7
        new[] { " ██ ", "█  █", " ██ ", "█  █", " ██ " }, // 8
        new[] { " ██ ", "█  █", " ███", "   █", " ██ " }, // 9
    };

    public static string[] Render(string text)
    {
        var rows = new string[5];
        for (int i = 0; i < 5; i++)
        {
            var sb = new StringBuilder();
            for (int c = 0; c < text.Length; c++)
            {
                if (c > 0) sb.Append(' ');
                char ch = text[c];
                if (ch >= '0' && ch <= '9') sb.Append(Digits[ch - '0'][i]);
                else sb.Append("    ");
            }
            rows[i] = sb.ToString();
        }
        return rows;
    }
}
