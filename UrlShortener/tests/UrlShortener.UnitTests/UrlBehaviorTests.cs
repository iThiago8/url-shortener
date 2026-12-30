using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Urls.Commands.CreateShortUrl;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.UnitTests;

public class UrlBehaviorTests
{
    [Theory]
    [InlineData("https://example.com")]
    [InlineData("http://example.com/path?value=1")]
    public void LongUrl_AcceptsHttpAndHttps(string value)
    {
        var result = LongUrl.Create(value);

        Assert.True(result.IsSuccess);
        Assert.Equal(value, result.Value!.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("example.com")]
    [InlineData("ftp://example.com")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///tmp/example")]
    public void LongUrl_RejectsInvalidOrUnsupportedUrl(string value)
    {
        Assert.False(LongUrl.Create(value).IsSuccess);
    }

    [Fact]
    public void LongUrl_RejectsValuesExceedingDatabaseLimit()
    {
        Assert.False(LongUrl.Create("https://example.com/" + new string('a', 2048)).IsSuccess);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("aB12345")]
    [InlineData("a-b_c")]
    public void ShortCode_AcceptsUrlSafeCodes(string value)
    {
        var result = ShortUrlCode.Create(value);

        Assert.True(result.IsSuccess);
        Assert.Equal(value, result.Value!.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("too-long")]
    [InlineData("API")]
    [InlineData("swagger")]
    [InlineData("a/b")]
    [InlineData("a?b")]
    [InlineData("a b")]
    [InlineData("é")]
    public void ShortCode_RejectsInvalidOrReservedCodes(string value)
    {
        Assert.False(ShortUrlCode.Create(value).IsSuccess);
    }

    [Fact]
    public void ShortUrl_IsActiveAfterCreationAndInactiveAfterDeactivation()
    {
        var url = ShortUrl.Create(LongUrl.Create("https://example.com").Value!,
            ShortUrlCode.Create("demo123").Value!).Value!;

        Assert.True(url.IsActive);
        Assert.NotEqual(Guid.Empty, url.Id);
        Assert.False(url.IsExpired());
        Assert.Null(url.DeactivatedAt);

        url.Deactivate();

        Assert.False(url.IsActive);
        Assert.NotNull(url.DeactivatedAt);
    }

    [Fact]
    public void CommandValidator_RejectsAnOverlongCustomCode()
    {
        var validator = new CreateShortUrlCommandValidator();

        Assert.False(validator.Validate(new CreateShortUrlCommand("https://example.com", "12345678")).IsValid);
    }

    [Fact]
    public void CommandValidator_AllowsOmittingCustomCode()
    {
        var validator = new CreateShortUrlCommandValidator();

        Assert.True(validator.Validate(new CreateShortUrlCommand("https://example.com")).IsValid);
    }

    [Fact]
    public async Task Handler_CreatesAnActiveUrlWithCustomCode()
    {
        var repository = new TestRepository();
        var handler = new CreateShortUrlHandler(repository, new TestGenerator(), new TestUrlService());

        var result = await handler.Handle(new CreateShortUrlCommand("https://example.com", "demo123"), default);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value!.IsActive);
        Assert.Equal("http://localhost:5162/demo123", result.Value.ShortUrl);
        Assert.NotNull(repository.Created);
    }

    [Fact]
    public async Task Handler_RejectsAnExistingCustomCode()
    {
        var repository = new TestRepository { Collisions = 1 };
        var handler = new CreateShortUrlHandler(repository, new TestGenerator(), new TestUrlService());

        var result = await handler.Handle(new CreateShortUrlCommand("https://example.com", "demo123"), default);

        Assert.False(result.IsSuccess);
        Assert.Null(repository.Created);
    }

    [Theory]
    [InlineData(9, true)]
    [InlineData(10, false)]
    public async Task Handler_ChecksAllTenAttemptsBeforeGivingUp(int collisions, bool expectedSuccess)
    {
        var repository = new TestRepository { Collisions = collisions };
        var handler = new CreateShortUrlHandler(repository, new TestGenerator(), new TestUrlService());

        var result = await handler.Handle(new CreateShortUrlCommand("https://example.com"), default);

        Assert.Equal(expectedSuccess, result.IsSuccess);
        Assert.Equal(10, repository.Lookups);
    }

    private sealed class TestGenerator : IShortUrlCodeGenerator
    {
        public ShortUrlCode Generate() => ShortUrlCode.Create("test123").Value!;
    }

    private sealed class TestUrlService : IUrlService
    {
        public string GetBaseUrl() => "http://localhost:5162";
    }

    private sealed class TestRepository : IShortUrlRepository
    {
        public int Collisions { get; init; }
        public int Lookups { get; private set; }
        public ShortUrl? Created { get; private set; }

        public Task<bool> CodeExistsAsync(ShortUrlCode code) =>
            Task.FromResult(++Lookups <= Collisions);

        public Task<ShortUrl> CreateAsync(ShortUrl url)
        {
            Created = url;
            return Task.FromResult(url);
        }

        public Task<ShortUrl?> GetByCodeAsync(ShortUrlCode code) => Task.FromResult<ShortUrl?>(null);
        public Task<ShortUrl?> GetByIdAsync(Guid id) => Task.FromResult<ShortUrl?>(null);
        public Task<IEnumerable<ShortUrl>?> GetAllAsync() => Task.FromResult<IEnumerable<ShortUrl>?>(Array.Empty<ShortUrl>());
        public Task DeleteAsync(ShortUrl shortUrl) => Task.CompletedTask;
    }
}
