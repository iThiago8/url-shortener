using UrlShortener.Domain.Entities;

namespace UrlShortener.Domain.Interfaces;

public interface IUrlClickRepository
{
    Task<UrlClick> RegisterClick(UrlClick click);
    Task<int> GetClicksCount(Guid shortUrlId, DateTime? startDate, DateTime endDate);
}