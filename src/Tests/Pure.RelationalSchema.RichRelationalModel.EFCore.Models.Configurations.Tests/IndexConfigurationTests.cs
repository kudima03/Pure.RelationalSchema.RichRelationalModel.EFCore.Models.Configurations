using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record IndexConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public IndexConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<IndexColumnEFCoreModel>();
        new IndexConfiguration().Configure(modelBuilder.Entity<IndexEFCoreModel>());
        _entityType = modelBuilder.Model.FindEntityType(typeof(IndexEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(IndexEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void IsUniqueIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.IsUnique)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IsUniqueHasBoolTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.IsUnique)
        )!;
        _ = Assert.IsType<BoolTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IsUniqueHasBoolValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.IsUnique)
        )!;
        _ = Assert.IsType<BoolValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void TableIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.TableId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void TableIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.TableId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void TableIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(IndexEFCoreModel.TableId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasOneToManyRelationshipWithIndexColumnsOnIndexId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(IndexEFCoreModel.ColumnsNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(IndexColumnEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(IndexColumnEFCoreModel.IndexId), fk.Properties[0].Name);
    }

    [Fact]
    public void HasNoManyToManyNavigations()
    {
        Assert.Empty(_entityType.GetSkipNavigations());
    }
}
