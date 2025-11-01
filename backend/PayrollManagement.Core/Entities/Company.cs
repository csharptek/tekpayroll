using System.ComponentModel.DataAnnotations;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents a company in the payroll system
/// </summary>
public class Company
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string PanNumber { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string TanNumber { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string PfNumber { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string EsiNumber { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string State { get; set; } = string.Empty;
    
    public bool IsPfEnabled { get; set; } = true;
    public bool IsEsiEnabled { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<PayrollRun> PayrollRuns { get; set; } = new List<PayrollRun>();
}
