using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents income tax slabs for different tax regimes
/// </summary>
public class TaxSlab
{
    public int Id { get; set; }
    
    public TaxRegime TaxRegime { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MinIncome { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxIncome { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal TaxRate { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal FixedAmount { get; set; }
    
    public int FinancialYear { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(500)]
    public string? Description { get; set; }
}
