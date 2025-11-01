using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents professional tax configuration by state
/// </summary>
public class ProfessionalTax
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string StateName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(10)]
    public string StateCode { get; set; } = string.Empty;
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MinIncome { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxIncome { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(500)]
    public string? Description { get; set; }
}
