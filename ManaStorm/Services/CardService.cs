using ManaStorm.Data;
using ManaStorm.Models;
using Microsoft.EntityFrameworkCore;
using ManaStorm.ModelsDTO;

namespace ManaStorm.Services;
    public class CardService : ICardService
    {
        private readonly MyDbContext _dbContext;
        private readonly CardCacheService _cardCacheService;

        public CardService(MyDbContext dbContext, CardCacheService cardCacheService)
        {
            _dbContext = dbContext;
            _cardCacheService = cardCacheService;
        }

        public async Task<CardSearchResultDTO> GetCardsAsync(
            int pageSize,
            int pageNumber,
            string searchText,
            string cardType,
            string rarity,
            bool isWhite,
            bool isBlue,
            bool isBlack,
            bool isRed,
            bool isGreen,
            bool isColorless,
            int minManaValue,
            int maxManaValue,
            int minPower,
            int maxPower,
            int minToughness,
            int maxToughness,
            string artist)
        {
            List<CardDTO> allCards = await _cardCacheService.GetAllCardsAsync();
            Console.WriteLine($"All cards loaded from cache: {allCards.Count} cards.");

            IEnumerable<CardDTO> filteredCards = allCards
                .Where(c => string.IsNullOrEmpty(searchText) ||
                            c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .Where(c =>
                {
                    bool hasType = string.IsNullOrEmpty(cardType) ||
                                   c.TypeList.Any(t => t.Equals(cardType, StringComparison.OrdinalIgnoreCase));
                    return hasType;
                })
                .Where(c => string.IsNullOrEmpty(rarity) || c.RarityCode == rarity)
                .Where(c =>
                    (!isWhite || c.Color.Contains("White")) &&
                    (!isBlue || c.Color.Contains("Blue")) &&
                    (!isBlack || c.Color.Contains("Black")) &&
                    (!isRed || c.Color.Contains("Red")) &&
                    (!isGreen || c.Color.Contains("Green")) &&
                    (!isColorless || c.Color.Contains("Colorless")))
                .Where(c =>
                {
                    if (!int.TryParse(c.ManaCost, out int manaCost))
                        manaCost = 0;
                    bool passesMinFilter = minManaValue <= 0 || manaCost >= minManaValue;
                    bool passesMaxFilter = maxManaValue <= 0 || manaCost <= maxManaValue;
                    return passesMinFilter && passesMaxFilter;
                })
                .Where(c =>
                {
                    // Only apply filter if min/max values are set (greater than 0)
                    bool passesPowerFilter = true;
                    if (minPower > 0 || maxPower > 0)
                    {
                        // Handle null power as 0
                        if (c.Power == null)
                        {
                            // For null power, use 0 for comparison
                            passesPowerFilter = (minPower <= 0 || 0 >= minPower) &&
                                                (maxPower <= 0 || 0 <= maxPower);
                        }
                        else if (int.TryParse(c.Power, out int powerValue))
                        {
                            // Apply minimum filter if specified
                            if (minPower > 0)
                                passesPowerFilter = powerValue >= minPower;

                            // Apply maximum filter if specified and still passing minimum filter
                            if (passesPowerFilter && maxPower > 0)
                                passesPowerFilter = powerValue <= maxPower;
                        }
                        else
                        {
                            // If power can't be parsed as a number (like "*" or "X"), exclude card when filtering
                            passesPowerFilter = false;
                        }
                    }

                    // Same logic for toughness
                    bool passesToughnessFilter = true;
                    if (minToughness > 0 || maxToughness > 0)
                    {
                        // Handle null toughness as 0
                        if (c.Toughness == null)
                        {
                            // For null toughness, use 0 for comparison
                            passesToughnessFilter = (minToughness <= 0 || 0 >= minToughness) &&
                                                    (maxToughness <= 0 || 0 <= maxToughness);
                        }
                        else if (int.TryParse(c.Toughness, out int toughnessValue))
                        {
                            if (minToughness > 0)
                                passesToughnessFilter = toughnessValue >= minToughness;

                            if (passesToughnessFilter && maxToughness > 0)
                                passesToughnessFilter = toughnessValue <= maxToughness;
                        }
                        else
                        {
                            passesToughnessFilter = false;
                        }
                    }

                    return passesPowerFilter && passesToughnessFilter;
                })
                .Where(c => string.IsNullOrEmpty(artist) ||
                            (c.Artist != null && c.Artist.Equals(artist, StringComparison.OrdinalIgnoreCase)));
            
            int totalCards = filteredCards.Count();
            Console.WriteLine($"Total cards: {totalCards} cards.");
            int totalPages = (int)Math.Ceiling((double)totalCards / pageSize);

            List<CardDTO> paginatedCards = filteredCards
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CardDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = string.Join(", ", c.TypeList),
                    RarityCode = c.RarityCode,
                    Power = c.Power,
                    Toughness = c.Toughness,
                    OriginalImageUrl = c.OriginalImageUrl,
                    Text = c.Text,
                    TypeList = c.TypeList,
                    Artist = c.Artist
                })
                .ToList();

            return new CardSearchResultDTO
            {
                Cards = paginatedCards,
                TotalPages = totalPages,
                TotalCards = totalCards
            };
        }

        public async Task<CardDTO> GetCardByIdAsync(long cardId)
        {
            var card = await _dbContext.Cards
                .Include(c => c.CardColors)
                .ThenInclude(cc => cc.Color)
                .Include(c => c.CardTypes)
                .ThenInclude(ct => ct.Type)
                .Include(c => c.RarityCodeNavigation)
                .Include(c => c.Artist)
                .FirstOrDefaultAsync(c => c.Id == cardId);
                

            if (card == null)
            {
                throw new KeyNotFoundException($"Card with ID {cardId} not found.");
            }
            
            CardDTO cardDetails = new CardDTO
            {
                Id = card.Id,
                Name = card.Name,
                Type = card.Type,
                RarityCode = card.RarityCodeNavigation?.Name,
                ManaCost = card.ConvertedManaCost,
                Power = card.Power,
                Toughness = card.Toughness,
                Text = card.Text,
                OriginalImageUrl = card.OriginalImageUrl,
                Color = string.Join(", ", card.CardColors.Select(cc => cc.Color.Name)),
                Artist = card.Artist.FullName
            };

            return cardDetails;
        }

        public async Task<List<string>> GetCardRaritiesAsync()
        {
            List<CardDTO> allCards = await _cardCacheService.GetAllCardsAsync();
            return allCards
                .Select(c => c.RarityCode)
                .Distinct()
                .ToList();
        }

        public async Task<List<string>> GetCardTypesAsync()
            => await _dbContext.Types
                .OrderBy(t => t.Name)
                .Select(t => t.Name.Trim()) // Add Trim() here
                .Distinct()
                .ToListAsync();
        
        public async Task<List<string>> GetCardArtistsAsync()
        {
            List<CardDTO> allCards = await _cardCacheService.GetAllCardsAsync();
            return allCards
                .Select(c => c.Artist)
                .Where(artist => !string.IsNullOrEmpty(artist))
                .Distinct()
                .OrderBy(artist => artist)
                .ToList();
        }
        

}