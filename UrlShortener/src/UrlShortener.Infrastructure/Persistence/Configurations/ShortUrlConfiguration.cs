using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Infrastructure.Persistence.Configurations;

public class ShortUrlConfiguration : IEntityTypeConfiguration<ShortUrl>
{
    public void Configure(EntityTypeBuilder<ShortUrl> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Code)
            .HasConversion(
                code => code.Value,
                value => ShortUrlCode.LoadFromDatabase(value)
            )
            .HasMaxLength(ShortUrlCode.Length)
            .IsRequired();


        builder.Property(u => u.OriginalUrl)
            .HasConversion(
                url => url.Value,
                value => LongUrl.LoadFromDatabase(value)
            )
            .HasMaxLength(2048)
            .IsRequired();

        builder.HasIndex(u => u.Code)
            .IsUnique();
    }
}
