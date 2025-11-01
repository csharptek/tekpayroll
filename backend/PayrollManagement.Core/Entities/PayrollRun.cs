using System.ComponentModel.DataAnnotations;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents a payroll run for a specific period
/// </summary>
public class PayrollRun
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    
    public PayrollRunStatus Status { get; set; } = PayrollRunStatus.Draft;
    
    public int TotalEmployees { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    
    // Foreign Keys
    public int CompanyId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
    
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }
    
    public DateTime? ApprovedAt { get; set; }
    
    [MaxLength(100)]
    public string? LockedBy { get; set; }
    
    public DateTime? LockedAt { get; set; }
    
    // Navigation properties
    public virtual Company Company { get; set; } = null!;
    public virtual ICollection<PayrollLine> PayrollLines { get; set; } = new List<PayrollLine>();
    
    // Computed properties
    public bool IsEditable => Status == PayrollRunStatus.Draft || Status == PayrollRunStatus.Generated;
    public bool CanGeneratePayslips => Status == PayrollRunStatus.Approved || Status == PayrollRunStatus.Locked;
}
