using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.ManageEmployments.Services.Save
{
    public interface ISaveEmployeeService
    {
        Task<StatusResponse> AddEmployeeAsync(Person model, string userName, long businessPartnerNumber);
        Task<StatusResponse> UpdateEmployeeAsync(PersonIDAddress model, string userName, long businessPartnerNumber);

        Task<StatusResponse> UpdateEmploymentAsync(string StartDate, DateTime? endDates, string StartingSalary, string WorksNumber,
            string WorkStation, string Occupation, string NatureofEmployment, string StatusofEmployment, string Ministry,
            string PersonBP, string EmployerBP, string EmploymentSq, string userName);

        Task<StatusResponse> AddEmploymentAsync(AddEmploymentRequestDto addEmploymentRequestDto);
        // string empStartDate,
        //     DateTime? endDates,string empCurrency, string empStartSalary, string empWorksNumber, string empWorkStation,
        //     string empOccupation, string empNatureOfEmp, string empStatusEmp,
        //     string empMinistry, string personBP, long BPN, string userName, string TradeName);

        Task<StatusResponse> MassInsertEmployeeAsync(MassRegistrationEmployeeDto personRecord, long EmployerBPN, string userName);

        Task<StatusResponse> MassTerminateEmploymentAsync(MassTerminationEmployeeDto personRecord, string userName);

        Task<StatusResponse> InsertMassTerminationBatch(string batchNumber);

        Task<StatusResponse> TerminateEmploymentAsync(string StartDate, DateTime? endDates,
            string PersonBP, string EmployerBP, string EmploymentSq, string userName);

    }
}