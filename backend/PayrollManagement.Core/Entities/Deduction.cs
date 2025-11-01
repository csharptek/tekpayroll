using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents deductions in salary structure
/// </summary>
public class Deduction
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    
    public DeductionType Type { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal Percentage { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Foreign Keys
    public int? SalaryStructureId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual SalaryStructure? SalaryStructure { get; set; }
}
