using PayrollManagement.Core.Entities;
using PayrollManagement.Core.Enums;
using PayrollManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PayrollManagement.Application.Services;

/// <summary>
/// Service for calculating various taxes (Income Tax, Professional Tax)
/// </summary>
public class TaxCalculationService : ITaxCalculationService
{
    private readonly PayrollDbContext _context;

    public TaxCalculationService(PayrollDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Calculate annual income tax based on tax regime and financial year
    /// TODO: Verify latest government tax slabs and rules for accuracy
    /// </summary>
    /// <param name="annualIncome">Annual taxable income</param>
    /// <param name="taxRegime">Tax regime (Old/New)</param>
    /// <param name="financialYear">Financial year</param>
    /// <returns>Annual tax amount</returns>
    public async Task<decimal> CalculateIncomeTax(decimal annualIncome, TaxRegime taxRegime, int financialYear)
    {
        var taxSlabs = await _context.TaxSlabs
            .Where(ts => ts.TaxRegime == taxRegime && 
                        ts.FinancialYear == financialYear && 
                        ts.IsActive)
            .OrderBy(ts => ts.MinIncome)
            .ToListAsync();

        if (!taxSlabs.Any())
        {
            // Fallback to current year tax slabs if specific year not found
            taxSlabs = await _context.TaxSlabs
                .Where(ts => ts.TaxRegime == taxRegime && ts.IsActive)
                .OrderBy(ts => ts.MinIncome)
                .ToListAsync();
        }

        decimal totalTax = 0;
        decimal remainingIncome = annualIncome;

        foreach (var slab in taxSlabs)
        {
            if (remainingIncome <= 0) break;

            var slabIncome = Math.Min(remainingIncome, slab.MaxIncome - slab.MinIncome + 1);
            if (annualIncome > slab.MinIncome)
            {
                var taxableInSlab = Math.Min(slabIncome, annualIncome - slab.MinIncome + 1);
                totalTax += slab.FixedAmount + (taxableInSlab * slab.TaxRate / 100);
                remainingIncome -= taxableInSlab;
            }
        }

        // Add cess (4% on total tax)
        var cess = totalTax * 0.04m;
        totalTax += cess;

        return Math.Round(totalTax, 2);
    }

    /// <summary>
    /// Calculate professional tax based on state and monthly income
    /// TODO: Add support for more states and verify current rates
    /// </summary>
    /// <param name="monthlyIncome">Monthly gross income</param>
    /// <param name="state">State name</param>
    /// <returns>Monthly professional tax amount</returns>
    public async Task<decimal> CalculateProfessionalTax(decimal monthlyIncome, string state)
    {
        var professionalTaxRates = await _context.ProfessionalTaxes
            .Where(pt => pt.StateName.ToLower() == state.ToLower() && 
                        pt.IsActive &&
                        monthlyIncome >= pt.MinIncome && 
                        monthlyIncome <= pt.MaxIncome)
            .FirstOrDefaultAsync();

        return professionalTaxRates?.TaxAmount ?? 0;
    }

    /// <summary>
    /// Calculate HRA exemption for income tax
    /// TODO: Implement proper HRA exemption calculation as per IT rules
    /// </summary>
    /// <param name="basicSalary">Basic salary</param>
    /// <param name="hraReceived">HRA received</param>
    /// <param name="rentPaid">Actual rent paid</param>
    /// <param name="isMetroCity">Whether employee lives in metro city</param>
    /// <returns>HRA exemption amount</returns>
    public decimal CalculateHraExemption(decimal basicSalary, decimal hraReceived, decimal rentPaid, bool isMetroCity)
    {
        // HRA exemption is minimum of:
        // 1. Actual HRA received
        // 2. 50% of basic salary (metro) or 40% (non-metro)
        // 3. Rent paid - 10% of basic salary

        var hraPercentage = isMetroCity ? 0.5m : 0.4m;
        var exemptionOption1 = hraReceived;
        var exemptionOption2 = basicSalary * hraPercentage;
        var exemptionOption3 = Math.Max(0, rentPaid - (basicSalary * 0.1m));

        return Math.Min(exemptionOption1, Math.Min(exemptionOption2, exemptionOption3));
    }

    /// <summary>
    /// Calculate standard deduction for new tax regime
    /// TODO: Verify current standard deduction amount
    /// </summary>
    /// <param name="annualIncome">Annual income</param>
    /// <param name="taxRegime">Tax regime</param>
    /// <returns>Standard deduction amount</returns>
    public decimal CalculateStandardDeduction(decimal annualIncome, TaxRegime taxRegime)
    {
        // Standard deduction for FY 2024-25
        if (taxRegime == TaxRegime.New)
        {
            return Math.Min(75000, annualIncome); // Rs. 75,000 or actual income, whichever is lower
        }
        else
        {
            return Math.Min(50000, annualIncome); // Rs. 50,000 for old regime
        }
    }

    /// <summary>
    /// Calculate Section 80C deductions (only for old regime)
    /// TODO: Implement comprehensive 80C calculation
    /// </summary>
    /// <param name="investments">Total 80C investments</param>
    /// <param name="taxRegime">Tax regime</param>
    /// <returns>80C deduction amount</returns>
    public decimal CalculateSection80CDeduction(decimal investments, TaxRegime taxRegime)
    {
        if (taxRegime == TaxRegime.New)
            return 0; // No 80C deductions in new regime

        return Math.Min(150000, investments); // Maximum Rs. 1.5 lakh
    }
}
