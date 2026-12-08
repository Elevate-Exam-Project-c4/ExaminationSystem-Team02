# Team 02 migration repair (7 December 2026)

Use **Persistence/Migrations** only. There is one AppDbContext model snapshot.

The original InitialCreate, ReusableQuestionAndOptionBank, ChangeEntityQuize,
AlignDatabaseDesignV44 and AddUniqueQuestionOptionOrderIndex migrations are
restored from master history. UpdateQuizDateTimeColumn is retained. The final
ReconcileTeam02MigrationHistory migration updates snapshot metadata only:
the December 1 migration already changes both quiz date columns to datetimeoffset.

## New / disposable development databases

After pulling master, use a new database name in your local connection string.
Run:

    dotnet build
    dotnet ef migrations has-pending-model-changes --context AppDbContext
    dotnet ef database update --context AppDbContext

Do not create another Initial migration. Generate future incremental changes with
`dotnet ef migrations add <Name> --context AppDbContext --output-dir Persistence/Migrations`
after synchronizing with master.

## Existing databases

Do NOT drop, reset, or rewrite a database containing data you need. Back it up
first. Compare the database's __EFMigrationsHistory and actual schema against
the canonical chain. Earlier branches deleted migrations, introduced a second
InitialExamSystem baseline, or recorded AddUniqueQuestionOptionOrderIndex with
an empty Up. Such a database may need a data-preserving, database-specific
reconciliation. Restoring migration files does not replay already-applied IDs.
The application startup checks incompatible history and common missing-schema
markers before automatic migration; it is not an exhaustive database validator.
The EF CLI bypasses this startup guard, so do not run database update blindly
on an affected existing database. Coordinate reconciliation with the mentor.

## Verification

The restored chain was applied from zero to the latest migration on a separate
SQL Server LocalDB test database. The resulting table/column schema matched a
separate database created from the EF model script (excluding migration history).
Both quiz date columns were datetimeoffset; both active-order indexes were
filtered unique indexes. No team database was modified.
