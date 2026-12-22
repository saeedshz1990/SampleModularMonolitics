namespace SampleModularMonolitics.Shared.Domain.Common
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; }
    }
}
