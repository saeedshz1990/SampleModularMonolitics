using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.ValueObjects;
using System.Linq.Expressions;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Repository
{

    /// <summary>
    /// Repository سمت نوشتن (Command). فقط برای Aggregate Root است و فقط با BusinessId کار می‌کند
    /// (Id عددی داخل دیتابیس می‌ماند). ذخیره با IUnitOfWork.CommitAsync انجام می‌شود، نه با Repository.
    ///
    /// هر ماژول اینترفیس مخصوص خودش را می‌سازد: IPayrollRepository : ICommandRepository&lt;PayrollRun&gt;.
    /// فیلتر Tenant، Company و حذف‌شده‌ها در Infrastructure اعمال می‌شود؛ اینجا نیازی به ذکرشان نیست.
    /// </summary>
    public interface ICommandRepository<TAggregate> where TAggregate : class, IAggregateRoot
    {
        /// <summary>
        /// Aggregate را کامل (همراه Entityهای داخلی‌اش) می‌خواند، چون مرز Aggregate مرز سازگاری است.
        /// اگر Aggregate آن‌قدر بزرگ است که خواندن کاملش سنگین است، باید Aggregate را کوچک‌تر طراحی کرد.
        /// </summary>
        Task<TAggregate?> GetAsync(BusinessId id, CancellationToken cancellationToken = default);

        Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

        /// <summary>حذف؛ Infrastructure آن را به حذف نرم (IsDeleted) تبدیل می‌کند.</summary>
        void Remove(TAggregate aggregate);

        Task<bool> ExistsAsync(Expression<Func<TAggregate, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
