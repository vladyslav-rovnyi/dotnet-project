namespace ManaStorm.ModelsDTO;

public class CardSearchResultDTO
{
    public List<CardDTO> Cards { get; set; } = new();
    public int TotalPages { get; set; }
    public int TotalCards { get; set; }
}
