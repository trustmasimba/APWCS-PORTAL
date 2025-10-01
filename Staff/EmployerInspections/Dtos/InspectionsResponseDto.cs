using System.Collections.Generic;

namespace Portal.Staff.EmployerInspections.Dtos
{
    public class InspectionsResponseDto
    {
       public bool IsValid { get; set; }
       public string Errors { get; set; }
       public List<InspectionSheetDto> Inspections { get; set; }
    }
}
