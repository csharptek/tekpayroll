using System.ComponentModel.DataAnnotations;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents generated payslip for an employee
/// </summary>
public class Payslip
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string PayslipNumber { get; set; } = string.Empty;
    
    // Foreign Keys
    public int PayrollLineId { get; set; }
    public int EmployeeId { get; set; }
    
    [MaxLength(500)]
    public string? PdfFilePath { get; set; }
    
    [MaxLength(200)]
    public string? BlobUrl { get; set; }
    
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(100)]
    public string? GeneratedBy { get; set; }
    
    public bool IsEmailSent { get; set; }
    public DateTime? EmailSentAt { get; set; }
    
    // Navigation properties
    public virtual PayrollLine PayrollLine { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;
}
