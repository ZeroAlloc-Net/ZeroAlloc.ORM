using System;

namespace ZeroAlloc.ORM.Generator.Model;

// Classification of the emit template a [Query] method should use.
// Phase 4.1 introduces ScalarInt; future shapes (ScalarNullable, FlatRow, etc.)
// land in later Phase 4/5 tasks. Methods that don't match any known shape stay
// Unknown and emit the v0.1 stub comment.
internal enum EmitShape
{
    Unknown,
    ScalarInt,
    // Task<bool> / Task<long> [Query] results; same ExecuteScalar shape as ScalarInt.
    ScalarBool,
    ScalarLong,
    // Task<double> / Task<decimal> [Query] results; Convert.ToDouble / Convert.ToDecimal.
    ScalarDouble,
    ScalarDecimal,
    NullableScalar,
    FlatRow,
    // Multi-arg class with column-name-keyed reads. Detected when the return-type
    // element is a `class` (not a record) with exactly one public ctor whose params
    // all resolve to known conventions. Distinct from FlatRow because the column
    // bind uses GetOrdinal("ColumnName") instead of a positional index — class ctor
    // parameter names map to PascalCased column identifiers.
    DomainEntity,
    // v0.3 Phase B — tuple return type where each element is independently materialized
    // from successive reader result sets. Element kinds (Scalar / Row / List) are
    // carried via MultiResultMaterializationModel.
    MultiResultSet,
    // v0.3 Phase C — IAsyncEnumerable<T> return type emitted as a yield-based
    // async iterator. Element materialization uses the same FlatRow / DomainEntity
    // models as the single-row paths; the surrounding emit replaces "ReadAsync once
    // then return" with "while ReadAsync yield return".
    Streaming,
    // v0.4 Phase A — [Command(Kind = NonQuery)] methods. Emits the open/execute/close
    // shape against ExecuteNonQueryAsync, returning the rows-affected count (or void
    // for Task / ValueTask). Scalar / Identity variants land in Phase B / Phase C.
    CommandNonQuery,
    // v0.4 Phase B — [Command(Kind = Scalar)] methods. Emits the open/execute/close
    // lifecycle around ExecuteScalarAsync. Result materialization follows the
    // ConventionDiscovery path so primitives, value-objects, single-arg-ctor records,
    // and enums all funnel through a single shape. Nullable variants (Task<T?>)
    // emit a DBNull/null guard before the cast.
    CommandScalar,
    // v0.4 Phase C — [Command(Kind = Identity)] methods. Structurally identical to
    // CommandScalar's non-nullable branch — open/execute/close around ExecuteScalarAsync
    // and a Convert.ToXxx + optional VO factory wrap. The differences are:
    //   * Identity is never nullable (the SQL contract requires the RETURNING /
    //     SCOPE_IDENTITY() clause to produce a non-null value); the null guard
    //     always throws InvalidOperationException with an Identity-specific message.
    //   * Classification only accepts int / long / Guid (or a VO wrapping one of
    //     those) — narrower than Scalar's full primitive/enum range, matching the
    //     identity-key idiom across providers.
    CommandIdentity,
    /// <summary>
    /// v1.3 — [Command(Kind = BulkInsert)] methods. Chunked multi-row INSERT
    /// via the SQL-standard VALUES (…), (…), … pattern. Method takes one
    /// IReadOnlyList&lt;TRow&gt; parameter (or IList/IEnumerable; the
    /// IEnumerable case materializes once at method entry); return type is
    /// Task&lt;int&gt; or Task&lt;IReadOnlyList&lt;TIdentity&gt;&gt;. Chunk size
    /// = 900 / placeholderCount baked at codegen.
    /// </summary>
    BulkInsertCommand,
    // v0.4 Phase E — [StoredProcedure] methods returning a named tuple whose
    // field names match (case-insensitive) at least one C# parameter on the
    // method. The matching tuple positions emit Direction = ParameterDirection.Output
    // on the bound DbParameter and read the parameter value back into the
    // returned tuple after the command runs. Non-matching tuple positions
    // (if any) are classified via the existing MultiResultElement rules
    // (Scalar / Row / List) so a single-result-row + output-param shape and a
    // multi-result-set + output-param shape both flow through the same emit.
    //
    // Detection rule:
    //   * At least one tuple element's name matches a C# parameter name
    //     (StringComparer.OrdinalIgnoreCase) -> SprocWithOutputParams.
    //   * Zero matches -> fall through to MultiResultSet (existing Phase D path).
    //
    // Output-only sub-case (Task E.3): every tuple element matches a C# parameter.
    // The emit detects this via SprocOutputParamsMaterializationModel.ResultElements
    // being empty and switches from ExecuteReaderAsync to ExecuteNonQueryAsync;
    // a single shape value keeps the classifier surface narrow.
    SprocWithOutputParams,
    // v0.5 Phase A — multi-column composite at scalar return position.
    // `Task<Money>` where `Money(decimal Amount, string Currency)`: the SELECT list
    // produces N columns and the emit constructs the composite via `new T(reader.GetXxx(0), ...)`.
    // Nested composites in FlatRow / DomainEntity rows still ride those shapes;
    // Composite is the standalone scalar-position shape.
    Composite,
    // v1.2 — bare top-level list return: `Task<IReadOnlyList<TRow>>` where TRow
    // is a row-shaped element (FlatRow record or DomainEntity class). Single
    // result set drained into a buffered List<TRow> and returned. Distinct
    // from MultiResultSet (which routes through a tuple with element kinds
    // including List) and from Streaming (IAsyncEnumerable yield-based).
    //
    // Element materialization reuses the same FlatRow / DomainEntity model
    // carried by m.Materialization, so positional records resolve by column
    // order and domain-entity classes resolve by column name — identical to
    // the single-row paths.
    //
    // Issue #102. Workaround pre-1.2: declare as `partial IAsyncEnumerable<TRow>`
    // with `[EnumeratorCancellation] CancellationToken ct` and drain into a
    // List in the caller.
    ListResultSet,
    // A [Query] returning one PostgreSQL array, `Task<string[]>` or `Task<string[]?>`:
    // column 0 of the first row, read through `GetFieldValue<T[]>`. m.Materialization
    // carries the one ColumnBinding. A non-nullable return throws on no row or NULL;
    // a nullable one returns null. List<T> and IReadOnlyList<T> returns stay
    // ListResultSet, a list of rows, or ScalarList.
    ScalarArray,
    // #400 — a [Query] returning a non-nullable primitive scalar that is none of the
    // ScalarInt / ScalarBool / ScalarLong / ScalarDouble / ScalarDecimal shapes:
    // `Task<Guid>`, `Task<string>`, `ValueTask<DateTimeOffset>` and so on. Column 0 of
    // the first row, read the way NullableScalar reads it. No row and NULL both throw
    // ZeroAllocOrmMaterializationException. m.Materialization carries the one
    // ColumnBinding.
    RequiredScalar,
    // #400 — a [Query] returning a list of a primitive scalar: `Task<List<T>>`,
    // `Task<IReadOnlyList<T>>` or `Task<IList<T>>`, T nullable or not. Column 0 of
    // every row. A NULL into a non-nullable element throws; a nullable element reads
    // null. m.Materialization carries the one ColumnBinding, and its
    // TargetTypeFullName is the element type as the list declares it. A row element
    // stays ListResultSet.
    ScalarList,
}

// #351 — how the emit spells a DbParameter's ParameterName. Each provider resolves a
// name most cheaply in its own spelling:
//   * Microsoft.Data.Sqlite looks the name up exactly, and for a bare name then tries
//     each of `@`, `:` and `$` in front of it, building a string and a UTF-8 copy per
//     try, on every statement it binds.
//   * SqlClient adds a missing `@` while it writes the parameter list, without
//     allocating on that path; the TVP and encryption paths build `"@" + name`.
//   * Npgsql strips a leading `@` or `:` with a Substring, and MySqlConnector and
//     MySql.Data strip a leading `@` or `?` the same way, so a bare name is free.
internal enum ParameterNameStyle
{
    // The sigil the SQL writes in front of the name, `@id` for `@id`; the bare name
    // when the SQL has no such token. No declared dialect: whatever the provider, the
    // name it is handed is the token the SQL holds.
    AsWritten,

    // The sigil the SQL writes, else `@`. Sqlite and SQL Server: an exact name costs
    // either nothing, where a bare one costs Sqlite a lookup per prefix and SqlClient a
    // concatenation on its TVP and encryption paths.
    AsWrittenOrAt,

    // The bare name. PostgreSQL and MySQL, whose providers strip a sigil.
    Bare,
}

// Mirror of ZeroAlloc.ORM.Abstractions.CommandKind. Re-declared on the model side
// so QueryMethodModel stays cache-safe (no symbol/Compilation refs leak in via the
// abstraction enum's metadata; this enum is a plain value type).
internal enum CommandKindModel
{
    NonQuery,
    Scalar,
    Identity,
    BulkInsert,  // NEW — must keep numeric values in sync with public CommandKind
}

// v1.3 — Return-shape selector for [Command(Kind = BulkInsert)]. The classifier
// picks one of these based on the method's return type (Task<int> vs
// Task<IReadOnlyList<TIdentity>>); Task 6's emit branches on the value to either
// SUM ExecuteNonQueryAsync chunk-counts or accumulate RETURNING-clause reader rows.
internal enum BulkInsertReturnKind
{
    RowsAffected,
    IdentityList,
}

// v1.3 — One VALUES placeholder ↔ one TRow property binding. Captured by the
// classifier so the emit produces `cmd.Parameters.Add(...)` rows in the order
// the SQL author wrote them.
//
//   PlaceholderName  — bare placeholder identifier (without the leading `@`).
//                      The runtime SQL uses `@{PlaceholderName}_{rowIndex}` for
//                      per-row uniqueness inside a chunk.
//   PropertyName     — the TRow property the placeholder resolves to (PascalCase,
//                      matched case-insensitively against PlaceholderName).
//   Convention       — non-null when the property type is a VO / SingleArgCtor /
//                      StaticFactory / Enum / EnumAsString; the emit calls
//                      `.Value` (or casts to underlying / `.ToString()`) before
//                      assigning to DbParameter.Value. Null for primitive
//                      properties — the emit path mirrors the single-row
//                      [Command] parameter-binding shape.
//   IsNullable       — the property is `T?`; a value-object property then unwraps
//                      through `?.` so a null row value binds DBNull.
//   IsJson           — the property is a string marked `[Json]`, on the property or
//                      its record ctor parameter; it binds as jsonb.
internal sealed record BulkInsertPlaceholderBinding(
    string PlaceholderName,
    string PropertyName,
    ConventionInfo? Convention,
    bool IsNullable,
    bool IsJson = false);

// v1.3 — Materialization plan for an EmitShape.BulkInsertCommand method. Populated
// by ClassifyBulkInsertCommand when all four shape checks pass (parameter shape,
// VALUES tuple parse, placeholder resolution, return-type shape); null otherwise.
//
//   PlaceholderBindings              — one per VALUES placeholder, in source order.
//   ChunkSize                        — 900 / placeholderCount, integer division,
//                                      floor of 1. Baked at codegen so the emit
//                                      can render the loop bound as a constant.
//   ReturnKind                       — RowsAffected (Task<int>) or IdentityList
//                                      (Task<IReadOnlyList<TIdentity>>).
//   IdentityTypeFullName             — globally-qualified TIdentity type. Null
//                                      when ReturnKind == RowsAffected.
//   IdentityReaderMethod             — IDataReader.GetXxx for the underlying
//                                      identity primitive (int → GetInt32 etc.).
//                                      Null when ReturnKind == RowsAffected.
//   IdentityFactory                  — `new global::Ns.OrderId` (ctor reference)
//                                      when TIdentity is a VO wrapping a primitive;
//                                      null when TIdentity is itself the primitive.
//                                      Used by the emit as
//                                      `IdentityFactory(reader.GetXxx(0))`.
//   RowTypeFullName                  — TRow's globally-qualified name.
//   CollectionParameterName          — C# name of the IEnumerable<TRow> parameter.
//   CollectionParameterIsReadOnlyList — true when the parameter is
//                                      IReadOnlyList<TRow> (allows `.Count` and
//                                      indexer access in the chunked emit
//                                      without materialising a copy). False for
//                                      IList/IEnumerable, which Task 6 will
//                                      materialise at method entry.
//   InsertStaticHead                 — SQL prefix up to (but not including) the
//                                      VALUES tuple — e.g. `INSERT INTO T(a,b) VALUES `.
//   InsertStaticTail                 — SQL suffix after the VALUES tuple — typically
//                                      empty or `" RETURNING Id"` / `" ; SELECT ..."`.
internal sealed record BulkInsertMaterializationModel(
    EquatableArray<BulkInsertPlaceholderBinding> PlaceholderBindings,
    int ChunkSize,
    BulkInsertReturnKind ReturnKind,
    string? IdentityTypeFullName,
    string? IdentityReaderMethod,
    string? IdentityFactory,
    string RowTypeFullName,
    string CollectionParameterName,
    bool CollectionParameterIsReadOnlyList,
    string InsertStaticHead,
    string InsertStaticTail);

// Per-method emit input. Type-scoped fields (ContainingTypeName, Namespace,
// ConnectionAccess, ConnectionResolved, ContainingTypePartial, ContainingTypeLocation)
// were hoisted to QueryRepositoryModel in R8 to remove the per-method redundancy
// and avoid the "pick Methods[0] as representative" fallback in OrmGenerator.
internal sealed record QueryMethodModel(
    string MethodName,
    string ContainingTypeFullName,
    string Sql,
    EmitShape Shape,
    BatchEmitStrategy Strategy,
    string ReturnTypeDisplay,
    string? NullableScalarReaderMethod,
    MaterializationModel? Materialization,
    MultiResultMaterializationModel? MultiResultMaterialization,
    EquatableArray<ParameterInfo> MethodParameters,
    string? CancellationTokenParameterName,
    string? TransactionParameterName,
    EquatableArray<DiagnosticInfo> Diagnostics,
    // v0.4 Phase A — true when the source method is annotated with [Command]; false
    // when [Query] (the Query case is implicit). Drives the EmitShape.CommandNonQuery
    // (and future Scalar / Identity) dispatch. ZAO005 fires when a method carries
    // both [Query] and [Command]. No default — thread the value explicitly at both
    // TransformMethod call sites (Query pipeline passes `false, NonQuery`; Command
    // pipeline passes `true, kind`).
    bool IsCommand,
    CommandKindModel CommandKind,
    // HasReturnValue — true when the method declares a non-void return type that
    // emit must produce a value for. For [Command] this is `Task<int> / ValueTask<int>`;
    // for [Query] it's any non-void return. Captured authoritatively in
    // ClassifyEmitShape so EmitCommandNonQuery (and any future emit shape that
    // branches on return-arity) can read it without string-sniffing ReturnTypeDisplay.
    bool HasReturnValue,
    // v0.4 Phase D — true when the source method is annotated with [StoredProcedure];
    // false for [Query] and [Command]. Flips the emit's `__cmd.CommandText` assignment
    // from "the SQL string" to "the ProcedureName" plus an explicit
    // `__cmd.CommandType = CommandType.StoredProcedure;` line. Single-result-set
    // shapes (FlatRow / DomainEntity / Scalar / NullableScalar) and multi-result-set
    // shapes (MultiResultSet, joined-statements variant) thread the flag uniformly.
    // [Query] / [Command] both pass `false` and an empty ProcedureName.
    bool IsStoredProcedure,
    string ProcedureName,
    // v0.4 Phase E — materialization plan for [StoredProcedure] tuple returns
    // with output parameters. Set when Shape == EmitShape.SprocWithOutputParams;
    // null for every other emit shape (and for sprocs without matching tuple
    // fields, which fall through to the MultiResultSet shape with the existing
    // multiResultMaterialization carrying the plan). See
    // SprocOutputParamsMaterializationModel for the per-element structure.
    SprocOutputParamsMaterializationModel? SprocOutputParamsMaterialization,
    // v1.2 — declared accessibility of the partial method as the C# keyword(s)
    // that should be re-emitted on the implementation side. C# requires partial
    // method declarations and implementations to have *identical* accessibility
    // modifiers (CS8799), so the generator must thread the user's choice through
    // rather than hardcoding `public`. Mapping is straight from
    // Microsoft.CodeAnalysis.Accessibility to its keyword form:
    //   Public               -> "public"
    //   Internal             -> "internal"
    //   Protected            -> "protected"
    //   ProtectedOrInternal  -> "protected internal"  (C# operator)
    //   ProtectedAndInternal -> "private protected"   (C# operator)
    //   Private              -> "private"
    // Captured at TransformMethod time; never null.
    string MethodAccessibilityKeyword,
    // v1.3 — materialization plan for [Command(Kind = BulkInsert)]. Set when
    // Shape == EmitShape.BulkInsertCommand; null for every other emit shape.
    // Carries the per-placeholder property bindings, chunk size, return-shape
    // selector (RowsAffected / IdentityList), and the static SQL head/tail
    // around the VALUES tuple. Task 6's emit reads it directly.
    BulkInsertMaterializationModel? BulkInsertMaterialization = null,
    // #248 — the `[Param(DbType = ...)]` overrides ZAO015 checks against the
    // repository's declared dialect. Empty when no parameter has one to check.
    EquatableArray<DbTypeCheck> DbTypeChecks = default,
    // #307 — diagnostics that depend on the repository's declared dialect, which
    // is resolved after this model is built. SqlServerOnlyDiagnostics are ZAO065
    // warnings, reported unless a dialect other than SqlServer is declared.
    // ReturnValueBindings are the parameters bound as the procedure's RETURN
    // value; ZAO069 reports each one when a dialect other than SqlServer is
    // declared.
    EquatableArray<DiagnosticInfo> SqlServerOnlyDiagnostics = default,
    EquatableArray<ReturnValueBinding> ReturnValueBindings = default,
    // Whether the compilation references Npgsql, by `Npgsql.NpgsqlParameter`.
    // PostgreSQL arrays report ZAO082 without it; the emit for Npgsql-only
    // shapes reads it. A bool, not the Compilation, keeps the model cache-safe.
    bool HasNpgsql = false,
    // #376 — every PostgreSQL array or [Json] usage, with or without Npgsql. ZAO084
    // reports each one when the repository declares a dialect other than PostgreSql.
    EquatableArray<PostgresOnlyUsage> PostgresOnlyUsages = default,
    // [LinqQuery] — the one-line description of the LINQ chain the SQL came from.
    // Non-null only for a [LinqQuery] method: the emit then writes the SQL as a
    // `private const string __sql<index>_<Method>` above the method, preceded by
    // this text as a `//` comment, and uses the constant as the CommandText. Null
    // for [Query] / [Command] / [StoredProcedure], whose emit is unchanged.
    string? LinqSourceComment = null,
    // [LinqQuery] — the name of that SQL constant. Emit-only: never set by the
    // transform, so it plays no part in incremental caching. RenderRepository sets
    // it once per method from the method's index in the repository, so overloads
    // get distinct constants, and BuildCommandTextAssignment uses it as the
    // CommandText when non-null.
    string? LinqSqlConstantName = null,
    // [LinqQuery] — true for a scalar Average, Min or Max, whose SQL gives NULL for no
    // rows where LINQ's non-nullable overload throws. The non-null scalar emits, the
    // Convert-based ones and RequiredScalar for a DateTime or DateTimeOffset, then throw
    // InvalidOperationException("Sequence contains no elements") on NULL, as LINQ does;
    // a nullable result returns null as before. Always false off the LINQ path, so the
    // [Query] scalar emit is unchanged.
    bool LinqThrowsOnNoElements = false,
    // [LinqCommand(ThrowOnNoRows = true)] -- the message of the ZeroAllocOrmConcurrencyException
    // the non-query emit throws when ExecuteNonQueryAsync reports no rows affected, naming the
    // type and the method. Null for every other method, whose emit is unchanged.
    string? LinqNoRowsMessage = null,
    // #427 — the capacity of the List the emit fills, so a page of up to n rows never grows
    // it: the bound of a [LinqQuery] literal Take(n), or [Query(ExpectedRows = n)], capped.
    // Zero for every other method, whose emit keeps `new List<T>()`.
    int ListCapacity = 0,
    // #351 — how the emit spells each ParameterName, from the repository's declared
    // dialect. Emit-only: RenderRepository sets it once per method, so it plays no part
    // in incremental caching. The default is the rule for a repository without a
    // declared dialect.
    ParameterNameStyle ParameterNameStyle = ParameterNameStyle.AsWritten,
    // Emit-only, like ParameterNameStyle: the name of the static int field that holds the row count of
    // this method's last list result, which sizes the next call's list when no capacity is declared.
    // RenderRepository sets it from the method's index. For a multi-result method it is the prefix
    // of one field per list element, suffixed with the element index.
    string? ListHintName = null,
    // The {name} and {col:Name} placeholders of the attribute SQL, as the scanner found them.
    // Empty for SQL without any. When not empty, Sql holds the masked text, so the parameter
    // scan, CountStatements and FindPlaceholderSigil see no braces, and SqlTemplate holds the
    // original text. Masked offsets do not survive SqlStatementSplitter.Split, so the emit
    // splits SqlTemplate and rescans each statement.
    EquatableArray<SqlPlaceholderSpan> SqlPlaceholders = default,
    // The original attribute SQL, set only when SqlPlaceholders is not empty.
    string? SqlTemplate = null,
    // The name of the generated accessor that returns this method's resolved SQL, such as
    // __Sql0_CountAsync. Emit-only, like LinqSqlConstantName: RenderRepository sets it from the
    // method's index for a method with placeholders, and BuildCommandTextAssignment then reads
    // CommandText from it. Null for every other method, whose emit is unchanged.
    string? PlaceholderSqlAccessorName = null,
    // ZAO118, one per method that uses {col:Name}. Reported only when the repository declares no
    // dialect, which is resolved after this model is built, like SqlServerOnlyDiagnostics.
    EquatableArray<DiagnosticInfo> DialectRequiredDiagnostics = default);

internal sealed record QueryRepositoryModel(
    string ContainingTypeFullName,
    string ContainingTypeName,
    string? Namespace,
    string ConnectionAccess,
    bool ConnectionResolved,
    bool ContainingTypePartial,
    LocationInfo? ContainingTypeLocation,
    EquatableArray<QueryMethodModel> Methods,
    // v2.0 — issue #238. The chain of OUTER containing types wrapping the
    // repository class, outermost first. Empty for a repository declared at
    // namespace level (the common case, kept byte-identical). EmitRepository
    // re-emits each frame's own partial declaration around the generated
    // repository class so the generated half joins the user's nested type.
    EquatableArray<ContainingTypeFrame> ContainingTypeChain,
    // #303 — the generated file's hint name; see QueryMethodWithTypeContext.HintName.
    string HintName,
    // The string members the methods' {name} placeholders bind to, one per distinct name.
    EquatableArray<PlaceholderMember> PlaceholderMembers = default,
    // The bool member that switches {col:Name} quoting on, or null when the repository has none.
    // Set from the methods that use {col:Name}; the emit reads it together with the dialect.
    string? QuoteColumnsAccess = null);

// A {name} placeholder bound to a member of the repository. Name is the placeholder name as the
// SQL writes it; Access is the member expression the emit reads, which can differ in case and by
// a leading underscore.
internal sealed record PlaceholderMember(string Name, string Access);

// v2.0 — issue #238. One entry per OUTER containing type of a nested repository
// class (never the repository type itself — ZAO003/ZAO004 already cover that
// one). Captured as a plain, cache-safe value so the incremental pipeline can
// compare frames without re-reading symbols.
//
//   Kind                — the C# keyword(s) to re-declare: "class", "struct",
//                          "record" (record class) or "record struct".
//   Name                — the type's simple (unqualified) name.
//   FullName            — fully-qualified display name, used in diagnostic
//                          message args (mirrors ContainingTypeFullName).
//   TypeParameterNames  — the type's own generic parameter names, in order.
//                          Constraints are never repeated on a partial
//                          declaration, so only the names are needed.
//   AccessibilityKeyword — re-emitted verbatim; C# requires every partial
//                          declaration of a type to agree on accessibility
//                          (CS0262) exactly like it does for partial methods.
//   IsPartial           — true when at least one syntax declaration of this
//                          type carries the `partial` modifier. False fires
//                          ZAO081 instead of emitting code that can't compile.
//   Location            — first declaration's identifier location, for the
//                          ZAO081 diagnostic.
internal sealed record ContainingTypeFrame(
    string Kind,
    string Name,
    string FullName,
    EquatableArray<string> TypeParameterNames,
    string AccessibilityKeyword,
    bool IsPartial,
    LocationInfo? Location) : IEquatable<ContainingTypeFrame>;

// Intermediate carrier emitted by TransformMethod. Bundles the method-scoped
// model with the type-scoped fields so the grouping step in OrmGenerator.Initialize
// can build a QueryRepositoryModel without re-reading symbols. Every entry in a
// group shares identical type-scoped values (same containing type), so the grouping
// just takes the first.
internal sealed record QueryMethodWithTypeContext(
    QueryMethodModel Method,
    string ContainingTypeName,
    string? Namespace,
    string ConnectionAccess,
    bool ConnectionResolved,
    bool ContainingTypePartial,
    LocationInfo? ContainingTypeLocation,
    EquatableArray<ContainingTypeFrame> ContainingTypeChain,
    // #303 — the generated file's hint name, from HintNames.ForRepository. Computed from the
    // symbol while it is at hand, because the display name above cannot be turned back into a
    // collision-free file name: it spells generic outer types with their type-parameter names.
    string HintName,
    // #328 — the method's containing type, name, type-parameter count and parameter types.
    // The AllMethods union dedupes on it: one method that several attribute pipelines
    // picked up is one entry, while overloads, which share only the name, stay apart.
    string MethodSignature,
    // The members this method's {name} placeholders resolved to. The grouping step unions them
    // per repository.
    EquatableArray<PlaceholderMember> PlaceholderMembers = default,
    // The bool member that switches {col:Name} quoting on, or null when the type has none.
    string? QuoteColumnsAccess = null);
