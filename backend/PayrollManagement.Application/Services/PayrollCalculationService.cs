using PayrollManagement.Application.Models;
using PayrollManagement.Core.Entities;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Application.Services;

/// <summary>
/// Service for calculating payroll for employees with Indian tax rules
/// </summary>
public class PayrollCalculationService
{
    private readonly ITaxCalculationService _taxCalculationService;
    private readonly IConfigurationService _configService;

    public PayrollCalculationService(
        ITaxCalculationService taxCalculationService,
        IConfigurationService configService)
    {
        _taxCalculationService = taxCalculationService;
        _configService = configService;
    }

    /// <summary>
    /// Calculate payroll for a single employee
    /// </summary>
    /// <param name="employee">Employee details</param>
    /// <param name="run">Payroll run details</param>
    /// <param name="attendance">Attendance data</param>
    /// <param name="payStart">Pay period start date</param>
    /// <param name="payEnd">Pay period end date</param>
    /// <returns>Calculated payroll line</returns>
    public async Task<PayrollLine> CalculatePayrollForEmployee(
        Employee employee, 
        PayrollRun run, 
        AttendanceData attendance, 
        DateTime payStart, 
        DateTime payEnd)
    {
        var payrollLine = new PayrollLine
        {
            PayrollRunId = run.Id,
            EmployeeId = employee.Id,
            TotalWorkingDays = attendance.TotalWorkingDays,
            ActualWorkingDays = attendance.ActualWorkingDays,
            LopDays = attendance.LopDays,
            CalculatedAt = DateTime.UtcNow
        };

        // Step 1: Calculate proration factor for mid-month joining/resignation
        var prorationFactor = CalculateProrationFactor(employee, payStart, payEnd, attendance.TotalWorkingDays);
        payrollLine.IsProrated = prorationFactor < 1.0m;
        payrollLine.ProrationFactor = prorationFactor;

        // Step 2: Calculate base salary components with proration
        CalculateBaseSalaryComponents(payrollLine, employee.SalaryStructure, prorationFactor);

        // Step 3: Calculate LOP deduction
        CalculateLopDeduction(payrollLine, attendance);

        // Step 4: Calculate monthly incentive (half-yearly incentive / 6)
        CalculateMonthlyIncentive(payrollLine, employee.SalaryStructure, prorationFactor);

        // Step 5: Handle incentive recovery for resignations
        await CalculateIncentiveRecovery(payrollLine, employee, payStart, payEnd);

        // Step 6: Calculate gross pay
        CalculateGrossPay(payrollLine);

        // Step 7: Calculate statutory deductions (PF, ESI, PT)
        await CalculateStatutoryDeductions(payrollLine, employee);

        // Step 8: Calculate TDS
        await CalculateTds(payrollLine, employee, payStart);

        // Step 9: Calculate total deductions and net pay
        CalculateTotalDeductionsAndNetPay(payrollLine);

        // Step 10: Apply rounding rules
        ApplyRoundingRules(payrollLine);

        return payrollLine;
    }

    /// <summary>
    /// Calculate proration factor for mid-month joining/resignation
    /// </summary>
    private decimal CalculateProrationFactor(Employee employee, DateTime payStart, DateTime payEnd, int totalWorkingDays)
    {
        var payableDays = totalWorkingDays;

        // Check for mid-month joining
        if (employee.DateOfJoining > payStart)
        {
            var joiningDay = employee.DateOfJoining.Day;
            var totalDaysInCycle = (payEnd - payStart).Days + 1;
            var remainingDays = (payEnd - employee.DateOfJoining).Days + 1;
            payableDays = (int)Math.Ceiling((decimal)remainingDays * totalWorkingDays / totalDaysInCycle);
        }

        // Check for mid-month resignation
        if (employee.DateOfResignation.HasValue && employee.DateOfResignation.Value <= payEnd)
        {
            var resignationDay = employee.DateOfResignation.Value.Day;
            var totalDaysInCycle = (payEnd - payStart).Days + 1;
            var workedDays = (employee.DateOfResignation.Value - payStart).Days + 1;
            payableDays = (int)Math.Ceiling((decimal)workedDays * totalWorkingDays / totalDaysInCycle);
        }

        return Math.Min(1.0m, (decimal)payableDays / totalWorkingDays);
    }

    /// <summary>
    /// Calculate base salary components with proration
    /// </summary>
    private void CalculateBaseSalaryComponents(PayrollLine payrollLine, SalaryStructure? salaryStructure, decimal prorationFactor)
    {
        if (salaryStructure == null) return;

        payrollLine.BasicSalary = Math.Round(salaryStructure.BasicSalary * prorationFactor, 2);
        payrollLine.HraAmount = Math.Round(salaryStructure.HraAmount * prorationFactor, 2);
        payrollLine.ConveyanceAllowance = Math.Round(salaryStructure.ConveyanceAllowance * prorationFactor, 2);
        payrollLine.MedicalAllowance = Math.Round(salaryStructure.MedicalAllowance * prorationFactor, 2);
        payrollLine.SpecialAllowance = Math.Round(salaryStructure.SpecialAllowance * prorationFactor, 2);
        payrollLine.OtherAllowances = Math.Round(salaryStructure.OtherAllowances * prorationFactor, 2);
    }

    /// <summary>
    /// Calculate LOP (Loss of Pay) deduction
    /// </summary>
    private void CalculateLopDeduction(PayrollLine payrollLine, AttendanceData attendance)
    {
        if (attendance.LopDays > 0)
        {
            var dailyGross = (payrollLine.BasicSalary + payrollLine.HraAmount + 
                             payrollLine.ConveyanceAllowance + payrollLine.MedicalAllowance + 
                             payrollLine.SpecialAllowance + payrollLine.OtherAllowances) / attendance.TotalWorkingDays;
            
            payrollLine.LopAmount = Math.Round(dailyGross * attendance.LopDays, 2);
        }
    }

    /// <summary>
    /// Calculate monthly incentive from half-yearly incentive
    /// </summary>
    private void CalculateMonthlyIncentive(PayrollLine payrollLine, SalaryStructure? salaryStructure, decimal prorationFactor)
    {
        if (salaryStructure?.HalfYearlyIncentive > 0)
        {
            var monthlyIncentive = salaryStructure.HalfYearlyIncentive / 6;
            payrollLine.MonthlyIncentive = Math.Round(monthlyIncentive * prorationFactor, 2);
        }
    }

    /// <summary>
    /// Calculate incentive recovery for resignations during half-year slab
    /// TODO: Implement proper notice period and F&F rules as per company policy
    /// </summary>
    private async Task CalculateIncentiveRecovery(PayrollLine payrollLine, Employee employee, DateTime payStart, DateTime payEnd)
    {
        if (!employee.DateOfResignation.HasValue || employee.SalaryStructure?.HalfYearlyIncentive <= 0)
            return;

        var resignationDate = employee.DateOfResignation.Value;
        
        // Determine which half-year slab the resignation falls in
        var currentYear = payStart.Year;
        var firstHalfStart = new DateTime(currentYear, 1, 1);
        var firstHalfEnd = new DateTime(currentYear, 6, 30);
        var secondHalfStart = new DateTime(currentYear, 7, 1);
        var secondHalfEnd = new DateTime(currentYear, 12, 31);

        DateTime slabStart, slabEnd;
        if (resignationDate >= firstHalfStart && resignationDate <= firstHalfEnd)
        {
            slabStart = firstHalfStart;
            slabEnd = firstHalfEnd;
        }
        else
        {
            slabStart = secondHalfStart;
            slabEnd = secondHalfEnd;
        }

        // Calculate incentives already paid in this slab
        // TODO: Query database for actual incentives paid
        var monthsInSlab = resignationDate.Month - slabStart.Month + 1;
        var monthlyIncentive = employee.SalaryStructure.HalfYearlyIncentive / 6;
        var incentivesPaid = monthlyIncentive * monthsInSlab;

        // TODO: Apply notice period rules - if proper notice given, may not recover
        // For now, recover all incentives paid in the current slab
        payrollLine.IncentiveRecovery = Math.Round(incentivesPaid, 2);
    }

    /// <summary>
    /// Calculate gross pay
    /// </summary>
    private void CalculateGrossPay(PayrollLine payrollLine)
    {
        payrollLine.GrossPay = payrollLine.BasicSalary + payrollLine.HraAmount + 
                              payrollLine.ConveyanceAllowance + payrollLine.MedicalAllowance + 
                              payrollLine.SpecialAllowance + payrollLine.OtherAllowances + 
                              payrollLine.MonthlyIncentive + payrollLine.Reimbursements + 
                              payrollLine.TaxableReimbursements - payrollLine.LopAmount;
    }

    /// <summary>
    /// Calculate statutory deductions (PF, ESI, Professional Tax)
    /// </summary>
    private async Task CalculateStatutoryDeductions(PayrollLine payrollLine, Employee employee)
    {
        // PF Calculation
        if (employee.IsPfApplicable && await _configService.GetBoolConfigAsync(ConfigKeys.PF_ENABLED))
        {
            var pfPercentage = await _configService.GetDecimalConfigAsync(ConfigKeys.PF_EMPLOYEE_PERCENTAGE);
            var pfBase = payrollLine.BasicSalary + payrollLine.SpecialAllowance; // PF on Basic + DA/Special
            payrollLine.PfEmployeeContribution = Math.Round(pfBase * pfPercentage / 100, 2);
            payrollLine.PfEmployerContribution = payrollLine.PfEmployeeContribution; // Same as employee
        }

        // ESI Calculation
        if (employee.IsEsiApplicable && await _configService.GetBoolConfigAsync(ConfigKeys.ESI_ENABLED))
        {
            var esiCeiling = await _configService.GetDecimalConfigAsync(ConfigKeys.ESI_CEILING_AMOUNT);
            if (payrollLine.GrossPay <= esiCeiling)
            {
                var esiEmployeePercentage = await _configService.GetDecimalConfigAsync(ConfigKeys.ESI_EMPLOYEE_PERCENTAGE);
                var esiEmployerPercentage = await _configService.GetDecimalConfigAsync(ConfigKeys.ESI_EMPLOYER_PERCENTAGE);
                
                payrollLine.EsiEmployeeContribution = Math.Round(payrollLine.GrossPay * esiEmployeePercentage / 100, 2);
                payrollLine.EsiEmployerContribution = Math.Round(payrollLine.GrossPay * esiEmployerPercentage / 100, 2);
            }
        }

        // Professional Tax Calculation
        if (employee.IsProfessionalTaxApplicable)
        {
            payrollLine.ProfessionalTax = await _taxCalculationService.CalculateProfessionalTax(
                payrollLine.GrossPay, employee.Company.State);
        }
    }

    /// <summary>
    /// Calculate TDS (Tax Deducted at Source)
    /// </summary>
    private async Task CalculateTds(PayrollLine payrollLine, Employee employee, DateTime payStart)
    {
        var financialYear = payStart.Month >= 4 ? payStart.Year : payStart.Year - 1;
        
        // Annualize the salary for TDS calculation
        var annualGross = payrollLine.GrossPay * 12;
        
        // Calculate annual tax liability
        var annualTax = await _taxCalculationService.CalculateIncomeTax(
            annualGross, employee.TaxRegime, financialYear);
        
        // Convert to monthly TDS
        payrollLine.TdsAmount = Math.Round(annualTax / 12, 2);
    }

    /// <summary>
    /// Calculate total deductions and net pay
    /// </summary>
    private void CalculateTotalDeductionsAndNetPay(PayrollLine payrollLine)
    {
        payrollLine.TotalDeductions = payrollLine.PfEmployeeContribution + 
                                     payrollLine.EsiEmployeeContribution + 
                                     payrollLine.ProfessionalTax + 
                                     payrollLine.TdsAmount + 
                                     payrollLine.OtherDeductions + 
                                     payrollLine.IncentiveRecovery;

        payrollLine.NetPay = payrollLine.GrossPay - payrollLine.TotalDeductions;
    }

    /// <summary>
    /// Apply rounding rules to final amounts
    /// </summary>
    private void ApplyRoundingRules(PayrollLine payrollLine)
    {
        // TODO: Get rounding rules from configuration
        // For now, round to nearest rupee
        payrollLine.NetPay = Math.Round(payrollLine.NetPay, 0, MidpointRounding.AwayFromZero);
        payrollLine.TotalDeductions = Math.Round(payrollLine.TotalDeductions, 0, MidpointRounding.AwayFromZero);
    }
}

/// <summary>
/// Interface for configuration service
/// </summary>
public interface IConfigurationService
{
    Task<bool> GetBoolConfigAsync(string key);
    Task<decimal> GetDecimalConfigAsync(string key);
    Task<string> GetStringConfigAsync(string key);
}
