using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManaStorm.Models
{
    [Table("cart_items")]
    public class CartItem
    {
        [Column("id")]
        public int Id { get; set; }
        
        [Column("user_id")]
        public int UserId { get; set; }
        
        [Column("card_id")]
        public long CardId { get; set; }
        
        [Column("quantity")]
        public int Quantity { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        
        [ForeignKey("UserId")]
        public User User { get; set; }
        
        [ForeignKey("CardId")]
        public Card Card { get; set; }
    }
}