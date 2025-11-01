using Xunit;
using Moq;
using PayrollManagement.Application.Services;
using PayrollManagement.Application.Models;
using PayrollManagement.Core.Entities;
using PayrollManagement.Core.Enums;

namespace PayrollManagement.Tests.Services;

/// <summary>
/// Unit tests for PayrollCalculationService
/// </summary>
public class PayrollCalculationServiceTests
{
    private readonly Mock<ITaxCalculationService> _mockTaxService;
    private readonly Mock<IConfigurationService> _mockConfigService;
    private readonly PayrollCalculationService _payrollService;

    public PayrollCalculationServiceTests()
    {
        _mockTaxService = new Mock<ITaxCalculationService>();
        _mockConfigService = new Mock<IConfigurationService>();
        _payrollService = new PayrollCalculationService(_mockTaxService.Object, _mockConfigService.Object);
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_FullMonth_CalculatesCorrectly()
    {
        // Arrange
        var employee = CreateTestEmployee();
        var payrollRun = CreateTestPayrollRun();
        var attendance = new AttendanceData
        {
            EmployeeId = employee.Id,
            TotalWorkingDays = 22,
            ActualWorkingDays = 22,
            LopDays = 0,
            PayPeriodStart = new DateTime(2024, 1, 25),
            PayPeriodEnd = new DateTime(2024, 2, 24)
        };

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.Equal(50000, result.BasicSalary);
        Assert.Equal(20000, result.HraAmount);
        Assert.Equal(5000, result.ConveyanceAllowance);
        Assert.Equal(1.0m, result.ProrationFactor);
        Assert.False(result.IsProrated);
        Assert.Equal(80000, result.GrossPay); // Basic + HRA + Conveyance + Medical + Special
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_MidMonthJoining_CalculatesProration()
    {
        // Arrange
        var employee = CreateTestEmployee();
        employee.DateOfJoining = new DateTime(2024, 2, 10); // Joined mid-month
        
        var payrollRun = CreateTestPayrollRun();
        var attendance = new AttendanceData
        {
            EmployeeId = employee.Id,
            TotalWorkingDays = 22,
            ActualWorkingDays = 15, // Worked only 15 days
            LopDays = 0,
            PayPeriodStart = new DateTime(2024, 1, 25),
            PayPeriodEnd = new DateTime(2024, 2, 24)
        };

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.True(result.IsProrated);
        Assert.True(result.ProrationFactor < 1.0m);
        Assert.True(result.BasicSalary < 50000); // Should be prorated
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_WithLOP_DeductsCorrectly()
    {
        // Arrange
        var employee = CreateTestEmployee();
        var payrollRun = CreateTestPayrollRun();
        var attendance = new AttendanceData
        {
            EmployeeId = employee.Id,
            TotalWorkingDays = 22,
            ActualWorkingDays = 20,
            LopDays = 2, // 2 days LOP
            PayPeriodStart = new DateTime(2024, 1, 25),
            PayPeriodEnd = new DateTime(2024, 2, 24)
        };

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.True(result.LopAmount > 0);
        Assert.Equal(2, result.LopDays);
        // LOP should reduce gross pay
        Assert.True(result.GrossPay < 80000);
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_PFCalculation_CalculatesCorrectly()
    {
        // Arrange
        var employee = CreateTestEmployee();
        employee.IsPfApplicable = true;
        
        var payrollRun = CreateTestPayrollRun();
        var attendance = CreateFullMonthAttendance();

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.True(result.PfEmployeeContribution > 0);
        Assert.Equal(result.PfEmployeeContribution, result.PfEmployerContribution);
        
        // PF should be 12% of (Basic + Special Allowance)
        var expectedPfBase = result.BasicSalary + result.SpecialAllowance;
        var expectedPf = Math.Round(expectedPfBase * 12 / 100, 2);
        Assert.Equal(expectedPf, result.PfEmployeeContribution);
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_ESIEligible_CalculatesCorrectly()
    {
        // Arrange
        var employee = CreateTestEmployee();
        employee.IsEsiApplicable = true;
        // Set salary structure to be ESI eligible (gross <= 21000)
        employee.SalaryStructure!.BasicSalary = 10000;
        employee.SalaryStructure.HraAmount = 5000;
        employee.SalaryStructure.ConveyanceAllowance = 2000;
        employee.SalaryStructure.MedicalAllowance = 1500;
        employee.SalaryStructure.SpecialAllowance = 2000;
        
        var payrollRun = CreateTestPayrollRun();
        var attendance = CreateFullMonthAttendance();

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.True(result.EsiEmployeeContribution > 0);
        Assert.True(result.EsiEmployerContribution > 0);
        
        // ESI employee should be 0.75% of gross
        var expectedEsiEmployee = Math.Round(result.GrossPay * 0.75m / 100, 2);
        Assert.Equal(expectedEsiEmployee, result.EsiEmployeeContribution);
        
        // ESI employer should be 3.25% of gross
        var expectedEsiEmployer = Math.Round(result.GrossPay * 3.25m / 100, 2);
        Assert.Equal(expectedEsiEmployer, result.EsiEmployerContribution);
    }

    [Fact]
    public async Task CalculatePayrollForEmployee_IncentiveRecoveryOnResignation_CalculatesCorrectly()
    {
        // Arrange
        var employee = CreateTestEmployee();
        employee.DateOfResignation = new DateTime(2024, 3, 15); // Resigned in March
        employee.SalaryStructure!.HalfYearlyIncentive = 60000; // Rs. 60,000 half-yearly
        
        var payrollRun = CreateTestPayrollRun();
        var attendance = new AttendanceData
        {
            EmployeeId = employee.Id,
            TotalWorkingDays = 22,
            ActualWorkingDays = 22,
            LopDays = 0,
            PayPeriodStart = new DateTime(2024, 3, 25),
            PayPeriodEnd = new DateTime(2024, 4, 24)
        };

        SetupMockConfigurations();

        // Act
        var result = await _payrollService.CalculatePayrollForEmployee(
            employee, payrollRun, attendance, 
            attendance.PayPeriodStart, attendance.PayPeriodEnd);

        // Assert
        Assert.True(result.IncentiveRecovery > 0);
        // Should recover incentives paid in the first half (Jan-Mar = 3 months)
        var expectedRecovery = (60000 / 6) * 3; // Monthly incentive * months in slab
        Assert.Equal(expectedRecovery, result.IncentiveRecovery);
    }

    private Employee CreateTestEmployee()
    {
        return new Employee
        {
            Id = 1,
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@csharptek.com",
            DateOfJoining = new DateTime(2023, 1, 1),
            Status = EmployeeStatus.Active,
            TaxRegime = TaxRegime.New,
            IsPfApplicable = true,
            IsEsiApplicable = true,
            IsProfessionalTaxApplicable = true,
            CompanyId = 1,
            Company = new Company
            {
                Id = 1,
                Name = "Csharptek",
                State = "Karnataka"
            },
            SalaryStructure = new SalaryStructure
            {
                Id = 1,
                Name = "Standard Package",
                BasicSalary = 50000,
                HraAmount = 20000,
                ConveyanceAllowance = 5000,
                MedicalAllowance = 2500,
                SpecialAllowance = 2500,
                HalfYearlyIncentive = 0
            }
        };
    }

    private PayrollRun CreateTestPayrollRun()
    {
        return new PayrollRun
        {
            Id = 1,
            Name = "February 2024 Payroll",
            PayPeriodStart = new DateTime(2024, 1, 25),
            PayPeriodEnd = new DateTime(2024, 2, 24),
            PayDate = new DateTime(2024, 2, 29),
            Status = PayrollRunStatus.Generated,
            CompanyId = 1
        };
    }

    private AttendanceData CreateFullMonthAttendance()
    {
        return new AttendanceData
        {
            EmployeeId = 1,
            TotalWorkingDays = 22,
            ActualWorkingDays = 22,
            LopDays = 0,
            PayPeriodStart = new DateTime(2024, 1, 25),
            PayPeriodEnd = new DateTime(2024, 2, 24)
        };
    }

    private void SetupMockConfigurations()
    {
        _mockConfigService.Setup(x => x.GetBoolConfigAsync(ConfigKeys.PF_ENABLED))
            .ReturnsAsync(true);
        _mockConfigService.Setup(x => x.GetDecimalConfigAsync(ConfigKeys.PF_EMPLOYEE_PERCENTAGE))
            .ReturnsAsync(12);
        _mockConfigService.Setup(x => x.GetBoolConfigAsync(ConfigKeys.ESI_ENABLED))
            .ReturnsAsync(true);
        _mockConfigService.Setup(x => x.GetDecimalConfigAsync(ConfigKeys.ESI_EMPLOYEE_PERCENTAGE))
            .ReturnsAsync(0.75m);
        _mockConfigService.Setup(x => x.GetDecimalConfigAsync(ConfigKeys.ESI_EMPLOYER_PERCENTAGE))
            .ReturnsAsync(3.25m);
        _mockConfigService.Setup(x => x.GetDecimalConfigAsync(ConfigKeys.ESI_CEILING_AMOUNT))
            .ReturnsAsync(21000);

        _mockTaxService.Setup(x => x.CalculateProfessionalTax(It.IsAny<decimal>(), It.IsAny<string>()))
            .ReturnsAsync(200); // Karnataka PT
        _mockTaxService.Setup(x => x.CalculateIncomeTax(It.IsAny<decimal>(), It.IsAny<TaxRegime>(), It.IsAny<int>()))
            .ReturnsAsync(50000); // Sample annual tax
    }
}
