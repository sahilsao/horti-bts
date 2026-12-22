using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

public interface ICaptchaService
{
    (string Id, string ImageDataUri) Create();
    bool Verify(string? id, string? text);
}

public sealed class CaptchaService(IMemoryCache cache) : ICaptchaService
{
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
    private const int Length = 6;
    private static readonly string[] Colors =
        ["#7e6fff", "#594ae2", "#4a86ff", "#3dcb6c", "#ff3f5f", "#ffb545", "#5C6BC0", "#26A69A", "#AB47BC"];

    public (string Id, string ImageDataUri) Create()
    {
        var text = new string(Enumerable.Range(0, Length)
            .Select(_ => Chars[RandomNumberGenerator.GetInt32(Chars.Length)]).ToArray());
        var id = Guid.NewGuid().ToString("N");
        cache.Set($"captcha:{id}", text, TimeSpan.FromMinutes(5));

        var svg = BuildSvg(text);
        return (id, "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg)));
    }

    // single use: the entry is removed on the first check, right or wrong
    public bool Verify(string? id, string? text)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(text)) return false;
        var key = $"captcha:{id}";
        if (!cache.TryGetValue(key, out string? expected)) return false;
        cache.Remove(key);
        return string.Equals(expected, text.Trim(), StringComparison.Ordinal);
    }

    private static string BuildSvg(string text)
    {
        var rnd = Random.Shared;
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"220\" height=\"60\">");
        for (int i = 0; i < text.Length; i++)
        {
            int x = 25 + i * 32, y = 40 + rnd.Next(-8, 8), rot = rnd.Next(-20, 20);
            sb.Append($"<text x=\"{x}\" y=\"{y}\" font-size=\"32\" font-family=\"Courier New, monospace\" font-weight=\"bold\" " +
                      $"fill=\"{Colors[rnd.Next(Colors.Length)]}\" transform=\"rotate({rot} {x} {y})\">{text[i]}</text>");
        }
        for (int i = 0; i < 8; i++)
            sb.Append($"<line x1=\"{rnd.Next(0, 200)}\" y1=\"{rnd.Next(0, 60)}\" x2=\"{rnd.Next(0, 220)}\" y2=\"{rnd.Next(0, 60)}\" " +
                      $"stroke=\"{Colors[rnd.Next(Colors.Length)]}\" stroke-width=\"2\" opacity=\"0.3\"/>");
        for (int i = 0; i < 30; i++)
            sb.Append($"<circle cx=\"{rnd.Next(0, 220)}\" cy=\"{rnd.Next(0, 60)}\" r=\"2\" " +
                      $"fill=\"{Colors[rnd.Next(Colors.Length)]}\" opacity=\"0.4\"/>");
        return sb.Append("</svg>").ToString();
    }
}