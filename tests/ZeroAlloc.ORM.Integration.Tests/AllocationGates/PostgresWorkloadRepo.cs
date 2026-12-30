using System.Data.Async;
using ZeroAlloc.ORM;

namespace ZeroAlloc.ORM.Integration.Tests.AllocationGates;

// #351 — the benchmark suite's single-statement workloads, for the allocation gates in
// PostgresWorkloadAllocationGateTests. The SQL matches tests/ZeroAlloc.ORM.Benchmarks.
[Dialect(SqlDialect.PostgreSql)]
public sealed partial class PostgresWorkloadRepo(IAsyncDbConnection connection)
{
    [Query(WorkloadSql.SingleRowRead)]
    public partial Task<OrderRow?> GetByIdAsync(int id, CancellationToken ct);

    [Command(WorkloadSql.Insert)]
    public partial Task<int> InsertAsync(int id, int cust, decimal total, CancellationToken ct);

    [Query(WorkloadSql.MultiResult, Batch = BatchMode.Auto)]
    public partial Task<(OrderRow Head, IReadOnlyList<OrderLineRow> Lines)?> GetOrderWithLinesAsync(
        int id, CancellationToken ct);

    // Finding 2 and 3 of the 2026-12 perf audit — the buffered list shape, sized and unsized.
    // ExpectedRows is WorkloadSql.MultiRowCount; an attribute argument cannot be a runtime value.
    [Query(WorkloadSql.MultiRowRead, ExpectedRows = 200)]
    public partial Task<List<OrderRow>> GetSizedAsync(CancellationToken ct);

    [Query(WorkloadSql.MultiRowRead)]
    public partial Task<List<OrderRow>> GetUnsizedAsync(CancellationToken ct);
}
