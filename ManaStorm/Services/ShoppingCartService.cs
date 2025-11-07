using System.Text.Json;
using ManaStorm.ModelsDTO;
using ManaStorm.Models;

namespace ManaStorm.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private const string CartStorageKey = "manastorm-cart";
        private readonly ILocalStorageService _localStorageService;
        private List<CartItemDTO> _cartItems = new();
        private bool _isInitialized = false;
        
        public event Action OnCartUpdated;

        public ShoppingCartService(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }
        
        public async Task<List<CartItemDTO>> GetCartItemsAsync()
        {
            await LoadCartFromLocalStorageAsync();
            return _cartItems;
        }
        public async Task AddToCartAsync(CartItemDTO item)
        {
            await LoadCartFromLocalStorageAsync(); 
    
            CartItemDTO? existingItem = _cartItems.FirstOrDefault(i => i.CardId == item.CardId);
            if (existingItem == null)
            {
                _cartItems.Add(item);
                await SaveCartToLocalStorageAsync();
            }
            
            OnCartUpdated?.Invoke();
        }

        private async Task LoadCartFromLocalStorageAsync()
        {
            try
            {
                string cartJson = await _localStorageService.GetItemAsStringAsync(CartStorageKey);
                if (!string.IsNullOrEmpty(cartJson))
                {
                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    List<CartItemDTO> loadedItems = JsonSerializer.Deserialize<List<CartItemDTO>>(cartJson, options);
                    if (loadedItems != null)
                    {
                        _cartItems = loadedItems;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading cart: {ex.Message}");
                _cartItems = new List<CartItemDTO>();
            }
        }

        public async Task RemoveFromCartAsync(long cardId)
        {
            _cartItems.RemoveAll(i => i.CardId == cardId);
            await SaveCartToLocalStorageAsync();
            OnCartUpdated?.Invoke();
        }

        public async Task ClearCartAsync()
        {
            _cartItems.Clear();
            await SaveCartToLocalStorageAsync();
            OnCartUpdated?.Invoke();
        }
        public List<CartItemDTO> ApplyFilters(List<CartItemDTO> items, CardFilter filter)
{
    List<CartItemDTO> filtered = items.ToList();

    if (!string.IsNullOrEmpty(filter.SearchText))
    {
        filtered = filtered.Where(i => i.CardName.Contains(filter.SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    if (!string.IsNullOrEmpty(filter.SelectedCardType))
    {
        filtered = filtered.Where(i => i.TypeLine?.Contains(filter.SelectedCardType, StringComparison.OrdinalIgnoreCase) == true).ToList();
    }
    
    if (!string.IsNullOrEmpty(filter.Artist))
    {
        filtered = filtered.Where(i => string.Equals(i.Artist, filter.Artist, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    if (!string.IsNullOrEmpty(filter.SelectedRarity))
    {
        filtered = filtered.Where(i => 
            string.Equals(i.Rarity, filter.SelectedRarity, StringComparison.OrdinalIgnoreCase) || 
            (RarityNames.ContainsKey(filter.SelectedRarity) && 
             string.Equals(i.Rarity, RarityNames[filter.SelectedRarity], StringComparison.OrdinalIgnoreCase)) ||
            (RarityNames.ContainsValue(filter.SelectedRarity) && 
             RarityNames.Any(kv => string.Equals(kv.Value, filter.SelectedRarity, StringComparison.OrdinalIgnoreCase) && 
                                   string.Equals(kv.Key, i.Rarity, StringComparison.OrdinalIgnoreCase)))
        ).ToList();
    }

    if (filter.IsWhite || filter.IsBlue || filter.IsBlack || filter.IsRed || filter.IsGreen || filter.IsColorless)
    {
        filtered = filtered.Where(i =>
            (!filter.IsWhite || (i.Colors != null && i.Colors.Contains("White"))) &&
            (!filter.IsBlue || (i.Colors != null && i.Colors.Contains("Blue"))) &&
            (!filter.IsBlack || (i.Colors != null && i.Colors.Contains("Black"))) &&
            (!filter.IsRed || (i.Colors != null && i.Colors.Contains("Red"))) &&
            (!filter.IsGreen || (i.Colors != null && i.Colors.Contains("Green"))) &&
            (!filter.IsColorless || (i.Colors != null && i.Colors.Contains("Colorless")))
        ).ToList();
    }

    if (filter.MinManaValue > 0)
    {
        filtered = filtered.Where(i => i.ManaValue >= filter.MinManaValue).ToList();
    }
    
    if (filter.MaxManaValue > 0)
    {
        filtered = filtered.Where(i => i.ManaValue <= filter.MaxManaValue).ToList();
    }
    
    if (filter.MinPower > 0)
    {
        filtered = filtered.Where(i => i.Power >= filter.MinPower).ToList();
    }
    
    if (filter.MaxPower > 0)
    {
        filtered = filtered.Where(i => i.Power <= filter.MaxPower).ToList();
    }
    
    if (filter.MinToughness > 0)
    {
        filtered = filtered.Where(i => i.Toughness >= filter.MinToughness).ToList();
    }
    
    if (filter.MaxToughness > 0)
    {
        filtered = filtered.Where(i => i.Toughness <= filter.MaxToughness).ToList();
    }

    return filtered;
}

        public string GetColorName(string colorCode)
        {
            return colorCode switch
            {
                "W" => "White",
                "U" => "Blue",
                "B" => "Black",
                "R" => "Red",
                "G" => "Green",
                _ => colorCode
            };
        }
        
        private readonly Dictionary<string, string> RarityNames = new Dictionary<string, string>
        {
            { "C", "Common" },
            { "U", "Uncommon" },
            { "R", "Rare" },
            { "M", "Mythic" },
            { "S", "Special" },
            { "B", "Bonus" }
        };
        public string GetRarityName(string rarityCode)
        {
            return RarityNames.TryGetValue(rarityCode, out var name) ? name : rarityCode;
        }

        private async Task SaveCartToLocalStorageAsync()
        {
            try
            {
                string cartJson = JsonSerializer.Serialize(_cartItems);
                await _localStorageService.SetItemAsStringAsync(CartStorageKey, cartJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving cart: {ex.Message}");
            }
        }
        
    }
}