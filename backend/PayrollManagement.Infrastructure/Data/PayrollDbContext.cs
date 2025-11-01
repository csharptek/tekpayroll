using Microsoft.EntityFrameworkCore;
using PayrollManagement.Core.Entities;

namespace PayrollManagement.Infrastructure.Data;

/// <summary>
/// Entity Framework DbContext for Payroll Management System
/// </summary>
public class PayrollDbContext : DbContext
{
    public PayrollDbContext(DbContextOptions<PayrollDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Company> Companies { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<SalaryStructure> SalaryStructures { get; set; }
    public DbSet<Allowance> Allowances { get; set; }
    public DbSet<Deduction> Deductions { get; set; }
    public DbSet<PayrollRun> PayrollRuns { get; set; }
    public DbSet<PayrollLine> PayrollLines { get; set; }
    public DbSet<Adjustment> Adjustments { get; set; }
    public DbSet<TaxSlab> TaxSlabs { get; set; }
    public DbSet<ProfessionalTax> ProfessionalTaxes { get; set; }
    public DbSet<Config> Configs { get; set; }
    public DbSet<Payslip> Payslips { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Company Configuration
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        // Employee Configuration
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Employees)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.SalaryStructure)
                .WithMany(s => s.Employees)
                .HasForeignKey(e => e.SalaryStructureId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // SalaryStructure Configuration
        modelBuilder.Entity<SalaryStructure>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // Allowance Configuration
        modelBuilder.Entity<Allowance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(a => a.SalaryStructure)
                .WithMany(s => s.Allowances)
                .HasForeignKey(a => a.SalaryStructureId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Deduction Configuration
        modelBuilder.Entity<Deduction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(d => d.SalaryStructure)
                .WithMany(s => s.Deductions)
                .HasForeignKey(d => d.SalaryStructureId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PayrollRun Configuration
        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.PayPeriodStart, e.PayPeriodEnd }).IsUnique();
            
            entity.HasOne(pr => pr.Company)
                .WithMany(c => c.PayrollRuns)
                .HasForeignKey(pr => pr.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PayrollLine Configuration
        modelBuilder.Entity<PayrollLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.PayrollRunId, e.EmployeeId }).IsUnique();
            
            entity.HasOne(pl => pl.PayrollRun)
                .WithMany(pr => pr.PayrollLines)
                .HasForeignKey(pl => pl.PayrollRunId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(pl => pl.Employee)
                .WithMany(e => e.PayrollLines)
                .HasForeignKey(pl => pl.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Adjustment Configuration
        modelBuilder.Entity<Adjustment>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(a => a.Employee)
                .WithMany(e => e.Adjustments)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(a => a.PayrollLine)
                .WithMany(pl => pl.Adjustments)
                .HasForeignKey(a => a.PayrollLineId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // TaxSlab Configuration
        modelBuilder.Entity<TaxSlab>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.TaxRegime, e.FinancialYear, e.MinIncome, e.MaxIncome });
        });

        // ProfessionalTax Configuration
        modelBuilder.Entity<ProfessionalTax>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.StateCode, e.MinIncome, e.MaxIncome });
        });

        // Config Configuration
        modelBuilder.Entity<Config>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Key).IsUnique();
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(1000);
        });

        // Payslip Configuration
        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PayslipNumber).IsUnique();
            
            entity.HasOne(p => p.PayrollLine)
                .WithOne(pl => pl.Payslip)
                .HasForeignKey<Payslip>(p => p.PayrollLineId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(p => p.Employee)
                .WithMany(e => e.Payslips)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AuditLog Configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.EntityName, e.EntityId });
            entity.HasIndex(e => e.Timestamp);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Default Company
        modelBuilder.Entity<Company>().HasData(
            new Company
            {
                Id = 1,
                Name = "Csharptek",
                Address = "Bangalore, Karnataka, India",
                PanNumber = "ABCDE1234F",
                TanNumber = "BLRA12345A",
                State = "Karnataka",
                IsPfEnabled = true,
                IsEsiEnabled = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );

        // Seed Default Configurations
        var configs = new[]
        {
            new Config { Id = 1, Key = ConfigKeys.PF_ENABLED, Value = "true", Category = "PF", Description = "Enable PF deduction", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 2, Key = ConfigKeys.PF_EMPLOYEE_PERCENTAGE, Value = "12", Category = "PF", Description = "Employee PF contribution percentage", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 3, Key = ConfigKeys.PF_EMPLOYER_PERCENTAGE, Value = "12", Category = "PF", Description = "Employer PF contribution percentage", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 4, Key = ConfigKeys.ESI_ENABLED, Value = "true", Category = "ESI", Description = "Enable ESI deduction", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 5, Key = ConfigKeys.ESI_EMPLOYEE_PERCENTAGE, Value = "0.75", Category = "ESI", Description = "Employee ESI contribution percentage", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 6, Key = ConfigKeys.ESI_EMPLOYER_PERCENTAGE, Value = "3.25", Category = "ESI", Description = "Employer ESI contribution percentage", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 7, Key = ConfigKeys.ESI_CEILING_AMOUNT, Value = "21000", Category = "ESI", Description = "ESI ceiling amount per month", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 8, Key = ConfigKeys.PAYROLL_CYCLE_START_DAY, Value = "25", Category = "Payroll", Description = "Payroll cycle start day", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 9, Key = ConfigKeys.PAYROLL_CYCLE_END_DAY, Value = "24", Category = "Payroll", Description = "Payroll cycle end day", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Config { Id = 10, Key = ConfigKeys.PAYROLL_PAYOUT_DAY, Value = "31", Category = "Payroll", Description = "Last day of month for payout", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        
        modelBuilder.Entity<Config>().HasData(configs);

        // Seed Tax Slabs for FY 2024-25 (New Regime)
        var newRegimeTaxSlabs = new[]
        {
            new TaxSlab { Id = 1, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 0, MaxIncome = 300000, TaxRate = 0, FixedAmount = 0, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 2, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 300001, MaxIncome = 700000, TaxRate = 5, FixedAmount = 0, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 3, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 700001, MaxIncome = 1000000, TaxRate = 10, FixedAmount = 20000, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 4, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 1000001, MaxIncome = 1200000, TaxRate = 15, FixedAmount = 50000, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 5, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 1200001, MaxIncome = 1500000, TaxRate = 20, FixedAmount = 80000, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 6, TaxRegime = Core.Enums.TaxRegime.New, MinIncome = 1500001, MaxIncome = decimal.MaxValue, TaxRate = 30, FixedAmount = 140000, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        // Seed Tax Slabs for FY 2024-25 (Old Regime)
        var oldRegimeTaxSlabs = new[]
        {
            new TaxSlab { Id = 7, TaxRegime = Core.Enums.TaxRegime.Old, MinIncome = 0, MaxIncome = 250000, TaxRate = 0, FixedAmount = 0, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 8, TaxRegime = Core.Enums.TaxRegime.Old, MinIncome = 250001, MaxIncome = 500000, TaxRate = 5, FixedAmount = 0, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 9, TaxRegime = Core.Enums.TaxRegime.Old, MinIncome = 500001, MaxIncome = 1000000, TaxRate = 20, FixedAmount = 12500, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new TaxSlab { Id = 10, TaxRegime = Core.Enums.TaxRegime.Old, MinIncome = 1000001, MaxIncome = decimal.MaxValue, TaxRate = 30, FixedAmount = 112500, FinancialYear = 2024, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<TaxSlab>().HasData(newRegimeTaxSlabs.Concat(oldRegimeTaxSlabs));

        // Seed Professional Tax for Karnataka
        var professionalTaxes = new[]
        {
            new ProfessionalTax { Id = 1, StateName = "Karnataka", StateCode = "KA", MinIncome = 0, MaxIncome = 15000, TaxAmount = 0, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new ProfessionalTax { Id = 2, StateName = "Karnataka", StateCode = "KA", MinIncome = 15001, MaxIncome = decimal.MaxValue, TaxAmount = 200, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<ProfessionalTax>().HasData(professionalTaxes);
    }
}
