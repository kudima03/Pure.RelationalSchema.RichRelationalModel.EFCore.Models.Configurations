using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record SchemaModelTests
{
    private readonly IModel _model;

    public SchemaModelTests()
    {
        using SqliteConnection connection = new SqliteConnection("DataSource=:memory:");
        using SchemaDbContext context = new SchemaDbContext(connection);
        _model = context.Model;
    }

    [Fact]
    public void HasOnlyMappedEntityTypes()
    {
        Assert.Equal(
            [
                typeof(ColumnEFCoreModel),
                typeof(ColumnTypeEFCoreModel),
                typeof(ForeignKeyColumnEFCoreModel),
                typeof(ForeignKeyEFCoreModel),
                typeof(IndexColumnEFCoreModel),
                typeof(IndexEFCoreModel),
                typeof(SchemaEFCoreModel),
                typeof(TableEFCoreModel),
            ],
            _model
                .GetEntityTypes()
                .Select(entityType => entityType.ClrType)
                .OrderBy(type => type.Name, StringComparer.Ordinal)
        );
    }

    [Theory]
    [InlineData(typeof(SchemaEFCoreModel))]
    [InlineData(typeof(TableEFCoreModel))]
    [InlineData(typeof(ColumnEFCoreModel))]
    [InlineData(typeof(ColumnTypeEFCoreModel))]
    [InlineData(typeof(IndexEFCoreModel))]
    [InlineData(typeof(IndexColumnEFCoreModel))]
    [InlineData(typeof(ForeignKeyEFCoreModel))]
    [InlineData(typeof(ForeignKeyColumnEFCoreModel))]
    public void EntityHasNoShadowProperties(Type type)
    {
        IEntityType entityType = _model.FindEntityType(type)!;
        Assert.DoesNotContain(entityType.GetProperties(), p => p.IsShadowProperty());
    }

    [Fact]
    public void ColumnTypeIsReferencedOnlyByRestrictedColumnTypeId()
    {
        IForeignKey fk = Assert.Single(
            _model.GetEntityTypes().SelectMany(entityType => entityType.GetForeignKeys()),
            fk => fk.PrincipalEntityType.ClrType == typeof(ColumnTypeEFCoreModel)
        );
        Assert.Equal(typeof(ColumnEFCoreModel), fk.DeclaringEntityType.ClrType);
        Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior);
    }

    [Fact]
    public void ForeignKeyColumnHasTwoForeignKeysToColumn()
    {
        IEntityType entityType = _model.FindEntityType(
            typeof(ForeignKeyColumnEFCoreModel)
        )!;
        Assert.Equal(
            [
                nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId),
                nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId),
            ],
            entityType
                .GetForeignKeys()
                .Where(fk => fk.PrincipalEntityType.ClrType == typeof(ColumnEFCoreModel))
                .Select(fk => Assert.Single(fk.Properties).Name)
                .Order(StringComparer.Ordinal)
        );
    }
}
