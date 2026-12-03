using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components.Forms;

public sealed class FormValidators
{
    // ================= Setup =================
    private readonly Func<string, string, string> _t; // (english, hindi) => text

    public FormValidators(Func<string, string, string> text) => _t = text;

    private const long PdfMaxBytes = 2 * 1024 * 1024;

    // ================= Regexes =================
    private static readonly Regex EnglishRx = new(@"^[a-zA-Z\s\-'\d]+$", RegexOptions.Compiled);
    private static readonly Regex HindiRx = new(@"^[\u0900-\u097F\u200C\u200D\s\-\d]+$", RegexOptions.Compiled);
    private static readonly Regex EnglishHindiRx = new(@"^[a-zA-Z\u0900-\u097F\u200C\u200D\s\-'\d]+$", RegexOptions.Compiled);
    private static readonly Regex AddressRx = new(@"^[A-Za-z0-9 ,\-.]+$", RegexOptions.Compiled);
    private static readonly Regex WardRx = new(@"^[0-9]{1,5}$", RegexOptions.Compiled);
    private static readonly Regex MobileRx = new(@"^[6-9][0-9]{9}$", RegexOptions.Compiled);
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PincodeRx = new(@"^[1-9][0-9]{5}$", RegexOptions.Compiled);
    private static readonly Regex AccountNoRx = new(@"^[0-9]{9,17}$", RegexOptions.Compiled);
    private static readonly Regex KhasraRx = new(@"^[\u0900-\u097F0-9/]+$", RegexOptions.Compiled);



    // ================= Shared messages =================
    private static readonly (string en, string hi) AddressInvalid =
        ("Only letters, numbers, space, comma, hyphen and dot are allowed.",
         "केवल अक्षर, संख्या, स्पेस, कॉमा, हाइफ़न और डॉट मान्य हैं।");

    private static readonly (string en, string hi) MobileInvalid =
        ("Enter a valid 10 digit mobile number.",
         "10 अंकों का मान्य मोबाइल नंबर दर्ज करें।");


    // ================= Rule builder (format only) =================
    // Empty values pass; use Required="true" on the field for required-ness.
    private Func<string?, string?> Rule(Regex rx, (string en, string hi) invalid) =>
        value => string.IsNullOrWhiteSpace(value) || rx.IsMatch(value.Trim())
            ? null
            : _t(invalid.en, invalid.hi);

    // ================= Fields =================
    public Func<string?, string?> EnglishName => Rule(EnglishRx,
        ("Only English letters are allowed.", "केवल अंग्रेज़ी अक्षर मान्य हैं।"));

    public Func<string?, string?> HindiName => Rule(HindiRx,
        ("Only Hindi characters are allowed.", "केवल हिंदी अक्षर मान्य हैं।"));

    public Func<string?, string?> EnglishHindiName => Rule(EnglishHindiRx,
    ("Only English and Hindi characters are allowed.", "केवल अंग्रेज़ी और हिंदी अक्षर मान्य हैं।"));

    public Func<string?, string?> HouseNo => Rule(AddressRx, AddressInvalid);

    public Func<string?, string?> WardNo => Rule(WardRx,
        ("Ward No. must be 1-5 digits.", "वार्ड संख्या गलत है।"));

    public Func<string?, string?> Address => Rule(AddressRx, AddressInvalid);

    public Func<string?, string?> PrimaryMobile => Rule(MobileRx, MobileInvalid);

    public Func<string?, string?> SecondaryMobile(Func<string?> getPrimary)
    {
        var format = Rule(MobileRx, MobileInvalid);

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
        ("Enter a valid email address.", "मान्य ईमेल पता दर्ज करें।"));

    public Func<string?, string?> Pincode => Rule(PincodeRx,
        ("Enter a valid 6 digit pincode.", "6 अंकों का मान्य पिन कोड दर्ज करें।"));
    public Func<string?, string?> AccountNo => Rule(AccountNoRx,
        ("Account number must be 9 to 17 digits.", "खाता क्रमांक 9 से 17 अंकों का होना चाहिए।"));

    public Func<string?, string?> Khasra => Rule(KhasraRx,
        ("Only numbers, Hindi letters or '/' are allowed.",
        "खसरा नंबर में केवल संख्या, हिंदी अक्षर या '/' ही मान्य है।"));

    public Func<string?, string?> ConfirmAccountNo(Func<string?> getAccountNo)
    {
        var format = AccountNo;

        return value =>
        {
            var error = format(value);
            if (error is not null || string.IsNullOrWhiteSpace(value)) return error;

            return value.Trim() == getAccountNo()?.Trim()
                ? null
                : _t("Account numbers do not match.", "खाता क्रमांक मेल नहीं खा रहे हैं।");
        };
    }

    // PDF: size check only; no file passes
    public Func<IBrowserFile?, string?> Pdf => file =>
        file is not null && file.Size > PdfMaxBytes
            ? _t("File size exceeds 2MB limit.", "फ़ाइल का आकार 2MB सीमा से अधिक है।")
            : null;
}