using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record TableConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public TableConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<ColumnEFCoreModel>();
        _ = modelBuilder.Entity<IndexEFCoreModel>();
        new TableConfiguration().Configure(modelBuilder.Entity<TableEFCoreModel>());
        _entityType = modelBuilder.Model.FindEntityType(typeof(TableEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(TableEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Name)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void NameHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Name)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void NameHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void NameHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void SchemaIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.SchemaId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void SchemaIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.SchemaId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void SchemaIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(TableEFCoreModel.SchemaId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasOneToManyRelationshipWithColumnsOnTableId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(TableEFCoreModel.ColumnsNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(ColumnEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(ColumnEFCoreModel.TableId), fk.Properties[0].Name);
    }

    [Fact]
    public void HasOneToManyRelationshipWithIndexesOnTableId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(TableEFCoreModel.IndexesNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(IndexEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(IndexEFCoreModel.TableId), fk.Properties[0].Name);
    }
}
