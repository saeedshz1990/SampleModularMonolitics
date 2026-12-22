namespace SampleModularMonolitics.Shared.Domain.Common
{
    public interface IAuditable
    {
        DateTimeOffset InsertedAt { get; }
        DateTimeOffset? UpdatedAt { get; }
        Guid? InsertedBy { get; }
        Guid? UpdatedBy { get; }
    }
}
