using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents salary structure for employees
/// </summary>
public class SalaryStructure
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal BasicSalary { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal HraAmount { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal HraPercentage { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal ConveyanceAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal MedicalAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal SpecialAllowance { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherAllowances { get; set; }
    
    // Half-yearly incentive configuration
    [Column(TypeName = "decimal(18,2)")]
    public decimal HalfYearlyIncentive { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<Allowance> Allowances { get; set; } = new List<Allowance>();
    public virtual ICollection<Deduction> Deductions { get; set; } = new List<Deduction>();
    
    // Computed properties
    [NotMapped]
    public decimal GrossSalary => BasicSalary + HraAmount + ConveyanceAllowance + 
                                  MedicalAllowance + SpecialAllowance + OtherAllowances;
    
    [NotMapped]
    public decimal MonthlyIncentive => HalfYearlyIncentive / 6;
}
