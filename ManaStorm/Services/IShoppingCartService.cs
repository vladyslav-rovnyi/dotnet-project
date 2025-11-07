using ManaStorm.ModelsDTO;
using ManaStorm.Models; 

namespace ManaStorm.Services
{
    public interface IShoppingCartService
    {
        event Action OnCartUpdated;
        Task<List<CartItemDTO>> GetCartItemsAsync();
        Task AddToCartAsync(CartItemDTO item);
        Task RemoveFromCartAsync(long cardId);
        Task ClearCartAsync();
        List<CartItemDTO> ApplyFilters(List<CartItemDTO> items, CardFilter filters);
        string GetColorName(string colorCode);
        string GetRarityName(string rarityCode);
    }
}