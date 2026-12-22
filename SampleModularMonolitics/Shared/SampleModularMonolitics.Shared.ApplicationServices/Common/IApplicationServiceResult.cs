namespace SampleModularMonolitics.Shared.ApplicationServices.Common
{

    public interface IApplicationServiceResult
    {
        ApplicationServiceStatus Status { get; }
        IReadOnlyList<string> Messages { get; }
        bool IsSuccess { get; }
    }
}
