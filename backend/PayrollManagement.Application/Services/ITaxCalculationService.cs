using PayrollManagement.Core.Enums;

namespace PayrollManagement.Application.Services;

/// <summary>
/// Interface for tax calculation service
/// </summary>
public interface ITaxCalculationService
{
    Task<decimal> CalculateIncomeTax(decimal annualIncome, TaxRegime taxRegime, int financialYear);
    Task<decimal> CalculateProfessionalTax(decimal monthlyIncome, string state);
    decimal CalculateHraExemption(decimal basicSalary, decimal hraReceived, decimal rentPaid, bool isMetroCity);
    decimal CalculateStandardDeduction(decimal annualIncome, TaxRegime taxRegime);
    decimal CalculateSection80CDeduction(decimal investments, TaxRegime taxRegime);
}
