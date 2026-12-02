using System.Text;

public static class AadhaarEncoder
{
    public static string Encode(long aadhaarNumber)
    {
        var value = aadhaarNumber.ToString();
        for (var i = 0; i < 3; i++)
            value = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        return value;
    }

    public static bool TryDecode(string? encoded, out long aadhaarNumber)
    {
        aadhaarNumber = 0;
        if (string.IsNullOrWhiteSpace(encoded)) return false;

        try
        {
            var value = encoded;
            for (var i = 0; i < 3; i++)
                value = Encoding.UTF8.GetString(Convert.FromBase64String(value));

            return value.Length == 12 && long.TryParse(value, out aadhaarNumber);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}