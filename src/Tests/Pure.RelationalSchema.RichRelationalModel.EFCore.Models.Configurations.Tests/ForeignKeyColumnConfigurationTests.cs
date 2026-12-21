using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record ForeignKeyColumnConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public ForeignKeyColumnConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<ColumnEFCoreModel>();
        new ForeignKeyColumnConfiguration().Configure(
            modelBuilder.Entity<ForeignKeyColumnEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(
            typeof(ForeignKeyColumnEFCoreModel)
        )!;
    }

    [Fact]
    public void HasPrimaryKeyOnForeignKeyIdAndReferencingColumnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        Assert.Equal(
            [
                nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId),
                nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId),
            ],
            pk.Properties.Select(property => property.Name)
        );
    }

    [Fact]
    public void ForeignKeyIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ForeignKeyIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ForeignKeyIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void PositionIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.Position)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void PositionHasIntTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<IntTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void PositionHasNumberValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<NumberValueComparer<int>>(property.GetValueComparer());
    }

    [Fact]
    public void HasUniqueIndexOnForeignKeyIdAndPosition()
    {
        IMutableIndex? index = _entityType
            .GetIndexes()
            .SingleOrDefault(index =>
                index
                    .Properties.Select(property => property.Name)
                    .SequenceEqual([
                        nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId),
                        nameof(ForeignKeyColumnEFCoreModel.Position),
                    ])
            );
        Assert.NotNull(index);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void HasSingleIndex()
    {
        _ = Assert.Single(_entityType.GetIndexes());
    }

    [Fact]
    public void ReferencingColumnIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ReferencingColumnIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ReferencingColumnIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithReferencingColumn()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p =>
                    p.Name == nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId)
                )
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(ColumnEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }

    [Fact]
    public void ReferencedColumnIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ReferencedColumnIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ReferencedColumnIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithReferencedColumn()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p =>
                    p.Name == nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId)
                )
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(ColumnEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }
}
