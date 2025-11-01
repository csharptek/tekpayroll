using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents individual employee payroll calculation for a specific payroll run
/// </summary>
public class PayrollLine
{
    public int Id { get; set; }
    
    // Foreign Keys
    public int PayrollRunId { get; set; }
    public int EmployeeId { get; set; }
    
    // Salary Components
    [Column(TypeName = "decimal(18,2)")]
    public decimal BasicSalary { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal HraAmount { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal ConveyanceAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MedicalAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal SpecialAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherAllowances { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlyIncentive { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Reimbursements { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxableReimbursements { get; set; }
    
    // Attendance & LOP
    public int TotalWorkingDays { get; set; }
    public int ActualWorkingDays { get; set; }
    public decimal LopDays { get; set; }
    public decimal LopAmount { get; set; }
    
    // Proration
    public bool IsProrated { get; set; }
    public decimal ProrationFactor { get; set; } = 1.0m;
    
    // Deductions
    [Column(TypeName = "decimal(18,2)")]
    public decimal PfEmployeeContribution { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal PfEmployerContribution { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal EsiEmployeeContribution { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal EsiEmployerContribution { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal ProfessionalTax { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TdsAmount { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherDeductions { get; set; }
    
    // Incentive Recovery (for resignations)
    [Column(TypeName = "decimal(18,2)")]
    public decimal IncentiveRecovery { get; set; }
    
    // Totals
    [Column(TypeName = "decimal(18,2)")]
    public decimal GrossPay { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalDeductions { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal NetPay { get; set; }
    
    // Metadata
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(500)]
    public string? Notes { get; set; }
    
    public bool IsManuallyAdjusted { get; set; }
    
    // Navigation properties
    public virtual PayrollRun PayrollRun { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;
    public virtual ICollection<Adjustment> Adjustments { get; set; } = new List<Adjustment>();
    public virtual Payslip? Payslip { get; set; }
}
