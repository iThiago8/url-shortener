using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Infrastructure.Persistence.Configurations
{
    public class ShortUrlConfiguration : IEntityTypeConfiguration<ShortUrl>
    {
        public void Configure(EntityTypeBuilder<ShortUrl> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Code)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(u => u.Code)
                .IsUnique();

            builder.Property(u => u.OriginalUrl)
                .IsRequired()
                .HasMaxLength(2048);

            builder.Property(s => s.Code)
                .HasConversion(
                    code => code.Value,
                    value => ShortUrlCode.Create(value).Value
                )
                .HasMaxLength(10)
                .IsRequired();


        }
    }
}
