using System.ComponentModel.DataAnnotations;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents an employee in the payroll system
/// </summary>
public class Employee
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [MaxLength(15)]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [MaxLength(12)]
    public string AadharNumber { get; set; } = string.Empty;
    
    [MaxLength(10)]
    public string PanNumber { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string PfNumber { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string EsiNumber { get; set; } = string.Empty;
    
    [MaxLength(30)]
    public string BankAccountNumber { get; set; } = string.Empty;
    
    [MaxLength(11)]
    public string IfscCode { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string BankName { get; set; } = string.Empty;
    
    public DateTime DateOfJoining { get; set; }
    public DateTime? DateOfResignation { get; set; }
    
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public TaxRegime TaxRegime { get; set; } = TaxRegime.New;
    
    public bool IsPfApplicable { get; set; } = true;
    public bool IsEsiApplicable { get; set; } = true;
    public bool IsProfessionalTaxApplicable { get; set; } = true;
    
    // Foreign Keys
    public int CompanyId { get; set; }
    public int? SalaryStructureId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Company Company { get; set; } = null!;
    public virtual SalaryStructure? SalaryStructure { get; set; }
    public virtual ICollection<PayrollLine> PayrollLines { get; set; } = new List<PayrollLine>();
    public virtual ICollection<Adjustment> Adjustments { get; set; } = new List<Adjustment>();
    public virtual ICollection<Payslip> Payslips { get; set; } = new List<Payslip>();
    
    // Computed properties
    public string FullName => $"{FirstName} {LastName}".Trim();
    public bool IsResigned => DateOfResignation.HasValue;
}
