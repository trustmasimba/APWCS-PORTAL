using AutoMapper;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AutoMapper
{
    public class SaveRelationshipProfile : Profile
    {
        /// <summary>
        /// SavePersons profile constructor
        /// </summary>
        public SaveRelationshipProfile()
        {
            //CreateMap<SavePersonRequestDto, RelationshipDocumentRequestDto>();
            CreateMap< PersonDto, RelationshipDocumentRequestDto>();
        }
    }
}
