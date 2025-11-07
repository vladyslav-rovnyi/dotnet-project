using System.Collections.Generic;

namespace ManaStorm.Models
{
    public class CardSearchResult
    {
        public List<Card> Cards { get; set; } = new List<Card>();
        public int TotalPages { get; set; }
    }
}