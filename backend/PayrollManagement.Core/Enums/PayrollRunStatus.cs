namespace PayrollManagement.Core.Enums;

/// <summary>
/// Payroll run status enumeration
/// </summary>
public enum PayrollRunStatus
{
    Draft = 1,
    Generated = 2,
    Approved = 3,
    Locked = 4,
    Processed = 5,
    Cancelled = 6
}
