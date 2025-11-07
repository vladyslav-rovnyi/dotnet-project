namespace ManaStorm.ModelsDTO;

public class CardDTO
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Artist { get; init; }
    public string OriginalImageUrl { get; init; }
    public string Color { get; init; } 
    public List<ColorDTO> Colors { get; init; } = new();
    public string Type { get; init; }
    public string Text { get; init; }
    public string Power { get; init; }
    public string Toughness { get; init; }
    public string RarityCode { get; init; }
    public string ManaCost { get; init; }
    
    public List<string> TypeList { get; init; } = new();
    
}