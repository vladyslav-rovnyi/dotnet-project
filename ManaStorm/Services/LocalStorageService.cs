using Blazored.LocalStorage;
namespace ManaStorm.Services;

public class LocalStorageService : ILocalStorageService
{
    private readonly Blazored.LocalStorage.ILocalStorageService _blazoredLocalStorage;
        
    public LocalStorageService(Blazored.LocalStorage.ILocalStorageService blazoredLocalStorage)
    {
        _blazoredLocalStorage = blazoredLocalStorage;
    }
        
    public async Task<string> GetItemAsStringAsync(string key)
    {
        string? result = await _blazoredLocalStorage.GetItemAsStringAsync(key);
        return result ?? string.Empty;
    }
        
    public async Task SetItemAsStringAsync(string key, string value)
    {
        await _blazoredLocalStorage.SetItemAsStringAsync(key, value);
    }
        
    public async Task RemoveItemAsync(string key)
    {
        await _blazoredLocalStorage.RemoveItemAsync(key);
    }
    
}