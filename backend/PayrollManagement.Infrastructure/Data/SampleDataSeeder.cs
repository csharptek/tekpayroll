using PayrollManagement.Core.Entities;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Infrastructure.Data;

/// <summary>
/// Sample data seeder for testing and demonstration
/// </summary>
public static class SampleDataSeeder
{
    /// <summary>
    /// Seed sample employees covering various edge cases
    /// </summary>
    public static void SeedSampleEmployees(PayrollDbContext context)
    {
        if (context.Employees.Any()) return; // Already seeded

        var company = context.Companies.First();

        // Create sample salary structures
        var salaryStructures = new[]
        {
            new SalaryStructure
            {
                Id = 1,
                Name = "Senior Developer Package",
                BasicSalary = 50000,
                HraAmount = 20000,
                ConveyanceAllowance = 5000,
                MedicalAllowance = 2500,
                SpecialAllowance = 2500,
                HalfYearlyIncentive = 60000,
                IsActive = true
            },
            new SalaryStructure
            {
                Id = 2,
                Name = "Junior Developer Package",
                BasicSalary = 25000,
                HraAmount = 10000,
                ConveyanceAllowance = 3000,
                MedicalAllowance = 1500,
                SpecialAllowance = 1500,
                HalfYearlyIncentive = 30000,
                IsActive = true
            },
            new SalaryStructure
            {
                Id = 3,
                Name = "ESI Eligible Package",
                BasicSalary = 12000,
                HraAmount = 5000,
                ConveyanceAllowance = 2000,
                MedicalAllowance = 1000,
                SpecialAllowance = 1000,
                HalfYearlyIncentive = 0,
                IsActive = true
            },
            new SalaryStructure
            {
                Id = 4,
                Name = "High Earner Package",
                BasicSalary = 100000,
                HraAmount = 40000,
                ConveyanceAllowance = 10000,
                MedicalAllowance = 5000,
                SpecialAllowance = 5000,
                HalfYearlyIncentive = 120000,
                IsActive = true
            },
            new SalaryStructure
            {
                Id = 5,
                Name = "Contract Package",
                BasicSalary = 30000,
                HraAmount = 12000,
                ConveyanceAllowance = 3000,
                MedicalAllowance = 1500,
                SpecialAllowance = 1500,
                HalfYearlyIncentive = 0,
                IsActive = true
            }
        };

        context.SalaryStructures.AddRange(salaryStructures);
        context.SaveChanges();

        // Create sample employees covering edge cases
        var employees = new[]
        {
            // Employee 1: Regular active employee with incentives
            new Employee
            {
                Id = 1,
                EmployeeCode = "EMP001",
                FirstName = "Rajesh",
                LastName = "Kumar",
                Email = "rajesh.kumar@csharptek.com",
                PhoneNumber = "9876543210",
                Address = "Bangalore, Karnataka",
                AadharNumber = "123456789012",
                PanNumber = "ABCDE1234F",
                PfNumber = "KA/BGE/12345/001",
                EsiNumber = "1234567890",
                BankAccountNumber = "1234567890123456",
                IfscCode = "HDFC0001234",
                BankName = "HDFC Bank",
                DateOfJoining = new DateTime(2023, 1, 15),
                Status = EmployeeStatus.Active,
                TaxRegime = TaxRegime.New,
                IsPfApplicable = true,
                IsEsiApplicable = false, // High salary, not ESI eligible
                IsProfessionalTaxApplicable = true,
                CompanyId = company.Id,
                SalaryStructureId = 1
            },

            // Employee 2: Mid-month joiner (current month)
            new Employee
            {
                Id = 2,
                EmployeeCode = "EMP002",
                FirstName = "Priya",
                LastName = "Sharma",
                Email = "priya.sharma@csharptek.com",
                PhoneNumber = "9876543211",
                Address = "Bangalore, Karnataka",
                AadharNumber = "123456789013",
                PanNumber = "ABCDE1234G",
                PfNumber = "KA/BGE/12345/002",
                BankAccountNumber = "1234567890123457",
                IfscCode = "HDFC0001234",
                BankName = "HDFC Bank",
                DateOfJoining = new DateTime(2024, 11, 10), // Joined mid-month
                Status = EmployeeStatus.Active,
                TaxRegime = TaxRegime.Old,
                IsPfApplicable = true,
                IsEsiApplicable = false,
                IsProfessionalTaxApplicable = true,
                CompanyId = company.Id,
                SalaryStructureId = 2
            },

            // Employee 3: ESI eligible employee
            new Employee
            {
                Id = 3,
                EmployeeCode = "EMP003",
                FirstName = "Amit",
                LastName = "Patel",
                Email = "amit.patel@csharptek.com",
                PhoneNumber = "9876543212",
                Address = "Bangalore, Karnataka",
                AadharNumber = "123456789014",
                PanNumber = "ABCDE1234H",
                PfNumber = "KA/BGE/12345/003",
                EsiNumber = "1234567891",
                BankAccountNumber = "1234567890123458",
                IfscCode = "HDFC0001234",
                BankName = "HDFC Bank",
                DateOfJoining = new DateTime(2023, 6, 1),
                Status = EmployeeStatus.Active,
                TaxRegime = TaxRegime.New,
                IsPfApplicable = true,
                IsEsiApplicable = true, // Low salary, ESI eligible
                IsProfessionalTaxApplicable = false, // Below PT threshold
                CompanyId = company.Id,
                SalaryStructureId = 3
            },

            // Employee 4: High earner with old tax regime
            new Employee
            {
                Id = 4,
                EmployeeCode = "EMP004",
                FirstName = "Sunita",
                LastName = "Reddy",
                Email = "sunita.reddy@csharptek.com",
                PhoneNumber = "9876543213",
                Address = "Bangalore, Karnataka",
                AadharNumber = "123456789015",
                PanNumber = "ABCDE1234I",
                PfNumber = "KA/BGE/12345/004",
                BankAccountNumber = "1234567890123459",
                IfscCode = "HDFC0001234",
                BankName = "HDFC Bank",
                DateOfJoining = new DateTime(2022, 4, 1),
                Status = EmployeeStatus.Active,
                TaxRegime = TaxRegime.Old,
                IsPfApplicable = true,
                IsEsiApplicable = false,
                IsProfessionalTaxApplicable = true,
                CompanyId = company.Id,
                SalaryStructureId = 4
            },

            // Employee 5: Resigned employee with incentive recovery scenario
            new Employee
            {
                Id = 5,
                EmployeeCode = "EMP005",
                FirstName = "Vikram",
                LastName = "Singh",
                Email = "vikram.singh@csharptek.com",
                PhoneNumber = "9876543214",
                Address = "Bangalore, Karnataka",
                AadharNumber = "123456789016",
                PanNumber = "ABCDE1234J",
                PfNumber = "KA/BGE/12345/005",
                BankAccountNumber = "1234567890123460",
                IfscCode = "HDFC0001234",
                BankName = "HDFC Bank",
                DateOfJoining = new DateTime(2023, 1, 1),
                DateOfResignation = new DateTime(2024, 3, 15), // Resigned in March (first half)
                Status = EmployeeStatus.Resigned,
                TaxRegime = TaxRegime.New,
                IsPfApplicable = true,
                IsEsiApplicable = false,
                IsProfessionalTaxApplicable = true,
                CompanyId = company.Id,
                SalaryStructureId = 5
            }
        };

        context.Employees.AddRange(employees);
        context.SaveChanges();

        // Create a sample payroll run
        var payrollRun = new PayrollRun
        {
            Id = 1,
            Name = "November 2024 Payroll",
            PayPeriodStart = new DateTime(2024, 10, 25),
            PayPeriodEnd = new DateTime(2024, 11, 24),
            PayDate = new DateTime(2024, 11, 30),
            Status = PayrollRunStatus.Draft,
            TotalEmployees = 0,
            TotalGrossPay = 0,
            TotalDeductions = 0,
            TotalNetPay = 0,
            CompanyId = company.Id,
            CreatedBy = "System"
        };

        context.PayrollRuns.Add(payrollRun);
        context.SaveChanges();
    }
}
