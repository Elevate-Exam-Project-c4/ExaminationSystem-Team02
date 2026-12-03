using exam_system.Common.Abstractions;

namespace exam_system.Common.Behaviors;

public class TransactionContext : ITransactionContext
{
    public bool HasActiveTransaction { get; set; }
}
