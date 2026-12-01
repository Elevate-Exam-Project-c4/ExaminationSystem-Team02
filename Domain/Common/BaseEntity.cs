namespace exam_system.Domain.Common;

public abstract class BaseEntity<TKey> : SoftDeletableEntity
{
    public TKey Id { get; set; } = default!;
}
