using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SampleModularMonolitics.Shared.Domain.Exceptions
{
    /// <summary>
    /// پایه استثناهای دامنه.
    /// Message کلید ترجمه است (مثلاً "ValidationErrorIsRequire")، نه متن نهایی.
    /// قالب‌بندی متن نهایی کار لایه Application با FormatMessage است.
    /// </summary>
    public abstract partial class DomainStateException : Exception
    {
        public IReadOnlyList<string> Parameters { get; }

        protected DomainStateException(string message, params string[]? parameters) : base(message)
        {
            Parameters = parameters ?? [];
        }

        /// <summary>
        /// جای {0}، {1} و ... در قالب (متن ترجمه‌شده) پارامترها را می‌گذارد.
        /// در یک مرحله جایگزین می‌شود، پس مقدار پارامتر دوباره پردازش نمی‌شود.
        /// </summary>
        public string FormatMessage(string template)
        {
            ArgumentNullException.ThrowIfNull(template);

            return PlaceholderRegex().Replace(template, match =>
            {
                var index = int.Parse(match.Groups[1].Value);
                return index < Parameters.Count ? Parameters[index] : match.Value;
            });
        }

        [GeneratedRegex(@"\{(\d+)\}")]
        private static partial Regex PlaceholderRegex();
    }
}