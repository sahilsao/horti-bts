using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using SkiaSharp;

public sealed class CaptchaService(IMemoryCache cache)
{
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
    private const int Length = 6;
    private static readonly string[] Colors =
        ["#7e6fff", "#594ae2", "#4a86ff", "#3dcb6c", "#ff3f5f", "#ffb545", "#5C6BC0", "#26A69A", "#AB47BC"];
    private static readonly SKTypeface Typeface = LoadFont();

    public (string Id, string ImageDataUri) Create()
    {
        var text = new string(Enumerable.Range(0, Length)
            .Select(_ => Chars[RandomNumberGenerator.GetInt32(Chars.Length)]).ToArray());
        var id = Guid.NewGuid().ToString("N");
        cache.Set($"captcha:{id}", text, TimeSpan.FromMinutes(5));

        return (id, "data:image/png;base64," + Convert.ToBase64String(BuildPng(text)));
    }

    public void Restore(string id, string text) =>
        cache.Set($"captcha:{id}", text.Trim(), TimeSpan.FromMinutes(2));

    // single use: the entry is removed on the first check, right or wrong
    public bool Verify(string? id, string? text)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(text)) return false;
        var key = $"captcha:{id}";
        if (!cache.TryGetValue(key, out string? expected)) return false;
        cache.Remove(key);
        return string.Equals(expected, text.Trim(), StringComparison.Ordinal);
    }

    private static SKTypeface LoadFont()
    {
        using var stream = typeof(CaptchaService).Assembly.GetManifestResourceStream("captcha.ttf")
            ?? throw new InvalidOperationException("Captcha font not found.");
        return SKTypeface.FromStream(stream)
            ?? throw new InvalidOperationException("Captcha font is invalid.");
    }

    private static byte[] BuildPng(string text)
    {
        var rnd = Random.Shared;
        using var bitmap = new SKBitmap(220, 60);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);

        using var font = new SKFont(Typeface, 32);
        using var paint = new SKPaint { IsAntialias = true, StrokeWidth = 2 };

        for (int i = 0; i < text.Length; i++)
        {
            int x = 15 + i * 32, y = 40 + rnd.Next(-8, 8);
            paint.Color = SKColor.Parse(Colors[rnd.Next(Colors.Length)]);
            canvas.Save();
            canvas.RotateDegrees(rnd.Next(-20, 20), x, y);
            canvas.DrawText(text[i].ToString(), x, y, SKTextAlign.Left, font, paint);
            canvas.Restore();
        }

        for (int i = 0; i < 8; i++)
        {
            paint.Color = SKColor.Parse(Colors[rnd.Next(Colors.Length)]).WithAlpha(120);
            canvas.DrawLine(rnd.Next(220), rnd.Next(60), rnd.Next(220), rnd.Next(60), paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}