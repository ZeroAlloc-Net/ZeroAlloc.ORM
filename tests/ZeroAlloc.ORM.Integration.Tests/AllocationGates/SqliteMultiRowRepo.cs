using System.Data.Async;
using ZeroAlloc.ORM;

namespace ZeroAlloc.ORM.Integration.Tests.AllocationGates;

// Finding 2 and 3 of the 2026-12 perf audit — the buffered list shape, sized and unsized, for
// the gates in SqliteMultiRowAllocationGateTests. The SQL matches tests/ZeroAlloc.ORM.Benchmarks.
[Dialect(SqlDialect.Sqlite)]
public sealed partial class SqliteMultiRowRepo(IAsyncDbConnection connection)
{
    // ExpectedRows is WorkloadSql.MultiRowCount; an attribute argument cannot be a runtime value.
    [Query(WorkloadSql.MultiRowRead, ExpectedRows = 200)]
    public partial Task<List<OrderRow>> GetSizedAsync(CancellationToken ct);

    [Query(WorkloadSql.MultiRowRead)]
    public partial Task<List<OrderRow>> GetUnsizedAsync(CancellationToken ct);
}
