using System;

namespace Portal.Staff.EmployerStatement.Dtos
{
    public class StatementDto
    {
        public string Scheme { get; set; }
        public long BpNumber { get; set; }
        public decimal Amount { get; set; }
        public string Reference { get; set; }
        public decimal RunningBalance { get; set; }
        public string TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
