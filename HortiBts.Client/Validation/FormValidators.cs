using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components.Forms;
public sealed class FormValidators
{
    // ================= Setup =================
    private readonly Func<string, string, string> _t; // (english, hindi) => text

    public FormValidators(Func<string, string, string> text) => _t = text;

    // ================= Constants =================
    private const long PdfMaxBytes = 2 * 1024 * 1024;

    // ================= Regexes (compiled once) =================
    private static readonly Regex EnglishRx = new(@"^[a-zA-Z\s\-'\d]+$", RegexOptions.Compiled);
    private static readonly Regex HindiRx   = new(@"^[\u0900-\u097F\s\-\d]+$", RegexOptions.Compiled);
    private static readonly Regex AddressRx = new(@"^[A-Za-z0-9 ,\-.]+$", RegexOptions.Compiled);
    private static readonly Regex WardRx    = new(@"^[0-9]{1,5}$", RegexOptions.Compiled);
    private static readonly Regex MobileRx  = new(@"^[6-9][0-9]{9}$", RegexOptions.Compiled);
    private static readonly Regex EmailRx   = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    // ================= Shared messages =================
    private static readonly (string en, string hi) AddressInvalid =
        ("Only letters, numbers, space, comma, hyphen and dot are allowed.",
         "केवल अक्षर, संख्या, स्पेस, कॉमा, हाइफ़न और डॉट मान्य हैं।");

    private static readonly (string en, string hi) MobileInvalid =
        ("Enter a valid 10 digit mobile number.",
         "10 अंकों का मान्य मोबाइल नंबर दर्ज करें।");

    // ================= Generic rule builders =================

    // Required check + regex check. Pass required: null for optional fields.
    private Func<string?, string?> Rule(
        Regex rx,
        (string en, string hi)? required,
        (string en, string hi) invalid)
    {
        return value =>
        {
            if (string.IsNullOrWhiteSpace(value))
                return required is { } r ? _t(r.en, r.hi) : null;

            return rx.IsMatch(value.Trim()) ? null : _t(invalid.en, invalid.hi);
        };
    }

    // "Must select something" rule for selects / autocompletes
    private Func<T?, string?> Required<T>(string en, string hi) =>
        value => value is null ? _t(en, hi) : null;

    // ================= Names =================
    public Func<string?, string?> EnglishName => Rule(EnglishRx,
        ("English name is required.", "अंग्रेज़ी नाम आवश्यक है।"),
        ("Only English letters are allowed.", "केवल अंग्रेज़ी अक्षर मान्य हैं।"));

    public Func<string?, string?> HindiName => Rule(HindiRx,
        ("Hindi name is required.", "हिंदी नाम आवश्यक है।"),
        ("Only Hindi characters are allowed.", "केवल हिंदी अक्षर मान्य हैं।"));

    // ================= Address =================
    public Func<string?, string?> HouseNo => Rule(AddressRx,
        ("House No. / Lane is required.", "मकान नंबर / गली भरना अनिवार्य है।"),
        AddressInvalid);

    public Func<string?, string?> WardNo => Rule(WardRx,
        ("Ward No. is required.", "वार्ड संख्या भरना अनिवार्य है।"),
        ("Ward No. must be 1-5 digits.", "वार्ड संख्या गलत है।"));

    public Func<string?, string?> Address => Rule(AddressRx,
        ("Village / City is required.", "गाँव / शहर भरना अनिवार्य है।"),
        AddressInvalid);

    // ================= Contact =================
    public Func<string?, string?> PrimaryMobile => Rule(MobileRx,
        ("Primary mobile number is required.", "मोबाइल नंबर आवश्यक है।"),
        MobileInvalid);

    // Secondary depends on the primary value, so it takes a getter
    public Func<string?, string?> SecondaryMobile(Func<string?> getPrimary)
    {
        var format = Rule(MobileRx, null, MobileInvalid); // optional

        return value =>
        {
            var error = format(value);
            if (error is not null || string.IsNullOrWhiteSpace(value)) return error;

            return value.Trim() == getPrimary()?.Trim()
                ? _t("Alternate number must differ from primary.",
                     "अन्य नंबर मुख्य नंबर से अलग होना चाहिए।")
                : null;
        };
    }

    public Func<string?, string?> Email => Rule(EmailRx,
        null, // optional
        ("Enter a valid email address.", "मान्य ईमेल पता दर्ज करें।"));

    // ================= Selects =================
    public Func<int?, string?> BenefitType =>
        Required<int?>("Benefit type is required.", "लाभ का प्रकार आवश्यक है।");

    // ================= Files =================
    // PDF (size check only)
    public Func<IBrowserFile?, string?> Pdf => file =>
    {
        if (file is null)
            return _t("PDF file is required.", "PDF फ़ाइल आवश्यक है।");

        return file.Size > PdfMaxBytes
            ? _t("File size exceeds 2MB limit.", "फ़ाइल का आकार 2MB सीमा से अधिक है।")
            : null;
    };
}