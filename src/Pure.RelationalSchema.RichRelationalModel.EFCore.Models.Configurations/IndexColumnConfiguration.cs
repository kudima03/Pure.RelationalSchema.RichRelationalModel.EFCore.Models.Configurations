using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations;

public sealed record IndexColumnConfiguration
    : IEntityTypeConfiguration<IndexColumnEFCoreModel>
{
    public void Configure(EntityTypeBuilder<IndexColumnEFCoreModel> builder)
    {
        _ = builder.HasKey(x => new { x.IndexId, x.ColumnId });

        builder
            .Property(x => x.IndexId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.Position)
            .IsRequired()
            .HasConversion(new IntTypeConverter())
            .Metadata.SetValueComparer(new NumberValueComparer<int>());

        _ = builder.HasIndex(x => new { x.IndexId, x.Position }).IsUnique();

        builder
            .Property(x => x.ColumnId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        _ = builder
            .HasOne(x => x.ColumnNavigation)
            .WithMany()
            .HasForeignKey(x => x.ColumnId);
    }
}
