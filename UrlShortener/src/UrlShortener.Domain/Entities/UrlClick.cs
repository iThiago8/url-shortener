using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrlShortener.Domain.Entities
{
    public class UrlClick
    {
        public Guid Id { get; set; }
        public Guid ShortUrlId { get; set; }
        public DateTime ClickedAt { get; set; }
        public string? Country { get; set; }
        public string? Device { get; set; }
    }
}
