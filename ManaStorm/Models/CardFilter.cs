using System.ComponentModel.DataAnnotations;
namespace ManaStorm.Models;

public class CardFilter : IValidatableObject
{
    [StringLength(100, ErrorMessage = "Search text cannot exceed 100 characters.")]
    public string SearchText { get; set; } = "";
    
    public string Artist { get; set; } = string.Empty;
    
    public bool IsWhite { get; set; }
    public bool IsBlue { get; set; }
    public bool IsBlack { get; set; }
    public bool IsRed { get; set; }
    public bool IsGreen { get; set; }
    public bool IsColorless { get; set; }
        
    public string SelectedCardType { get; set; } = "";
    public string SelectedRarity { get; set; } = "";
        
    [Range(0, 16, ErrorMessage = "Min Mana Value must be between 0 and 16.")]
    public int MinManaValue { get; set; } = 0;
        
    [Range(0, 16, ErrorMessage = "Max Mana Value must be between 0 and 16.")]
    public int MaxManaValue { get; set; } = 16;
        
    [Range(0, 99, ErrorMessage = "Min Power must be between 0 and 99.")]
    public int MinPower { get; set; } = 0;
        
    [Range(0, 99, ErrorMessage = "Max Power must be between 0 and 99.")]
    public int MaxPower { get; set; } = 99;
        
    [Range(0, 99, ErrorMessage = "Min Toughness must be between 0 and 99.")]
    public int MinToughness { get; set; } = 0;
        
    [Range(0, 99, ErrorMessage = "Max Toughness must be between 0 and 99.")]
    public int MaxToughness { get; set; } = 99;


    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinManaValue > MaxManaValue)
            yield return new ValidationResult("Min Mana Value cannot be greater than Max Mana Value", 
                new[] { nameof(MinManaValue) });
        
        if (MinPower > MaxPower)
            yield return new ValidationResult("Min Power cannot be greater than Max Power", 
                new[] { nameof(MinPower) });
        
        if (MinToughness > MaxToughness)
            yield return new ValidationResult("Min Toughness cannot be greater than Max Toughness", 
                new[] { nameof(MinToughness) });
    }
}