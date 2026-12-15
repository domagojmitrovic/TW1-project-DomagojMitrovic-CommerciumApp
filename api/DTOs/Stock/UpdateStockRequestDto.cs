using System.ComponentModel.DataAnnotations;

namespace api.DTOs.Stock;

public class UpdateStockRequestDto
{
    public int Id { get; set; }
    [Required]
    [MinLength(2,ErrorMessage = "At least 2 characters")]
    [MaxLength(5)]
    public string Symbol { get; set; } = string.Empty;
    [Required]
    [MinLength(3,ErrorMessage = "At least 5 characters")]
    [MaxLength(50)]
    public string CompanyName { get; set; } =string.Empty;
    [Required]
    [Range(1,1000000)]
    public decimal Price { get; set; }
    [Required]
    [Range(0.001,100)]
    public decimal Dividend { get; set; }
    [Required]
    [MinLength(5,ErrorMessage = "At least 5 characters")]
    [MaxLength(200)]
    public string Industry { get; set; } = string.Empty;
    [Required]
    [Range(1,999_000_000_000_000)]
    public long MarketCap { get; set; }
}