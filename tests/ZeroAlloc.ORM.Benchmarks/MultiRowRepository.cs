using System.Data.Async;
using System.Runtime.CompilerServices;
using ZeroAlloc.ORM;

namespace ZeroAlloc.ORM.Benchmarks;

// ZA.ORM repository for MultiRowReadBench. One public type per file (MA0048).
[Dialect(SqlDialect.Sqlite)]
public sealed partial class MultiRowRepository(IAsyncDbConnection connection)
{
    [Query("SELECT Id, CustomerId, Total FROM Orders ORDER BY Id")]
    public partial IAsyncEnumerable<OrderRow> StreamAllAsync(
        [EnumeratorCancellation] CancellationToken ct);

    // The buffered list shape the benchmark rows measure next to the stream. ExpectedRows is
    // MultiRowReadBench.RowCount; an attribute argument cannot be a runtime value.
    [Query("SELECT Id, CustomerId, Total FROM Orders ORDER BY Id", ExpectedRows = 1000)]
    public partial Task<List<OrderRow>> GetAllSizedAsync(CancellationToken ct);

    // No ExpectedRows: from its second call the list sizes itself from the previous call's row count.
    [Query("SELECT Id, CustomerId, Total FROM Orders ORDER BY Id")]
    public partial Task<List<OrderRow>> GetAllUnsizedAsync(CancellationToken ct);
}
