# TekPayroll - Comprehensive Payroll Management System

A production-ready Payroll Management System designed specifically for Indian companies with full compliance for PF, ESI, TDS, and Professional Tax calculations.

## 🏗️ Architecture Overview

This system follows **Clean Architecture** principles with clear separation of concerns:

```
├── backend/
│   ├── PayrollManagement.API/          # Web API Controllers & Endpoints
│   ├── PayrollManagement.Application/  # Business Logic & Services
│   ├── PayrollManagement.Core/         # Domain Entities & Enums
│   ├── PayrollManagement.Infrastructure/ # Data Access & EF Core
│   └── PayrollManagement.Tests/        # Unit Tests
├── frontend/                           # React + TypeScript (TODO)
├── functions/                          # Azure Functions (TODO)
├── shared/                            # Shared Libraries (TODO)
└── docs/                              # Documentation
```

## 🚀 Quick Start

### Prerequisites

- .NET 8 SDK
- SQL Server or SQLite (for development)
- Node.js 18+ (for frontend)
- Azure CLI (for deployment)

### Backend Setup

1. **Clone and Navigate**
   ```bash
   git clone https://github.com/csharptek/tekpayroll.git
   cd tekpayroll/backend
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Build Solution**
   ```bash
   dotnet build
   ```

4. **Run Tests**
   ```bash
   dotnet test
   ```

5. **Setup Database**
   ```bash
   # Create initial migration
   dotnet ef migrations add InitialCreate --project PayrollManagement.Infrastructure --startup-project PayrollManagement.API
   
   # Update database
   dotnet ef database update --project PayrollManagement.Infrastructure --startup-project PayrollManagement.API
   ```

6. **Run API**
   ```bash
   cd PayrollManagement.API
   dotnet run
   ```

   API will be available at: `https://localhost:7001` or `http://localhost:5001`

## 🇮🇳 Indian Payroll Compliance

### Key Features Implemented

✅ **Payroll Calculations**
- Proration for mid-month joining/resignation
- LOP (Loss of Pay) calculations
- PF (12% employee + employer)
- ESI (0.75% employee, 3.25% employer, ceiling ₹21,000)
- Professional Tax (state-based)
- TDS with Old/New tax regime support
- Half-yearly incentive distribution and recovery

✅ **Indian Compliance**
- Income Tax calculation for FY 2024-25
- Karnataka Professional Tax (₹200/month)
- PF ceiling and contribution rules
- ESI eligibility and contribution rates

✅ **Business Logic**
- Payroll cycle: 25th to 25th, payout last day of month
- Incentive recovery on resignation (clawback logic)
- Configurable tax slabs and rates
- Audit trail for all changes

## 📊 Database Schema

### Core Entities

- **Company**: Organization details with PF/ESI/TAN numbers
- **Employee**: Complete employee profile with tax preferences
- **SalaryStructure**: Template for compensation packages
- **PayrollRun**: Monthly payroll execution cycle
- **PayrollLine**: Individual employee calculations
- **TaxSlab**: Configurable income tax brackets
- **ProfessionalTax**: State-wise professional tax rules
- **Config**: System-wide configuration settings

## 🧪 Testing

The system includes comprehensive unit tests covering:

- **Proration Scenarios**: Mid-month joining/resignation
- **LOP Calculations**: Loss of pay deductions
- **PF Calculations**: 12% on Basic + Special Allowance
- **ESI Calculations**: Income-based eligibility
- **Incentive Recovery**: Half-yearly clawback logic
- **Tax Calculations**: Old vs New regime

Run tests:
```bash
dotnet test --verbosity normal
```

## 📈 Sample Data

The system includes sample employees covering edge cases:

1. **Rajesh Kumar** - Senior Developer with incentives
2. **Priya Sharma** - Mid-month joiner (Nov 10, 2024)
3. **Amit Patel** - ESI eligible employee (₹21K gross)
4. **Sunita Reddy** - High earner with old tax regime
5. **Vikram Singh** - Resigned employee (incentive recovery)

## 🔄 Payroll Process Flow

1. **Automatic Generation** (27th of each month)
   - Azure Function triggers payroll calculation
   - Creates PayrollRun with status "Generated"
   - Calculates PayrollLine for each active employee

2. **HR Review & Approval**
   - HR reviews calculations in web interface
   - Makes manual adjustments if needed
   - Approves and locks the payroll run

3. **Bank File Export**
   - Generate CSV for bank transfer
   - Export employee-wise payment details

4. **Payslip Generation** (5th of next month)
   - Azure Function generates PDF payslips
   - Stores in Azure Blob Storage
   - Sends email notifications

## 🏛️ Indian Payroll Compliance

### Tax Calculations

**Income Tax (TDS)**
- New Regime: ₹3L exemption, progressive rates 5%-30%
- Old Regime: ₹2.5L exemption, 80C deductions allowed
- Cess: 4% on total tax

**Professional Tax**
- Karnataka: ₹200/month for income > ₹15,000
- Other states: Configurable via database

**PF (Provident Fund)**
- Employee: 12% of (Basic + DA)
- Employer: 12% matching contribution
- Ceiling: As per current EPF rules

**ESI (Employee State Insurance)**
- Employee: 0.75% of gross (if gross ≤ ₹21,000)
- Employer: 3.25% of gross
- Medical benefits included

### Compliance Notes

⚠️ **Important**: Tax slabs and rates are seeded with FY 2024-25 values but should be verified against latest government notifications.

TODO items for production:
- Verify current PF ceiling amounts
- Update professional tax for all states
- Implement Section 80C comprehensive calculation
- Add HRA exemption logic
- Validate ESI contribution rates

## 🚧 Roadmap

### Phase 1: Backend Core ✅
- [x] EF Core models and database
- [x] Payroll calculation engine
- [x] Unit tests with edge cases
- [x] Sample data seeding

### Phase 2: API & Frontend (TODO)
- [ ] REST API controllers
- [ ] React frontend with TypeScript
- [ ] Authentication with Azure AD
- [ ] Role-based access control

### Phase 3: Automation (TODO)
- [ ] Azure Functions for scheduled jobs
- [ ] PDF generation with iText7
- [ ] Email notifications
- [ ] Bank file export

### Phase 4: DevOps (TODO)
- [ ] Docker containerization
- [ ] GitHub Actions CI/CD
- [ ] Azure deployment scripts
- [ ] Monitoring and logging

## 🔧 Configuration

### Environment Variables

```bash
# Database
ConnectionStrings__DefaultConnection="Server=localhost;Database=PayrollManagement;Trusted_Connection=true;"

# Azure (for production)
AZURE_SQL_CONNECTION_STRING="<azure-sql-connection>"
AZURE_STORAGE_CONNECTION_STRING="<blob-storage-connection>"

# Authentication
AZURE_AD_TENANT_ID="<tenant-id>"
AZURE_AD_CLIENT_ID="<client-id>"
```

### System Configuration

Key configurations are stored in the `Config` table:

| Key | Default | Description |
|-----|---------|-------------|
| `PF_ENABLED` | true | Enable PF deduction |
| `PF_EMPLOYEE_PERCENTAGE` | 12 | Employee PF % |
| `ESI_ENABLED` | true | Enable ESI deduction |
| `ESI_CEILING_AMOUNT` | 21000 | ESI eligibility ceiling |
| `PAYROLL_CYCLE_START_DAY` | 25 | Cycle start day |

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add/update tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For questions or support:
- Create an issue in the repository
- Email: support@csharptek.com
- Documentation: [Wiki](./docs)

---

**Built with ❤️ for Indian businesses by Csharptek**

