using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record ColumnTypeConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public ColumnTypeConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        new ColumnTypeConfiguration().Configure(
            modelBuilder.Entity<ColumnTypeEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(typeof(ColumnTypeEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(ColumnTypeEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Name)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void NameHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Name)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void NameHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void NameHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ColumnTypeEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasUniqueIndexOnName()
    {
        IMutableIndex? index = _entityType
            .GetIndexes()
            .SingleOrDefault(index =>
                index
                    .Properties.Select(property => property.Name)
                    .SequenceEqual([nameof(ColumnTypeEFCoreModel.Name)])
            );
        Assert.NotNull(index);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void HasSingleIndex()
    {
        _ = Assert.Single(_entityType.GetIndexes());
    }
}
