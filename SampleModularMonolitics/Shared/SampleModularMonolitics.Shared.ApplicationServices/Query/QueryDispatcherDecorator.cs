using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{
    /// <summary>
    /// پایه Decoratorهای Query. Dispatcher بعدی در سازنده داده می‌شود و تغییر نمی‌کند؛
    /// ترتیب زنجیره یک‌جا در ثبت DI نوشته می‌شود (بدون Order و Setter).
    /// </summary>
    public abstract class QueryDispatcherDecorator(IQueryDispatcher inner) : IQueryDispatcher
    {
        protected IQueryDispatcher Inner { get; } = inner;

        public abstract Task<QueryResult<TData>> Execute<TQuery, TData>(TQuery query, CancellationToken cancellationToken = default)
            where TQuery : class, IQuery<TData>;
    }
}
