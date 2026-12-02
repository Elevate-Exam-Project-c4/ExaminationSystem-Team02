namespace exam_system.Domain.Common;

public abstract class BaseEntity 
{
    public Guid Id { get; private set; }

    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DeletedAt { get; set; }

}
