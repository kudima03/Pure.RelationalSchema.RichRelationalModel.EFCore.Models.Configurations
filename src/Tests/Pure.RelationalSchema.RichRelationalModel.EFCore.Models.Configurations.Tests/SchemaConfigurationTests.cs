using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record SchemaConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public SchemaConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<TableEFCoreModel>();
        _ = modelBuilder.Entity<ForeignKeyEFCoreModel>();
        new SchemaConfiguration().Configure(modelBuilder.Entity<SchemaEFCoreModel>());
        _entityType = modelBuilder.Model.FindEntityType(typeof(SchemaEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(SchemaEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Name)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void NameHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Name)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void NameHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void NameHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(SchemaEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasOneToManyRelationshipWithTablesOnSchemaId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(SchemaEFCoreModel.TablesNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(TableEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(TableEFCoreModel.SchemaId), fk.Properties[0].Name);
    }

    [Fact]
    public void HasOneToManyRelationshipWithForeignKeysOnSchemaId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(SchemaEFCoreModel.ForeignKeysNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(ForeignKeyEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(ForeignKeyEFCoreModel.SchemaId), fk.Properties[0].Name);
    }
}
