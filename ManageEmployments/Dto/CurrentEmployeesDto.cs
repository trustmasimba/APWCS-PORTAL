using Portal.ManageEmployments.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Dto
{
    public class CurrentEmployeesDto
    {
       public int Totalrows { get; set; }
       public int Totalrowsafterfiltering { get; set; }
       public List<CurrentEmployee> CurrentEmployees { get; set; } 
    }
}
