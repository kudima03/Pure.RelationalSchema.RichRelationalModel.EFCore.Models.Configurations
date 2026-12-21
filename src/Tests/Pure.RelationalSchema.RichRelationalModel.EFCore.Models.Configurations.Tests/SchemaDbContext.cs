using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

internal sealed class SchemaDbContext(SqliteConnection connection)
    : DbContext(
        new DbContextOptionsBuilder<SchemaDbContext>().UseSqlite(connection).Options
    )
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfiguration(new SchemaConfiguration());
        _ = modelBuilder.ApplyConfiguration(new TableConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ColumnConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ColumnTypeConfiguration());
        _ = modelBuilder.ApplyConfiguration(new IndexConfiguration());
        _ = modelBuilder.ApplyConfiguration(new IndexColumnConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ForeignKeyConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ForeignKeyColumnConfiguration());
    }
}
