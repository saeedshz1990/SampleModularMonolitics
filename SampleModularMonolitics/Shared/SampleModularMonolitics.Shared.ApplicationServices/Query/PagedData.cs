namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{

    /// <summary>یک صفحه از نتیجه. TotalCount فقط وقتی NeedTotalCount=true بوده مقدار دارد (وگرنه null).</summary>
    public sealed record PagedData<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int? TotalCount);
}
