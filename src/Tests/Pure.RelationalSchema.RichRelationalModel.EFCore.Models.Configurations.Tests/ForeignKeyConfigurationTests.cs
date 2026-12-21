using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record ForeignKeyConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public ForeignKeyConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<TableEFCoreModel>();
        _ = modelBuilder.Entity<ForeignKeyColumnEFCoreModel>();
        new ForeignKeyConfiguration().Configure(
            modelBuilder.Entity<ForeignKeyEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(typeof(ForeignKeyEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(ForeignKeyEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void SchemaIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.SchemaId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void SchemaIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.SchemaId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void SchemaIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.SchemaId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void ReferencingTableIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencingTableId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ReferencingTableIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencingTableId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ReferencingTableIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencingTableId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithReferencingTable()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p =>
                    p.Name == nameof(ForeignKeyEFCoreModel.ReferencingTableId)
                )
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(TableEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }

    [Fact]
    public void ReferencedTableIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencedTableId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ReferencedTableIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencedTableId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ReferencedTableIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(ForeignKeyEFCoreModel.ReferencedTableId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasManyToOneRelationshipWithReferencedTable()
    {
        IMutableForeignKey? fk = _entityType
            .GetForeignKeys()
            .SingleOrDefault(fk =>
                fk.Properties.Any(p =>
                    p.Name == nameof(ForeignKeyEFCoreModel.ReferencedTableId)
                )
            );
        Assert.NotNull(fk);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(typeof(TableEFCoreModel), fk.PrincipalEntityType.ClrType);
        Assert.False(fk.IsUnique);
    }

    [Fact]
    public void HasOneToManyRelationshipWithForeignKeyColumnsOnForeignKeyId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(ForeignKeyEFCoreModel.ColumnsNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(ForeignKeyColumnEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(
            nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId),
            fk.Properties[0].Name
        );
    }

    [Fact]
    public void HasNoManyToManyNavigations()
    {
        Assert.Empty(_entityType.GetSkipNavigations());
    }
}
