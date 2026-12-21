using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record ColumnConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public ColumnConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<ColumnTypeEFCoreModel>();
        new ColumnConfiguration().Configure(modelBuilder.Entity<ColumnEFCoreModel>());
        _entityType = modelBuilder.Model.FindEntityType(typeof(ColumnEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(ColumnEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Name)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void NameHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Name)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void NameHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void NameHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void TableIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TableId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void TableIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TableId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void TableIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TableId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void PositionIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Position)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void PositionHasIntTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<IntTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void PositionHasNumberValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.Position)
        )!;
        _ = Assert.IsType<NumberValueComparer<int>>(property.GetValueComparer());
    }

    [Fact]
    public void HasUniqueIndexOnTableIdAndPosition()
    {
        IMutableIndex? index = _entityType
            .GetIndexes()
            .SingleOrDefault(index =>
                index
                    .Properties.Select(property => property.Name)
                    .SequenceEqual([
                        nameof(ColumnEFCoreModel.TableId),
                        nameof(ColumnEFCoreModel.Position),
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
    public void TypeIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TypeId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void TypeIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TypeId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void TypeIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnEFCoreModel.TypeId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithColumnTypeOnTypeId()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p => p.Name == nameof(ColumnEFCoreModel.TypeId))
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(ColumnTypeEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }

    [Fact]
    public void TypeIdForeignKeyRestrictsDelete()
    {
        IMutableForeignKey fk = _entityType
            .GetForeignKeys()
            .Single(fk =>
                fk.Properties.Any(p => p.Name == nameof(ColumnEFCoreModel.TypeId))
            );
        Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior);
    }
}
