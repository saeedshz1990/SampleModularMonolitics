namespace SampleModularMonolitics.Shared.ApplicationServices.Common
{
    /// <summary>
    /// ترجمه کلید پیام (مثلاً "ValidationErrorIsRequire") به قالب متنی (مثلاً "فیلد {0} الزامی است").
    /// پیاده‌سازی در Host یا Infrastructure است، تا Application به هیچ پکیج ترجمه‌ای وابسته نباشد.
    /// اگر ثبت نشود، خود کلید نمایش داده می‌شود.
    /// </summary>
    public interface IMessageTranslator
    {
        /// <returns>قالب ترجمه‌شده؛ اگر کلید پیدا نشد، همان کلید را برگردانید.</returns>
        string Translate(string key);
    }
}
