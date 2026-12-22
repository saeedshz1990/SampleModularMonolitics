using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.ValueObjects;

namespace SampleModularMonolitics.Shared.Domain.Entities
{

    /// <summary>
    /// پایه مشترک همه موجودیت‌ها، با نوع کلید دلخواه (long، int، short، Guid).
    /// - Id فقط برای دیتابیس و داخل ماژول است. هر ارتباط بیرونی (API، Contracts، رویداد) با BusinessId.
    /// - TenantId، زمان‌ها، کاربر و RowVersion را Interceptor در Infrastructure پر می‌کند، نه کد دامنه.
    /// - در EF Core، Lazy Loading Proxies را فعال نکنید (GetType() در برابری استفاده می‌شود).
    /// </summary>
    public abstract class BaseEntity<TKey> : IEquatable<BaseEntity<TKey>>, ITenantScoped, IAuditable, ISoftDeletable
        where TKey : struct, IEquatable<TKey>
    {
        public TKey Id { get; private set; }

        public BusinessId BusinessId { get; private set; } = BusinessId.New();

        public Guid TenantId { get; private set; }

        public DateTimeOffset InsertedAt { get; private set; }
        public DateTimeOffset? UpdatedAt { get; private set; }
        public Guid? InsertedBy { get; private set; }
        public Guid? UpdatedBy { get; private set; }

        public bool IsDeleted { get; private set; }

        /// <summary>کنترل تغییر هم‌زمان (Optimistic Concurrency)؛ پیکربندی در Infrastructure.</summary>
        public byte[] RowVersion { get; private set; } = [];

        /// <summary>هنوز کلید ندارد. برای کلیدهای تولیدشده توسط برنامه معنا ندارد.</summary>
        public bool IsTransient => Id.Equals(default);

        /// <summary>برای ORM و کلیدهایی که دیتابیس می‌سازد.</summary>
        protected BaseEntity() { }

        /// <summary>برای کلیدهایی که برنامه می‌سازد (مثل Guid ترتیبی).</summary>
        protected BaseEntity(TKey id)
        {
            if (id.Equals(default))
                throw new ArgumentException("Entity key must not be the default value.", nameof(id));

            Id = id;
        }

        /// <summary>حذف نرم؛ قوانین حذف را Aggregate در متد Delete خودش بررسی کند و بعد این را صدا بزند.</summary>
        protected void MarkAsDeleted() => IsDeleted = true;

        #region Equality
        public bool Equals(BaseEntity<TKey>? other) =>
            other is not null
            && GetType() == other.GetType()
            && BusinessId == other.BusinessId;

        public override bool Equals(object? obj) => Equals(obj as BaseEntity<TKey>);

        public override int GetHashCode() => HashCode.Combine(GetType(), BusinessId);

        public static bool operator ==(BaseEntity<TKey>? left, BaseEntity<TKey>? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(BaseEntity<TKey>? left, BaseEntity<TKey>? right) => !(left == right);
        #endregion
    }

    /// <summary>میان‌بر برای حالت رایج: کلید long که دیتابیس می‌سازد.</summary>
    public abstract class BaseEntity : BaseEntity<long>
    {
        protected BaseEntity() { }
    }
}
