namespace SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces
{

    public interface IQueryHandler<TQuery, TData> where TQuery : class, IQuery<TData>
    {
        Task<QueryResult<TData>> Handle(TQuery query, CancellationToken cancellationToken);
    }
}
