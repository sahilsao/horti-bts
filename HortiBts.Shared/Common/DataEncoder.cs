using System.Text;

public static class DataEncoder
{
    public static string Encode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        for (var i = 0; i < 3; i++)
            value = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

        return value;
    }

    public static bool TryDecode(string? encoded, out string value)
    {
        value = string.Empty;

        if (string.IsNullOrWhiteSpace(encoded))
            return false;

        try
        {
            var decoded = encoded;

            for (var i = 0; i < 3; i++)
                decoded = Encoding.UTF8.GetString(
                    Convert.FromBase64String(decoded));

            value = decoded;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}