namespace SampleModularMonolitics.Shared.Domain.Common
{

    /// <summary>
    /// یکسان‌سازی متن فارسی. بدون آن، «۱۲۳» و «123» یا «كتاب» (ک عربی) و «کتاب» دو مقدار متفاوت حساب می‌شوند
    /// و جست‌وجو، یکتایی و اعتبارسنجی خراب می‌شود.
    /// </summary>
    public static class PersianTextNormalizer
    {
        /// <summary>ارقام فارسی (۰-۹) و عربی (٠-٩) را به ارقام انگلیسی تبدیل می‌کند.</summary>
        public static string NormalizeDigits(string? input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return string.Create(input.Length, input, static (span, source) =>
            {
                for (var i = 0; i < source.Length; i++)
                {
                    var c = source[i];
                    span[i] = c switch
                    {
                        >= '\u06F0' and <= '\u06F9' => (char)('0' + (c - '\u06F0')),
                        >= '\u0660' and <= '\u0669' => (char)('0' + (c - '\u0660')),
                        _ => c,
                    };
                }
            });
        }

        /// <summary>«ي» و «ى» عربی را به «ی» و «ك» عربی را به «ک» فارسی تبدیل می‌کند.</summary>
        public static string NormalizeLetters(string? input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input.Replace('\u064A', '\u06CC').Replace('\u0649', '\u06CC').Replace('\u0643', '\u06A9');
        }
    }
}
