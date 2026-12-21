using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations;

public sealed record ForeignKeyColumnConfiguration
    : IEntityTypeConfiguration<ForeignKeyColumnEFCoreModel>
{
    public void Configure(EntityTypeBuilder<ForeignKeyColumnEFCoreModel> builder)
    {
        _ = builder.HasKey(x => new { x.ForeignKeyId, x.ReferencingColumnId });

        builder
            .Property(x => x.ForeignKeyId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.Position)
            .IsRequired()
            .HasConversion(new IntTypeConverter())
            .Metadata.SetValueComparer(new NumberValueComparer<int>());

        _ = builder.HasIndex(x => new { x.ForeignKeyId, x.Position }).IsUnique();

        builder
            .Property(x => x.ReferencingColumnId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.ReferencedColumnId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        _ = builder
            .HasOne(x => x.ReferencingColumnNavigation)
            .WithMany()
            .HasForeignKey(x => x.ReferencingColumnId);

        _ = builder
            .HasOne(x => x.ReferencedColumnNavigation)
            .WithMany()
            .HasForeignKey(x => x.ReferencedColumnId);
    }
}
