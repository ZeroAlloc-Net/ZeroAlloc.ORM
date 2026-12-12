# Provider quirks

ZeroAlloc.ORM is provider-agnostic at the generator level — the emit
references `IAsyncDbConnection` from [AdoNet.Async](https://github.com/MarcelRoozekrans/AdoNet.Async),
not any concrete provider type. The generated code does not branch on
provider; it does not auto-rewrite SQL; it does not normalise identifier
casing. The adopter owns the SQL string. A repository can declare the dialect
it runs against so the generator checks it against that provider at compile
time; see [Declaring the dialect](#declaring-the-dialect). This page collects
the provider-specific things adopters writing real code need to know.

The providers we exercise in CI today: **Sqlite** (the default fixture,
in-memory), **PostgreSQL** and **SQL Server** (Testcontainers in CI).
**MySQL** has notes only; its integration fixture is deferred.

## Declaring the dialect

`[Dialect(SqlDialect.X)]` tells the generator which database a repository
runs against. Put it on the repository, or on the assembly as the default for
every repository in it. The repository's own attribute wins:

```csharp
// Every repository in this project runs on PostgreSQL...
[assembly: Dialect(SqlDialect.PostgreSql)]

// ...except this one.
[Dialect(SqlDialect.SqlServer)]
public sealed partial class LegacyOrderRepository(IAsyncDbConnection connection)
{
    // ...
}
```

| `SqlDialect` | Database and provider |
|--------------|-----------------------|
| `SqlServer` | SQL Server, through Microsoft.Data.SqlClient |
| `PostgreSql` | PostgreSQL, through Npgsql |
| `Sqlite` | SQLite, through Microsoft.Data.Sqlite |
| `MySql` | MySQL, through MySqlConnector or MySql.Data |

The attribute is optional. In the generated code it changes only how each
`DbParameter.ParameterName` is spelled, the one its provider resolves most
cheaply; see [Parameter prefixes](#parameter-prefixes). It also tunes the
compile-time checks that depend on the provider:

- [ZAO015](../diagnostics/ZAO015.md): a `[Param(DbType = ...)]` that the
  dialect's provider rejects for the parameter's type, such as `DbType.Guid`
  on an `int` on SQL Server, is an error instead of a failure at run time.
- [ZAO065](../diagnostics/ZAO065.md), the warning for a `decimal` output
  without a `Scale`, is reported only on SQL Server, whose provider rounds the
  value. It is skipped on any other declared dialect.
- [ZAO069](../diagnostics/ZAO069.md): a parameter bound as a procedure's
  `RETURN` value is an error on any declared dialect other than SQL Server,
  the only database with one.

Without a declared dialect the generator reports only what fails on every
provider, plus ZAO065 as a warning, and a return-value parameter binds as
before.

Only the repository type's own attribute counts, on any of its partial
declarations. One on a base class, or on a type the repository is nested in,
does not apply to it.

## Sqlite

The default fixture provider — in-memory, AOT-friendly, snapshot-stable.

### `decimal` stored as TEXT

Sqlite does not have a native `decimal` type. The
[Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/types#decimal)
shim stores `decimal` values as TEXT (using `InvariantCulture` formatting)
and converts back through `decimal.Parse(...)` on read. The shim's
`reader.GetDecimal(ord)` works, but the conversion path allocates the
intermediate string.

For high-throughput Sqlite code, route through `[Materialize(Factory)]`
with `string` factory parameters:

```csharp
[Materialize(Factory = nameof(FromStorage))]
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money FromStorage(string amount, string currency)
        => new(decimal.Parse(amount, CultureInfo.InvariantCulture), currency);
}
```

The factory is committed to **TEXT** storage — see the Postgres note below
for what happens if you point the same factory at a NUMERIC column. The
canonical recipe lives in
[`composites.md`](composites.md#recipe-5--materializefactory-for-sqlite-decimal-as-text).

### `DateTimeOffset`, `TimeSpan` and `Guid` stored as TEXT

Sqlite has no storage class for these three types either. Microsoft.Data.Sqlite
stores them as TEXT, and a `Guid` written through an untyped `SqliteParameter`
as a 16-byte BLOB. A column read asks the provider for the type through
`GetFieldValue<T>`, which parses the stored value. A
`[Command(Kind = Scalar)]` result arrives from `ExecuteScalar` as the raw
`string` or `byte[]` instead, so the generator parses it the same way:
`DateTimeOffset.Parse` and `TimeSpan.Parse` with `InvariantCulture`,
`Guid.Parse` for TEXT, `new Guid(bytes)` for a 16-byte BLOB, and `Guid.Parse`
over the UTF-8 text of any other BLOB. A scalar
command and a row query read the same value from the same column.

A date stored as TEXT follows Microsoft.Data.Sqlite 10's time-zone handling:

| Target | TEXT value | Result |
| --- | --- | --- |
| `DateTimeOffset` | with an offset, such as `+02:00` or `Z` | that offset |
| `DateTimeOffset` | without an offset | offset zero, as `DateTimeStyles.AssumeUniversal` |
| `DateTime` | with an offset or `Z` | converted to UTC, `Kind` is `Utc` |
| `DateTime` | without an offset | as written, `Kind` is `Unspecified` |

A date can also be stored as a number, for example by SQLite's own
`julianday()` function, and a `TimeSpan` as a number of days. `ExecuteScalar`
returns a REAL as a `double` and an INTEGER as a `long`. `GetFieldValue<T>`
reads either as a Julian day number for `DateTime` and `DateTimeOffset`, and
as days for `TimeSpan`, so a scalar command does the same:

| Target | REAL or INTEGER value | Result |
| --- | --- | --- |
| `DateTime` | Julian day, rounded to the millisecond | `Kind` is `Unspecified` |
| `DateTimeOffset` | Julian day, rounded to the millisecond | offset zero |
| `TimeSpan` | days | `TimeSpan.FromDays` |

An INTEGER is a whole Julian day, which starts at noon, not a count of Unix
seconds. Read as a Julian day, a Unix timestamp lies far beyond year 9999, so
both the reader path and the scalar path throw. Convert it in SQL instead, with
`datetime(col, 'unixepoch')`.

Stored-procedure output parameters share this conversion, so the numeric arms
also apply to them on every provider: a `long` output read into a `TimeSpan` is
taken as a number of days, and a `double` or `long` read into a `DateTime` or
`DateTimeOffset` as a Julian day. The same holds for text: a `string` output, or
a scalar command on any provider whose value is text, read into a `DateTime` or
`DateTimeOffset` follows the TEXT table above.

#### `Pre10TimeZoneHandling` is not honoured on the scalar path

Before version 10, Microsoft.Data.Sqlite read these values with the machine's
local offset: a `DateTimeOffset` from TEXT without an offset, or from a Julian
day, got the local offset, and a `DateTime` from TEXT with an offset was
returned as local time with `Kind` `Local`. Version 10 keeps that behaviour
behind the `Microsoft.Data.Sqlite.Pre10TimeZoneHandling` `AppContext` switch.
Generated code cannot see which package version or switch the application
uses, so a `[Command(Kind = Scalar)]` result always follows the version 10
defaults in the tables above. With an older Microsoft.Data.Sqlite, or with the
switch on, a row query reads these values with the local offset while a scalar
command does not. A `DateTimeOffset` stored as TEXT with an explicit offset
reads the same on both paths.

### `DateOnly` and `TimeOnly` stored as TEXT

Microsoft.Data.Sqlite writes a `DateOnly` parameter as TEXT `yyyy-MM-dd` and a
`TimeOnly` as TEXT `HH:mm:ss.fffffff`, and `GetFieldValue<T>` parses them back.
A `[Command(Kind = Scalar)]` result or an output value is converted the same
way:

| Target | Stored value | Result |
| --- | --- | --- |
| `DateOnly` | TEXT | `DateOnly.Parse` with `InvariantCulture` |
| `DateOnly` | REAL or INTEGER | the date of the Julian day, as for `DateTime` above |
| `TimeOnly` | TEXT | `TimeOnly.Parse` with `InvariantCulture` |
| `TimeOnly` | REAL or INTEGER | throws, as `GetFieldValue<TimeOnly>` does |

A `DateTime` value written as `yyyy-MM-dd HH:mm:ss` does not read as a
`DateOnly` on either path, because `DateOnly.Parse` rejects the time part.
Store the date alone, or select `date(col)`.

### `CanCreateBatch = false`

The AdoNet.Async wrapper over Microsoft.Data.Sqlite reports
`CanCreateBatch = false` — Sqlite has no native batch wire protocol. This
affects `BatchMode.Auto` (the default) on multi-result-set returns:

| BatchMode | Sqlite behaviour                                                                          |
| --------- | ----------------------------------------------------------------------------------------- |
| `Auto`    | Branches on `CanCreateBatch`; falls back to single-command `;`-joined SQL with `NextResultAsync`. |
| `Always`  | Throws `NotSupportedException` at runtime — `CreateBatch()` is not implemented.           |
| `Never`   | Same as `Auto` on Sqlite, but explicit.                                                   |

Prefer `BatchMode.Auto` (the default). The fallback path is universally
supported; `Always` is only correct when you know the provider implements
`IAsyncDbBatch`. Details in
[`multi-result-set.md`](multi-result-set.md#choosing-the-dispatch-path-batchmode).

### No real stored procedures

Sqlite has no `CREATE PROCEDURE` syntax. `[StoredProcedure]` doesn't have
a meaningful target on Sqlite — there is no procedure name to call. The
closest equivalents (views, triggers, table-valued user functions) don't
route through `CommandType.StoredProcedure`.

For Sqlite, use `[Query]` (or `[Command]`) with the procedure body
inlined in the SQL string. Stored-procedure integration tests run against
the Postgres fixture; v1.0 ships no Sqlite stored-procedure path.

### `LIMIT` not `TOP`

Sqlite uses `LIMIT N` (Postgres / MySQL too), not SQL Server's
`SELECT TOP N`. Mirrors the rest of the SQL-92 family.

### Row-counted DELETE / UPDATE

Sqlite returns the rows-affected count correctly through
`ExecuteNonQueryAsync` for plain `DELETE` / `UPDATE` statements — no
special handling needed on the `[Command(Kind = NonQuery)]` path.

### `BulkInsert` parameter cap

Sqlite's default per-statement parameter cap is **999**
(`SQLITE_MAX_VARIABLE_NUMBER`). `CommandKind.BulkInsert` chunks at
`900 / placeholderCount` rows per chunk — for a 2-column INSERT that's 450
rows per chunk; for a 10-column INSERT, 90 rows. The 900-parameter budget
deliberately stays under the 999 cap so the emit works on the default
Sqlite build without needing to recompile the engine with a raised
`SQLITE_MAX_VARIABLE_NUMBER`. See
[`bulk-insert.md`](bulk-insert.md#chunking-semantics) for the chunking
behaviour and per-chunk atomicity caveat.

## PostgreSQL (Npgsql)

The primary integration target (Testcontainers fixture in CI).

### Identity returning

Use `RETURNING` on the INSERT — it's the canonical Postgres idiom and
survives transaction isolation cleanly:

```csharp
[Command("INSERT INTO orders (customer_id, total) VALUES (@customerId, @total) RETURNING id",
         Kind = CommandKind.Identity)]
public partial Task<int> InsertAsync(int customerId, decimal total, CancellationToken ct);
```

ZeroAlloc.ORM does **not** auto-append the identity suffix — you write the
`RETURNING` clause yourself. See
[`commands.md`](commands.md#provider-specific-identity-sql) for the full
table of provider-native identity idioms.

### Procedures vs functions

Postgres draws a hard line between **procedures** (introduced in PG 11,
called via `CALL`) and **functions** (called via `SELECT * FROM fn(...)`).
The two route differently through `CommandType`:

| Postgres construct          | ZA.ORM attribute                            |
| --------------------------- | ------------------------------------------- |
| Procedure (`CREATE PROCEDURE`) | `[StoredProcedure("proc_name")]`         |
| Function (`CREATE FUNCTION`)   | `[Query("SELECT * FROM fn(@arg)")]`       |
| Function with OUT params (PG 15+) | `[Query("SELECT * FROM fn(@arg)")]` — Npgsql surfaces OUT as result-set columns |

Routing a function through `[StoredProcedure]` fails at runtime: Npgsql
issues `CALL fn(...)` and Postgres rejects it (functions aren't callable
via `CALL`). The integration suite at
`tests/ZeroAlloc.ORM.Integration.Tests/Postgres/PostgresStoredProcedureTests.cs`
covers the procedure path; the function path is exercised by the regular
`[Query]` integration tests.

### PostgreSQL arrays

`T[]`, `List<T>` and `IReadOnlyList<T>` of `string`, `int`, `long`, `float`, `double` and `Guid` work as parameters and as
columns. Parameters bind as the CLR value, so Npgsql maps `string[]` to `text[]` and `Guid[]` to `uuid[]`:

```csharp
[Dialect(SqlDialect.PostgreSql)]
public sealed partial class TagRepo(IAsyncDbConnection connection)
{
    [Command("INSERT INTO tagged (id, tags) VALUES (@id, @tags)")]
    public partial Task<int> InsertAsync(Guid id, string[]? tags, CancellationToken ct);

    [Query("SELECT id, tags FROM tagged WHERE id = ANY(@ids)")]
    public partial Task<IReadOnlyList<TaggedRow>> GetByIdsAsync(List<Guid> ids, CancellationToken ct);
}
```

- `null` stores `NULL`. An empty array stores `'{}'` and `= ANY(@p)` with it matches no rows. A nullable
  column reads back `null` through an `IsDBNull` guard.
- An `IReadOnlyList<T>` that is neither a `T[]` nor a `List<T>` is copied to an array before binding,
  because Npgsql does not bind an arbitrary `IReadOnlyList<T>` as an array.
- A `float[]` parameter binds as `real[]` and a `double[]` as `double precision[]`. pgvector can cast a
  `float[]` with `@embedding::vector`. Columns read back as `float[]` and `double[]`, not widened.
- Columns read with `GetFieldValue<T[]>`; a `List<T>` column wraps that array in a new `List<T>`.
- `[Query] Task<T[]>` returns a single array column, and `[Command(Kind = CommandKind.Scalar)]` can
  return `Task<T[]>` too.
- Output parameters of array type are not supported (ZAO022).
- The project must reference Npgsql, otherwise the build reports ZAO082. No other provider can bind a CLR array.
- The generator never references Npgsql. The AOT smoke project (`tests/ZeroAlloc.ORM.AotSmoke`) publishes
  array parameter and column code with `PublishAot` and zero trim or AOT warnings. It also runs it
  against a server when `ZAORM_AOT_PG` holds a connection string. CI sets it, against a postgres:18 service,
  so the slim data source path with `EnableArrays()` runs under NativeAOT there.

A connection built from `NpgsqlSlimDataSourceBuilder` registers no optional type handlers. Call
`EnableArrays()` on it, or Npgsql throws at the first array parameter or column:

```csharp
var dataSource = new NpgsqlSlimDataSourceBuilder(connectionString).EnableArrays().Build();
await using var connection = dataSource.CreateConnection();
```

A full `NpgsqlConnection` needs nothing extra.

### PostgreSQL jsonb

Npgsql sends a plain `string` parameter as `text`, and Postgres refuses `text` for a `jsonb` column
(42804). `[Json]` marks a string as a JSON document, and the generated binding sets
`NpgsqlDbType.Jsonb`, so the SQL needs no `::jsonb` cast:

```csharp
[Dialect(SqlDialect.PostgreSql)]
public sealed partial class DocumentRepo(IAsyncDbConnection connection)
{
    [Command("INSERT INTO documents (id, body, note) VALUES (@id, @body, @note)")]
    public partial Task<int> InsertAsync(Guid id, [Json] string body, [Json] string? note, CancellationToken ct);

    [Query("SELECT id, body, note FROM documents WHERE id = @id")]
    public partial Task<DocumentRow?> GetAsync(Guid id, CancellationToken ct);
}

public sealed record DocumentRow(Guid Id, [Json] string Body, [Json] string? Note);
```

- `[Json]` is valid on `string` and `string?` method parameters, record and constructor parameters,
  composite members and bulk-insert row properties. On a positional record, `[Json]` marks the
  constructor parameter and `[property: Json]` marks the property; either works.
- `null` stores SQL `NULL`. The JSON literal `null` (the string `"null"`) is a value, not SQL `NULL`.
- Columns read back with the normal string reader. `jsonb` normalises whitespace and key order, so
  the text read back can differ from the text stored.
- A document that is not valid JSON makes Postgres throw a `PostgresException` with SQLSTATE `22P02`.
- The project must reference Npgsql, otherwise ZAO082. Any type other than `string` reports ZAO083.
- `[Json]` takes precedence over a `[Param]` DbType on Npgsql: the DbType is set first and the jsonb type
  after it, so the parameter goes out as jsonb.
- On other providers the Npgsql type test falls through and the string binds as plain text, so the same
  repository shape works against a `TEXT` column on Sqlite.
- Reads and writes work on a full `NpgsqlConnection` and on a slim data source. The integration tests
  build the slim source with `EnableArrays()` only, and jsonb strings needed no further builder call.
  The AOT smoke project covers it under `PublishAot`.

### NUMERIC handling

Postgres has a native `NUMERIC` type that maps to CLR `decimal` directly —
`reader.GetDecimal(ord)` is the right read accessor; no factory needed.
The composite recipe (`Money(decimal, string)`) works out of the box
against NUMERIC columns. See
[`composites.md`](composites.md#provider-quirks).

**Caveat: factory parameters must match the column wire type.** A
`[Materialize(Factory)]` factory with a `string amountText` parameter
requires a **TEXT** column on Postgres. Pointing the same factory at a
NUMERIC column throws:

```
InvalidCastException: Reading as 'System.String' is not supported for
fields having DataTypeName 'numeric'
```

This is locked behaviour, codified by
`PostgresMaterializeFactoryTests.Factory_with_string_param_against_NUMERIC_column_throws_InvalidCastException`
in the integration suite. The factory pattern is storage-type-coupled by
design: the column type must match the factory parameter type. Choose
TEXT if you want the factory; choose NUMERIC + plain composite ctor if
you want the native conversion.

### Identifier folding

Unquoted identifiers fold to lowercase server-side
(`SELECT Id FROM Orders` becomes `SELECT id FROM orders` at the server).
For domain-entity reads (name-based binding via
`reader.GetOrdinal("Id")`), this usually still works because Npgsql
returns the unquoted column name lowercased — `GetOrdinal("Id")` matches
case-insensitively in Npgsql.

If your DDL declared `CREATE TABLE Orders ("Id" INTEGER ...)` (quoted to
preserve casing), you must quote in every SELECT too: `SELECT "Id" FROM ...`.
Otherwise the unquoted reference `SELECT Id` looks for a column literally
named `id` and fails with `column "id" does not exist`.

The same folding rule applies to stored-procedure parameter names — keep
the C# parameter casing and the Postgres procedure parameter casing
consistent (lowercase is the safe default).

### Parameter prefix normalisation

Npgsql accepts both `@name` and `:name` placeholders in the SQL and stores
each parameter's name with a leading `@` or `:` trimmed, so a bare
`ParameterName` binds either form, and is the one Npgsql need not trim. For `CommandType.StoredProcedure`
Npgsql writes the `CALL` itself with named arguments, `"name" := $1`, again
from the trimmed name. See [Parameter prefixes](#parameter-prefixes).

### Date and time outputs

A stored-procedure output and a `[Command(Kind = Scalar)]` result arrive as
the column's default CLR type, not the type you asked for. Npgsql's defaults
for three temporal types differ from the tuple field or return type they
usually map to, so the generator converts them to the value a column read
would produce:

| Postgres type | Npgsql returns | Read as | Conversion |
|---------------|----------------|---------|------------|
| `timestamptz` | UTC `DateTime` | `DateTimeOffset` | The same instant, offset `+00:00`; the local offset under the legacy switch |
| `time` | `TimeOnly` | `TimeSpan` | The time of day |
| `date` | `DateOnly` | `DateTime` | Midnight, `DateTimeKind.Unspecified` |

Under Npgsql's legacy timestamp switch, `Npgsql.EnableLegacyTimestampBehavior`,
a `timestamptz` comes back as a local `DateTime` instead. The conversion keeps
the instant and gives the `DateTimeOffset` the machine's local offset rather
than `+00:00`.

An `interval` output comes back as `TimeSpan` already, including values of a
day or more. A `timestamp` output read as `DateTimeOffset` throws
`InvalidCastException`, as a `timestamp` column does: without a time zone it
names no instant.

An **InputOutput** `TimeSpan` sends its initial value before execute, unlike
a pure `OUT` parameter. Against an `interval`, the generator leaves `DbType`
unset for that one case (#255) so Npgsql infers `NpgsqlDbType.Interval` from
the value, rather than the `DbType.Time` an output otherwise declares — `time`
rejects 24 hours or more with `22008: time out of range`. An `[Param(DbType =
...)]` override still applies if you need one. `TimeOnly` keeps declaring
`DbType.Time` on InputOutput: it cannot exceed 24 hours by construction, so
the `interval` ceiling that motivates leaving `TimeSpan` unset does not apply.

An **InputOutput** `DateTimeOffset` against `timestamptz` has a narrower rule
that ZA.ORM does not work around: Npgsql only writes an offset of zero
(UTC). A non-zero offset throws `InvalidCastException` ("Could not bind
parameter ..."), whose inner `ArgumentException` from Npgsql's own converter
says "only offset 0 (UTC) is supported" — convert to UTC with
`stamp.ToUniversalTime()` before passing it as an INOUT argument.

A `DateOnly` or `TimeOnly` tuple field or return type needs no conversion: it
is the type Npgsql returns for `date` and `time`. SQL Server returns a `date`
as `DateTime` and a `time` as `TimeSpan` instead, so there the generator
converts them to `DateOnly` and `TimeOnly`. A `DateTime` with a time of day,
such as a `datetime2` value, throws `InvalidCastException` when read as
`DateOnly` rather than losing the time, and a `TimeSpan` outside a single day
throws when read as `TimeOnly`.

### `BulkInsert` parameter cap

Postgres' per-statement parameter cap is **65535** (an `int16` index on
the wire protocol). `CommandKind.BulkInsert`'s 900-parameter budget leaves
significant headroom: for a 2-column INSERT, ZA.ORM chunks at 450 rows
where Postgres would happily accept ~32k. Chunking therefore rarely fires
for typical schemas, and when it does it's a conservative-by-design
choice (the budget is portable across all four providers, not Postgres-
tuned). A provider-aware chunk size that reads the cap from the
connection is a backlog item. See
[`bulk-insert.md`](bulk-insert.md#per-provider-notes) for the full
per-provider table.

## SQL Server

Notes only — no integration fixture in v1.0. Snapshot tests cover the
emit shape against the SqlClient API surface.

### Identity capture

Two canonical idioms, both supported as plain `[Command(Kind = Identity)]`:

```csharp
// 1) SCOPE_IDENTITY() — session-scoped, the conventional choice.
[Command("INSERT INTO Orders (CustomerId, Total) VALUES (@cust, @total); SELECT SCOPE_IDENTITY()",
         Kind = CommandKind.Identity)]
public partial Task<int> InsertScopeAsync(int cust, decimal total, CancellationToken ct);

// 2) OUTPUT INSERTED.Id — survives triggers; cleaner under transaction isolation.
[Command("INSERT INTO Orders (CustomerId, Total) OUTPUT INSERTED.Id VALUES (@cust, @total)",
         Kind = CommandKind.Identity)]
public partial Task<int> InsertOutputAsync(int cust, decimal total, CancellationToken ct);
```

Prefer `OUTPUT INSERTED.Id` when triggers, replication, or composite-key
scenarios are in play — it returns the actual inserted row's id, not the
last-scoped identity of the session.

### `RETURN value` from sprocs

SQL Server sprocs can return an `int` via the `RETURN value` statement,
alongside any result sets. ZeroAlloc.ORM **discards** the return value by
default. To capture it, add an `int` or `int?` tuple field named after the
conventional `RETURN_VALUE` parameter:

```csharp
[StoredProcedure("usp_DoWork")]
public partial Task<(WorkResult Result, int RETURN_VALUE)> DoWorkAsync(
    int input, int RETURN_VALUE, CancellationToken ct);
```

The generator binds `RETURN_VALUE` as a `Direction = ReturnValue`
parameter, which SqlClient does not send to the procedure, and reads the
procedure's `RETURN` value into the tuple after the result sets are
drained. `[Param(Direction = ParameterDirection.ReturnValue)]` does the same
for a parameter of any name. See
[Return values](stored-procedures.md#return-values) for the rules and
diagnostics.

PostgreSQL procedures have no `RETURN` value. Npgsql leaves a
`ReturnValue` parameter out of the `CALL` and never sets it, so the
generated method throws `ZeroAllocOrmMaterializationException` there
instead of returning `0`.

### `OUTPUT INSERTED.X` vs output parameters

`OUTPUT INSERTED.X` is a **result-set-producing clause** on `INSERT` /
`UPDATE` / `DELETE` — it returns rows, not output parameters. Pair it with:

- `[Command(Kind = Identity)]` for a single id (single-column OUTPUT).
- `[Query]` for multi-column OUTPUT (returns a row or list).

It is NOT routed through `Direction = Output` parameters — that path is
for procedural `OUTPUT @param` declarations in `CREATE PROCEDURE` bodies.
See [`stored-procedures.md`](stored-procedures.md#provider-quirks).

### Stored-procedure conventions

`[StoredProcedure("usp_X")]` emits the canonical SqlClient EXEC pattern
(`CommandText = "usp_X"`, `CommandType = StoredProcedure`). Parameters
bind by name; output parameters surface through the named-tuple
convention. The named-tuple convention is identical across providers
because the abstraction lives at the ADO.NET surface.

### `BulkInsert` parameter cap

SQL Server's per-statement parameter cap is **2100**.
`CommandKind.BulkInsert`'s 900-parameter budget stays well under this:
for a 2-column INSERT, ZA.ORM chunks at 450 rows where SqlClient would
accept ~1050. Chunking is conservative on SQL Server by design — the
budget is portable across all four providers, not SQL-Server-tuned.
SQL Server is snapshot-only in the v1.3 integration suite; raise a
backlog item if you measure the extra round-trips on a high-cap
provider hurting throughput. See
[`bulk-insert.md`](bulk-insert.md#per-provider-notes) for the full
per-provider table.

## MySQL

Notes only — no integration fixture in v1.0. Snapshot tests cover the
emit shape against the MySql.Data / MySqlConnector API surface.

### Identity capture

```csharp
[Command("INSERT INTO Orders (CustomerId, Total) VALUES (@cust, @total); SELECT LAST_INSERT_ID()",
         Kind = CommandKind.Identity)]
public partial Task<int> InsertAsync(int cust, decimal total, CancellationToken ct);
```

`LAST_INSERT_ID()` is connection-scoped (same semantics as Sqlite's
`last_insert_rowid()` and SQL Server's `SCOPE_IDENTITY()`). The ;-joined
statement form is supported by both MySql.Data and MySqlConnector.

### Stored procedures via `CALL`

MySQL stored procedures use `CALL proc_name(...)` and expose output
parameters through `Parameter.Direction = Output`. The generator's
named-tuple convention works the same way as on SQL Server / Postgres —
see [`stored-procedures.md`](stored-procedures.md#recipe-2--sproc-with-output-parameters).

### Charset / collation

The default `utf8mb4` charset is universally safe. Older `utf8` (3-byte)
columns truncate 4-byte sequences (emoji, supplementary-plane glyphs).
This is a schema-design concern, not a ZA.ORM concern — the generator
emits a single `reader.GetString(ord)` regardless. If you need
character-set sanity, verify in DDL.

### `DECIMAL` handling

MySQL `DECIMAL` columns surface as CLR `decimal` directly through both
official providers; no factory needed. `MEDIUMTEXT`-backed financial
columns (a legacy pattern) need `[Materialize(Factory)]` with a `string`
parameter — same shape as Sqlite's decimal-as-text recipe.

### `BulkInsert` parameter cap

MySQL has no documented per-statement parameter cap separate from the
overall `max_allowed_packet` size — a 16 MiB default in modern releases,
configurable per server. Standard multi-row `VALUES (...), (...), ...` is
supported on both MySql.Data and MySqlConnector.
`CommandKind.BulkInsert` chunks at `900 / placeholderCount` regardless,
which keeps individual statements small enough to fit comfortably inside
the default packet size for any realistic row shape. MySQL is
snapshot-only in the v1.3 integration suite. See
[`bulk-insert.md`](bulk-insert.md#per-provider-notes) for the full
per-provider table.

## Cross-provider tips

### Decimal precision

Always declare explicit precision/scale in DDL — `NUMERIC(18, 4)` is the
common e-commerce shape. Implicit precision varies wildly across
providers (Postgres caps at arbitrary precision, SQL Server defaults to
`DECIMAL(18, 0)`, MySQL to `DECIMAL(10, 0)`). Schema-level explicitness
eliminates the variance.

### Parameter prefixes

You write the placeholder the provider expects in the SQL: `@id` for SQL
Server, SQLite, PostgreSQL and MySQL, or `:id` and `$id` where the provider
accepts them. The generator passes the SQL through verbatim.

The generated `DbParameter.ParameterName` is spelled the way the declared
[dialect](#declaring-the-dialect)'s provider resolves it most cheaply:

| Declared dialect | Emitted for `int id` and `WHERE Id = @id` | Without a placeholder, as for a stored procedure |
|---|---|---|
| `Sqlite`, `SqlServer` | `"@id"`, the sigil the SQL writes: `":id"` for `:id` | `"@id"` |
| `PostgreSql`, `MySql` | `"id"` | `"id"` |
| None | `"@id"`, the token the SQL holds | `"id"` |

A `[LinqQuery]` or `[LinqCommand]` method's SQL is PostgreSQL, so without a
declared dialect it binds bare names. A composite's fields follow the same
rule, `"@total_Amount"` or `"total_Amount"`, and so does a `BulkInsert` row's
value, `"@CustomerId_0"` or `"CustomerId_0"`.

`[Param(Name = "...")]` takes the bare name. A single leading `@`, `:` or `$`
is dropped, so the v1 spelling `[Param(Name = "@orderId")]` still binds, and
the name is then spelled like any other.

Why the spelling differs ([#351](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/351)):

| Provider | How it resolves a `ParameterName` |
|---|---|
| Microsoft.Data.Sqlite | Looks the name up as written. A bare name is then retried with `@`, `:` and `$` prepended, each try building a string and a UTF-8 copy, on every statement: about 200 B per parameter. A statement that uses two of those for one name is rejected as ambiguous. |
| Microsoft.Data.SqlClient | Writes a missing `@` while it builds the `sp_executesql` parameter list and the RPC argument names, without allocating. Its table-valued-parameter and Always Encrypted paths build `"@" + name`. |
| Npgsql | Trims a leading `@` or `:` from every parameter name with a Substring, and matches placeholders against the trimmed name. |
| MySqlConnector, MySql.Data | Trim a leading `@` or `?` with a Substring when normalising the name. Not exercised by the test suite. |

`$1` / `?` positional placeholders are not supported; the generator binds
by name.

Two things are still `@`-only. `CommandKind.BulkInsert` recognises only
`@name` placeholders in its `VALUES (...)` tuple and writes `@name_0`,
`@name_1` into the SQL it builds per chunk. And the shipped migration
dialects write their own SQL with `@` placeholders; a dialect for another
provider writes its own sigil, and `MigrationRunner` binds `version`, `name`
and `applied_at` by bare name, plus `source` for a dialect that scopes versions
by source.

### NULL semantics

A `DBNull` in a non-nullable column position throws
`ZeroAllocOrmMaterializationException` on every provider, naming the column,
the parameter it binds to and the type; see
[flat-row](flat-row.md#recipe-3--single-row-read-with-nullable-columns).
To accept NULLs, mark the column type nullable in the row record:
`decimal? Total`, `string? PhoneNumber`.

The check is **generator-emitted** and runs only on failure, so a row without
a NULL pays nothing for it. Every provider throws when a typed getter meets a
NULL, and the generated code catches that exception around the row:

| Provider | Exception for a NULL read | Names |
| --- | --- | --- |
| SqlClient | `SqlNullValueException` | nothing |
| Microsoft.Data.Sqlite | `InvalidOperationException` | the ordinal |
| Npgsql | `InvalidCastException` | the column |

It then looks for a non-nullable column that is NULL. If it finds one, it
throws `ZeroAllocOrmMaterializationException` with the provider's exception as
`InnerException`. If no non-nullable column of the row is NULL, the provider's
exception propagates unchanged, so a cast error such as text read into an
`int` surfaces as itself. If a row has both a cast error and a NULL in a
non-nullable column, the NULL column is reported and the cast error is kept as
`InnerException`.

A column read by position takes its name from the reader, so Postgres
reports it in the lower case it folds unquoted identifiers to.

### Connection ownership

ZeroAlloc.ORM follows the
[AdoNet.Async](https://github.com/MarcelRoozekrans/AdoNet.Async) ownership
convention: methods open the connection if needed and close it only if
they opened it. Pre-opened connections (e.g. shared across a transaction)
are left open for the caller to manage. This is provider-independent.

## Related cookbook recipes

- [`flat-row.md`](flat-row.md) — single-row reads with per-provider notes
  on `LIMIT` vs `TOP` and identifier folding.
- [`commands.md`](commands.md) — full table of provider-native identity
  syntaxes (`SCOPE_IDENTITY()` / `RETURNING` / `LAST_INSERT_ID()` /
  `last_insert_rowid()`).
- [`stored-procedures.md`](stored-procedures.md) — procedure-vs-function
  distinction, SQL Server `RETURN value`, MySQL `CALL` semantics.
- [`composites.md`](composites.md) — `[Materialize(Factory)]` for
  decimal-as-text on Sqlite (and on TEXT-backed Postgres columns).
- [`multi-result-set.md`](multi-result-set.md) — `BatchMode.Auto`
  branching on `CanCreateBatch`.
- [`bulk-insert.md`](bulk-insert.md) — `CommandKind.BulkInsert` chunking
  semantics and the 900-parameter portable budget rationale.
- [`streaming.md`](streaming.md) — provider-side cursor lifetimes for
  `IAsyncEnumerable<T>` consumption.

## Related diagnostics

- [`ZAO022`](../diagnostics/ZAO022.md) — return-type shape not supported.
- [`ZAO040`](../diagnostics/ZAO040.md) — no construction strategy resolved
  (typically a column type the generator can't match to a CLR ctor parameter).
- [`ZAO043`](../diagnostics/ZAO043.md) — `[Materialize(Factory)]`
  references a missing / non-static / non-public method.
- [`ZAO051`](../diagnostics/ZAO051.md) — factory parameter name doesn't
  match any SELECT column.
- [`ZAO061`](../diagnostics/ZAO061.md) — `[StoredProcedure("")]` empty
  procedure name (catches placeholders before they reach the driver).
