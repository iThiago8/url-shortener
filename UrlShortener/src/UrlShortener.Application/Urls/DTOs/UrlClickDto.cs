using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Urls.DTOs
{
    public class UrlClickDto
    {
        public Guid Id { get; set; }
        public Guid ShortUrlId { get; set; }
        public DateTime ClickedAt { get; set; }
        public string? Country { get; set; }
        public string? Device { get; set; }

        public ShortUrl ShortUrl { get; set; }
    }
}
