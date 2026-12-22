namespace SampleModularMonolitics.Shared.Domain.Entities
{

    /// <summary>
    /// موجودیت داخلی یک Aggregate (مثلاً «ردیف سند» داخل «سند حسابداری»).
    /// فقط از طریق Aggregate Root تغییر می‌کند، Repository جدا ندارد و رویداد دامنه ثبت نمی‌کند.
    /// </summary>
    public abstract class Entity<TKey> : BaseEntity<TKey> where TKey : struct, IEquatable<TKey>
    {
        protected Entity() { }

        protected Entity(TKey id) : base(id) { }
    }

    /// <summary>میان‌بر برای Entity با کلید long که دیتابیس می‌سازد.</summary>
    public abstract class Entity : Entity<long>
    {
        protected Entity() { }
    }
}
