using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record IndexColumnConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public IndexColumnConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<ColumnEFCoreModel>();
        new IndexColumnConfiguration().Configure(
            modelBuilder.Entity<IndexColumnEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(typeof(IndexColumnEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnIndexIdAndColumnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        Assert.Equal(
            [
                nameof(IndexColumnEFCoreModel.IndexId),
                nameof(IndexColumnEFCoreModel.ColumnId),
            ],
            pk.Properties.Select(property => property.Name)
        );
    }

    [Fact]
    public void IndexIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.IndexId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IndexIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.IndexId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IndexIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.IndexId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void PositionIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.Position)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void PositionHasIntTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<IntTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void PositionHasNumberValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<NumberValueComparer<int>>(property.GetValueComparer());
    }

    [Fact]
    public void HasUniqueIndexOnIndexIdAndPosition()
    {
        IMutableIndex? index = _entityType
            .GetIndexes()
            .SingleOrDefault(index =>
                index
                    .Properties.Select(property => property.Name)
                    .SequenceEqual([
                        nameof(IndexColumnEFCoreModel.IndexId),
                        nameof(IndexColumnEFCoreModel.Position),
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
    public void ColumnIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.ColumnId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ColumnIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.ColumnId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ColumnIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexColumnEFCoreModel.ColumnId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithColumnOnColumnId()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p => p.Name == nameof(IndexColumnEFCoreModel.ColumnId))
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(ColumnEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }
}
