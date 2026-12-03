namespace exam_system.Domain.Interfaces;

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTime? DeletedAt { get; set; }

    void Delete()
    {
        IsDeleted = true;
    }

    void UndoDelete()
    {
        IsDeleted = false;
        DeletedAt = null;
    }   
}
