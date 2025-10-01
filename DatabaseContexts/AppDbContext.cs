using Microsoft.EntityFrameworkCore;
using Portal.ComplianceCertificate.Models;
using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using Portal.E_Commerce.Models;
using Portal.EmployerDetails.Models;
using Portal.EmployerInspection.Models;
using Portal.EmploymentsConfirmation.Models;
using Portal.EventLog.Models;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using Portal.Models;
using Portal.RegisterEmployer.Models;
using Portal.SelectLists.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.GetBaseCurrency.Dtos;
using Portal.Services.GetMaximumInsurableEarnings.Dtos;

namespace Portal
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>()
                .HasNoKey();

            modelBuilder.Entity<UploadResult>()
                .HasNoKey();

            modelBuilder.Entity<Employer>()
                .HasNoKey();
            
            modelBuilder.Entity<MaximumInsurableEarningsResponseDto>()
                .HasNoKey();

            modelBuilder.Entity<CurrentEmployer>()
                .HasNoKey();

            modelBuilder.Entity<ValidateP4>()
                .HasNoKey();
            modelBuilder.Entity<P4Header>()
                .HasNoKey();

            modelBuilder.Entity<ContributionsHeader>()
               .HasNoKey();

            modelBuilder.Entity<UploadResult>()
                .HasNoKey();

            modelBuilder.Entity<CheckP4UploadTOT>()
               .HasNoKey();

            modelBuilder.Entity<ContributionsUploadTotal>()
               .HasNoKey();

            modelBuilder.Entity<Contribution>()
               .HasNoKey();
            modelBuilder.Entity<Inspection>()
               .HasNoKey();
            modelBuilder.Entity<Person>()
               .HasNoKey();

            modelBuilder.Entity<AddEmployeeResult>()
               .HasNoKey();

            modelBuilder.Entity<updateEmployeeResult>()
               .HasNoKey();

            modelBuilder.Entity<PersonIDAddress>()
                .HasNoKey();

            modelBuilder.Entity<PersonBasicDetails>()
               .HasNoKey();


            modelBuilder.Entity<NameAndIDNumbers>()
                .HasNoKey();

            modelBuilder.Entity<Employment>()
                .HasNoKey();

            modelBuilder.Entity<ActionResponse>()
                .HasNoKey();

            modelBuilder.Entity<EmailSettingsResponse>()
               .HasNoKey();

            modelBuilder.Entity<ComplianceCertificateDetails>()
                .HasNoKey();

            modelBuilder.Entity<LastPaymentDetails>()
               .HasNoKey();
            modelBuilder.Entity<EmploymentsConfirmationDto>()
               .HasNoKey();

            modelBuilder.Entity<PersonIDNumber>()
               .HasNoKey();

            modelBuilder.Entity<PersonAddress>()
               .HasNoKey();

            modelBuilder.Entity<PersonEmployment>()
               .HasNoKey();

            modelBuilder.Entity<InsertEERResult>()
               .HasNoKey();

            modelBuilder.Entity<Branches>()
               .HasNoKey();

            modelBuilder.Entity<EmployerResult>()
              .HasNoKey();

            modelBuilder.Entity<CertificateResponse>()
              .HasNoKey();

            modelBuilder.Entity<ClosingBalanceForEmployer>()
             .HasNoKey();

            modelBuilder.Entity<ClosingBalanceForEmployerClearanceCertificate>()
             .HasNoKey();

            modelBuilder.Entity<EmployeeStatementResponse>()
              .HasNoKey();

            //modelBuilder.Entity<EmployeeStatementRequest>().HasNoKey();

            modelBuilder.Entity<EmployerEstimateBillResponse>()
             .HasNoKey();

            modelBuilder.Entity<EmployerEstimateBillRequest>()
               .HasNoKey();

            modelBuilder.Entity<CurrentP4Result>()
              .HasNoKey(); 
            modelBuilder.Entity<DatabaseResponse>()
              .HasNoKey();
            modelBuilder.Entity<FormerEmployee>()
             .HasNoKey();
            modelBuilder.Entity<ContibutionUploadHistory>()
            .HasNoKey();
            modelBuilder.Entity<EmployeeEmail>()
              .HasNoKey();
            modelBuilder.Entity<BaseCurrencyDto>().HasNoKey();
            modelBuilder.Entity<PersonSearch>()
              .HasNoKey();
            modelBuilder.Entity<InActiveEmps>()
             .HasNoKey();
            modelBuilder.Entity<EmployerRegistrationDocument>()
            .HasNoKey();
            modelBuilder.Entity<AnnualContributionStatistic>()
           .HasNoKey();
            modelBuilder.Entity<EmployerDocument>()
          .HasNoKey();
        }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<DatabaseResponse> DatabaseResponses { get; set; }
        public DbSet<MaximumInsurableEarningsResponseDto> MaximumInsurableEarningsResponseDto { get; set; }
        public DbSet<Employer>  Employers { get; set; }
        public DbSet<BaseCurrencyDto> BaseCurrency { get; set; }
        public DbSet<EmployerDocument> EmployerDocuments { get; set; }
        public DbSet<CurrentEmployer> CurrentEmployers { get; set; }
        public DbSet<UpdateEmployerViewModel> UpdateEmployerViewModels { get; set; }
        public DbSet<ValidateP4> ValidateP4 { get; set; }
        public DbSet<isValidResult> isValidResult { get; set; }
        public DbSet<FormerEmployee> FormerEmployees { get; set; }
        public DbSet<EmploymentsConfirmationDto> EmploymentsConfirmationDtos { get; set; }
        public DbSet<CurrentEmployee> CurrentEmployees { get; set; }
        public DbSet<ContributionTamplateDto> contributionTamplateDtos { get; set; }
        public DbSet<ActiveEmps> ActiveEmps { get; set; }
        public DbSet<ActiveEmp> ActiveEmp { get; set; }
        public DbSet<P4Header> P4Header { get; set; }
        public DbSet<ContributionsHeader> ContributionsHeaders { get; set; }
        public DbSet<UploadResult> UploadResults { get; set; }
        public DbSet<CheckP4UploadTOT> CheckP4UploadTOTS { get; set; }
        public DbSet<ContributionsUploadTotal> ContributionsUploadTotals { get; set; }
        public DbSet<Contribution> Contributions { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Inspection> Inspections { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Nationality> Nationalities{ get; set; }
        public DbSet<TypeOfPerson> TypesOfPerson { get; set; }
        public DbSet<Title> Titles { get; set; }
        public DbSet<Sex> Gender { get; set; }
        public DbSet<MaritalStatus> MaritalStatuses { get; set; }
        public DbSet<Citizenship> Citizenships { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Regions> Region { get; set; }
        public DbSet<Ministry> Ministries { get; set; }
        public DbSet<EmploymentStatus> EmploymentStatuses { get; set; }
        public DbSet<EmploymentNature> EmploymentNatures { get; set; }
        public DbSet<RelationshipType> RelationshipTypes { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<AddEmployeeResult> AddEmpReslt { get; set; }
        public DbSet<updateEmployeeResult> UpdateEmpReslt { get; set; }        
        public DbSet<PersonIDAddress> PersonIDAdrresses { get; set; }
        public DbSet<NameAndIDNumbers> NameAndIDNumber { get; set; }
        public DbSet<PersonBasicDetails> PersonBasicDetails { get; set; }
        public DbSet<Employment> Employments { get; set; }
        public DbSet<ActionResponse> ActionResponses { get; set; }
        public DbSet<EmailSettingsResponse> EmailSetting { get; set; }
        public DbSet<ComplianceCertificateDetails> ComplianceCertificateDetails { get; set; }
        public DbSet<LastPaymentDetails> LastPaymentDetails { get; set; }
        public DbSet<PersonIDNumber> personIDNumbers { get; set; }
        public DbSet<PersonAddress> personAddresses { get; set; }
        public DbSet<PersonEmployment> personEmployments { get; set; }
        public DbSet<EmployerType> EmployerTypes { get; set; }
        public DbSet<CompanyType> CompanyTypes { get; set; }
        public DbSet<Industry> Industries { get; set; }
        public DbSet<Banks> Bank { get; set; }
        public DbSet<Branches> Branch { get; set; }
        public DbSet<Scheme> Schemes { get; set; }
        public DbSet<EmployerResult> EmployerResults { get; set; }
        public DbSet<InsertEERResult> insertEERResults { get; set; }
        public DbSet<EmployerViewModel> employerViewModels { get; set; }
        public DbSet<CertificateResponse> certificateResponses { get; set; }
        public DbSet<ClosingBalanceForEmployer> closingBalanceForEmployer { get; set; }
        public DbSet<ClosingBalanceForEmployerClearanceCertificate> closingBalanceForEmployerClearanceCertificate { get; set; }
        public DbSet<EmployeeStatementResponse> EmployeeStatementResponses { get; set; }

        //public DbSet<EmployeeStatementRequest> EmployeeStatementRequests { get; set; }
        public DbSet<EmployerEstimateBillResponse> EmployerEstimateBillResponses { get; set; }
        public DbSet<EmployerEstimateBillRequest> EmployerEstimateBillRequests { get; set; }
        public DbSet<CurrentP4Result> currentP4Results { get; set; }
        public DbSet<EmployeeEmail> employeeEmail { get; set; }
        public DbSet<PersonSearch> personSearch { get; set; }
        public DbSet<DirectorType> DirectorTypes { get; set; }
        public DbSet<EmployerRegistrationDocument> EmployerRegistrationDocuments { get; set; }
        public DbSet<AnnualContributionStatistic> AnnualContributionStatistics { get; set; }
        public DbSet<ContributionSchedule> ContributionsSchedule { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<POBSContribution> POBSContributions { get; set; }
        public DbSet<EmployerNameAndSSR> EmployersNameAndSSR { get; set; }
        public DbSet<ContibutionUploadHistory> ContibutionUploadHistories { get; set; }
        public DbSet<MaximumInsurablEarning> MaximumInsurablEarnings { get; set; }
    }
}