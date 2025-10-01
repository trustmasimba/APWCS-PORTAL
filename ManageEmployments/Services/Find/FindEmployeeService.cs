using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Portal.AppClasses;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;

namespace Portal.ManageEmployments.Services.Find
{
    public class FindEmployeeService : IFindEmployeeService
    {
        private readonly AppDbContext _context;

        public FindEmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FindPersonBasicDetailsResponseDto> GetEmployeeDetailsAsync(string criteria, string searchvalue)
        {
            string description = null;

            try
            {
                description = criteria switch
                {
                    "BPN" => "Business Partner Number",
                    "SSN" => "Social Security Number",
                    "NID" => "National Partner Number",
                    _ => "Identity Number"
                };

                string trimmedValue = searchvalue.Replace(" ", "");

                IdNumber idNumber = new();
                string sql =
                    "SELECT REG.tblPersons.SSNNumber, REG.tblPersons.BusinessPartnerNumber, " + 
                    "REG.tblPersons.FirstName + ' ' + REG.tblPersons.Surname + ' ' + REG.tblPersons.OtherName As" + 
                    " FullName, REG.tblPersons.BirthDate, REG.tblAddress.Address1 + ' ' + REG.tblAddress.Address2 +"+
                    " ' ' + REG.tblAddress.Address3 + ' ' + REG.tblAddress.Address4 + ' ' + REG.tblCity.CityName + "+
                    "' ' + REG.tblCountry.COUNTRY_NAME As Address, REG.tblPersonIDs.IDNumber, REG.tblPersonIDs.IDType"+
                    ", REG.tblGender.CodeDescription AS Gender FROM  REG.tblPersons LEFT OUTER JOIN REG.tblAddress ON"+
                    " REG.tblPersons.BusinessPartnerNumber = REG.tblAddress.BusinessPartnerNumber LEFT OUTER JOIN " +
                    " REG.tblGender ON REG.tblPersons.Sex = REG.tblGender.Code LEFT OUTER JOIN " +
                    " REG.tblCity ON REG.tblAddress.TownCode = REG.tblCity.CityCode LEFT OUTER JOIN " +
                    " REG.tblCountry ON REG.tblAddress.CountryCode = REG.tblCountry.COUNTRY_ACODE LEFT OUTER JOIN " +
                    " REG.tblPersonIDs ON REG.tblPersons.BusinessPartnerNumber = REG.tblPersonIDs.BusinessPartnerNumber ";
                if (criteria == "SSN")
                    sql += " Where REG.tblPersons.SSNNumber = '" + trimmedValue + "'";
                if (criteria == "BPN")
                    sql += " Where REG.tblPersons.BusinessPartnerNumber = '" + trimmedValue + "'";
                if (criteria.Equals("NID"))
                    sql = sql + " Where REG.tblPersonIDs.IDType = 'NID' And REG.tblPersonIDs.IDNumber = '" +
                          idNumber.FormatedIdNumber(trimmedValue) + "'";
                if (criteria.Equals("FID") && trimmedValue.Length > 5)
                    sql = sql + " Where REG.tblPersonIDs.IDType <> 'NID' And REG.tblPersonIDs.IDNumber = '" +
                          trimmedValue + "'";

                List<PersonBasicDetails> personBasicDetailsList = await _context.PersonBasicDetails.FromSqlRaw(sql)
                    .ToListAsync();

                Console.WriteLine(idNumber.NewIdNumber);
                Debug.WriteLine(idNumber.NewIdNumber);


                return personBasicDetailsList.Count != 0
                    ? GetSuccessObject(personBasicDetailsList.FirstOrDefault())
                    : GetNotFoundObject(description, searchvalue);
            }
            catch (Exception exception)
            {
                string message = $"Error occurred whilst trying to get person with {description}: {searchvalue}.";

                //Serilog.Log.Error($"Manage Employments => {message}. {exception}");

                return new FindPersonBasicDetailsResponseDto
                {
                    personBasicDetails = null,
                    IsSuccessful = false,
                    Message = message
                };
            }
        }

        public async Task<PersonIDAddress> GetEmployeePhoneNumberAsync(string criteria, string searchValue)
        {
            FindPersonBasicDetailsResponseDto personBasicDetailsResponseDto =
                await GetEmployeeDetailsAsync(criteria, searchValue);

            if (personBasicDetailsResponseDto.personBasicDetails == null)
                return null;
            
            string ssnNumber = personBasicDetailsResponseDto.personBasicDetails.SSNNumber;
            return await GetPersonIDAddressAsync(ssnNumber);
        }

        public async Task<PersonIDAddress> GetPersonIDAddressAsync(string id)
        {
            try
            {
                List<PersonIDAddress> personIdAddresses = await _context.PersonIDAdrresses
                    .FromSqlRaw("EXEC [P4Portal].[uspFindPersonIDsAddressesBySSN] {0}", id)
                    .ToListAsync();
                
                return personIdAddresses.FirstOrDefault();
            }
            catch (Exception exception)
            {
                return null;
            }
        }
        
        private static FindPersonBasicDetailsResponseDto GetNotFoundObject(string description, string searchValue)
        {
            return new FindPersonBasicDetailsResponseDto
            {
                personBasicDetails = null,
                IsSuccessful = false,
                Message = $"Could not find person with {description}: {searchValue}."
            };
        }

        private FindPersonBasicDetailsResponseDto GetSuccessObject(PersonBasicDetails personBasicDetails)
        {
            return new FindPersonBasicDetailsResponseDto
            {
                personBasicDetails = personBasicDetails,
                IsSuccessful = true,
                Message = ""
            };
        }
    }
}