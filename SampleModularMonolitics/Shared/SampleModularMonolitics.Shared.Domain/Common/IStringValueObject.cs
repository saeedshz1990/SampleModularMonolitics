namespace SampleModularMonolitics.Shared.Domain.Common
{
    /// <summary>
    /// Value Object ساده‌ای که با یک رشته نمایش داده می‌شود (کد ملی، شماره موبایل، شبا و ...).
    /// برای تبدیل خودکار به JSON با StringValueObjectJsonConverter استفاده می‌شود.
    /// </summary>
    public interface IStringValueObject<TSelf> where TSelf : struct, IStringValueObject<TSelf>
    {
        string Value { get; }

        static abstract TSelf Parse(string value);
    }
}
