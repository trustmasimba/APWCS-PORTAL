using System;

namespace Portal.Staff.EmployerStatement.Dtos
{
    public class GenerateStatementViewModel
    {
        public string SSRNumber { get; set; }

        public long BusinessPartnerNumber { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

    }
}
