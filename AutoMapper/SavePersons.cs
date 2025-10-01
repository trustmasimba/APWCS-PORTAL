using AutoMapper;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AutoMapper
{
    public class SavePersonsProfile : Profile
    {
        /// <summary>
        /// SavePersons profile constructor
        /// </summary>
        public SavePersonsProfile()
        {
            CreateMap<PersonDto, SavePersonRequest>();
        }
    }
}
