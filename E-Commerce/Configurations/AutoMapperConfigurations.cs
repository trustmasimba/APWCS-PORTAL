using System;
using System.Globalization;
using AutoMapper;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Models;

namespace Portal.E_Commerce.Configurations { 

public class AutoMapperConfigurations : Profile
{
    public AutoMapperConfigurations()
    {
        CreateMap<Payment, PaymentResponseDto>()
            .ForMember(destinationMember => destinationMember.ApwcsAmount,
                memberOptions => memberOptions
                    .MapFrom(sourceMember => sourceMember.APWCSAmount))
            .ForMember(destinationMember => destinationMember.PobsAmount,
                memberOptions => memberOptions
                    .MapFrom(sourceMember => sourceMember.POBSAmount))
            .ForMember(destinationMember => destinationMember.SsrNumber,
                memberOptions => memberOptions
                    .MapFrom(sourceMember => sourceMember.SSRNumber))
            .ForMember(destinationMember => destinationMember.DateCreated,
                memberOptions => memberOptions
                    .MapFrom(sourceMember =>
                        DateTime.ParseExact(
                            sourceMember.DateCreated.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture
                        )));
    }
}
}