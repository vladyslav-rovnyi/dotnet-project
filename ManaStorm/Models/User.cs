using System;
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;
        
        namespace ManaStorm.Models
        {
            [Table("users")]
            public class User
            {
                [Column("id")]
                public int Id { get; set; }
    
                [Column("username")]
                public string Username { get; set; } = string.Empty;
    
                [Column("email")]
                public string Email { get; set; } = string.Empty;
    
                [Column("password")]
                public string Password { get; set; } = string.Empty;
    
                [Column("created_at")]
                public DateTime? CreatedAt { get; set; }
            }
        }