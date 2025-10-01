using AutoMapper;
using Portal.Staff.EmployerRegistration.Dto;
using System.Globalization;

namespace Portal.Staff.EmployerRegistration.Profiles
{
    public class EmployerDetailsProfile : Profile
    {
        public EmployerDetailsProfile()
        {

            CreateMap<EmployerDto, FormattedEmployerDetails>()
                .ForMember(destinationMember => destinationMember.CommencementDate,
                    memberOptions => memberOptions
                        .MapFrom(sourceMember => sourceMember.CommencementDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture)))
                .ForMember(destinationMember => destinationMember.RegistrationDate,
                    memberOptions => memberOptions
                        .MapFrom(sourceMember => sourceMember.RegistrationDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture)));
        }
    }
}
