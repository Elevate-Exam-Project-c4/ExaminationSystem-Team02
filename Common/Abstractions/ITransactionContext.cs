namespace exam_system.Common.Abstractions
{
    public interface ITransactionContext
    {
        bool HasActiveTransaction { get; set; }
    }
}
