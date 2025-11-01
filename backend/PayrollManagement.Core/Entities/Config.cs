using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents system configuration settings
/// </summary>
public class Config
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(1000)]
    public string Value { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Static class containing configuration keys
/// </summary>
public static class ConfigKeys
{
    // PF Configuration
    public const string PF_ENABLED = "PF_ENABLED";
    public const string PF_EMPLOYEE_PERCENTAGE = "PF_EMPLOYEE_PERCENTAGE";
    public const string PF_EMPLOYER_PERCENTAGE = "PF_EMPLOYER_PERCENTAGE";
    public const string PF_CEILING_AMOUNT = "PF_CEILING_AMOUNT";
    
    // ESI Configuration
    public const string ESI_ENABLED = "ESI_ENABLED";
    public const string ESI_EMPLOYEE_PERCENTAGE = "ESI_EMPLOYEE_PERCENTAGE";
    public const string ESI_EMPLOYER_PERCENTAGE = "ESI_EMPLOYER_PERCENTAGE";
    public const string ESI_CEILING_AMOUNT = "ESI_CEILING_AMOUNT";
    
    // Payroll Configuration
    public const string PAYROLL_CYCLE_START_DAY = "PAYROLL_CYCLE_START_DAY";
    public const string PAYROLL_CYCLE_END_DAY = "PAYROLL_CYCLE_END_DAY";
    public const string PAYROLL_PAYOUT_DAY = "PAYROLL_PAYOUT_DAY";
    
    // Rounding Configuration
    public const string ROUNDING_PRECISION = "ROUNDING_PRECISION";
    public const string ROUNDING_METHOD = "ROUNDING_METHOD";
    
    // Company Configuration
    public const string COMPANY_NAME = "COMPANY_NAME";
    public const string COMPANY_ADDRESS = "COMPANY_ADDRESS";
    public const string COMPANY_PAN = "COMPANY_PAN";
    public const string COMPANY_TAN = "COMPANY_TAN";
}
