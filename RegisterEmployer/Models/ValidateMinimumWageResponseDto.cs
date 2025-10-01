namespace Portal.RegisterEmployer.Models
{
    public class ValidateMinimumWageResponseDto
    {
        public int ErrorNumber { get; set; }
        public int RowsAffected { get; set; }
        public string ErrorMessage { get; set; } 
        public decimal MinimumWage { get; set; }  
    }
}