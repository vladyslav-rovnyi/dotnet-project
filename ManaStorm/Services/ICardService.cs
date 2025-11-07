namespace ManaStorm.Services;
using ModelsDTO;
using Models;
public interface ICardService
{
    Task<CardDTO> GetCardByIdAsync(long cardId);
    Task<CardSearchResultDTO> GetCardsAsync(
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
        string artist);
    Task<List<string>> GetCardRaritiesAsync();
    Task<List<string>> GetCardTypesAsync();
    Task<List<string>> GetCardArtistsAsync();
}
