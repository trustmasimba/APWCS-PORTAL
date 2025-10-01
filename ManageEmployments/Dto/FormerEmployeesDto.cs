using Portal.ManageEmployments.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Dto
{
    public class FormerEmployeesDto
    {
       public int Totalrows { get; set; }
       public int Totalrowsafterfiltering { get; set; }
       public List<FormerEmployee> FormerEmployees { get; set; } 
    }
}
