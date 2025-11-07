using ManaStorm.Data;
using ManaStorm.ModelsDTO;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;

namespace ManaStorm.Services;

public class CardCacheService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CardCacheService> _logger;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(1);
    private const string CacheKey = "AllCards";

    public CardCacheService(IServiceProvider serviceProvider, IMemoryCache memoryCache, ILogger<CardCacheService> logger)
    {
        _serviceProvider = serviceProvider;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<List<CardDTO>> GetAllCardsAsync()
    {
        if (!_memoryCache.TryGetValue(CacheKey, out List<CardDTO> cachedCards))
        {
            _logger.LogInformation("Cache miss. Loading cards from database.");

            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                MyDbContext dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();

                cachedCards = await dbContext.Cards
                    .Include(c => c.CardColors)
                    .ThenInclude(cc => cc.Color)
                    .Include(c => c.CardTypes)
                    .ThenInclude(ct => ct.Type)
                    .Select(c => new CardDTO
                    {
                        Id = c.Id,
                        Name = c.Name,
                        TypeList = c.CardTypes
                            .Select(ct => ct.Type.Name.Trim())
                            .OrderBy(name => name)
                            .ToList(),
                        OriginalImageUrl = c.OriginalImageUrl,
                        Color = string.Join("", c.CardColors.Select(cc => cc.Color.Name)),
                        RarityCode = c.RarityCode,
                        ManaCost = c.ConvertedManaCost.ToString(),
                        Power = c.Power,
                        Toughness = c.Toughness,
                        Text = c.Text,
                        Artist = c.Artist.FullName
                    })
                    .ToListAsync();
            }

            _memoryCache.Set(CacheKey, cachedCards, _cacheDuration);
            _logger.LogInformation($"Cache successfully loaded from database. {cachedCards.Count} cards loaded.");
        }
        return cachedCards;
    }
    
}
