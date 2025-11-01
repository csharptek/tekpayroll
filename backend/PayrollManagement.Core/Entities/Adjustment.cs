using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents manual adjustments to payroll calculations
/// </summary>
public class Adjustment
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;
    
    public AdjustmentType Type { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    
    [MaxLength(500)]
    public string? Reason { get; set; }
    
    // Foreign Keys
    public int? EmployeeId { get; set; }
    public int? PayrollLineId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Employee? Employee { get; set; }
    public virtual PayrollLine? PayrollLine { get; set; }
}
