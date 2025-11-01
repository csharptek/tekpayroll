namespace PayrollManagement.Application.Models;

/// <summary>
/// Represents attendance data for payroll calculation
/// </summary>
public class AttendanceData
{
    public int EmployeeId { get; set; }
    public int TotalWorkingDays { get; set; }
    public int ActualWorkingDays { get; set; }
    public decimal LopDays { get; set; }
    public decimal OvertimeHours { get; set; }
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
}
