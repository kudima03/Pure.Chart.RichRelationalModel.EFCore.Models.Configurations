using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.Chart.RichRelationalModel.EFCore.Models.Configurations;

public sealed record ChartSeriesConfiguration
    : IEntityTypeConfiguration<ChartSeriesEFCoreModel>
{
    public void Configure(EntityTypeBuilder<ChartSeriesEFCoreModel> builder)
    {
        _ = builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever()
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.Legend)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .HasMaxLength(64)
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.XAxisSource)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.YAxisSource)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.LineType)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .HasMaxLength(16)
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.Color)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .HasMaxLength(7)
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.ChartId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());
    }
}
