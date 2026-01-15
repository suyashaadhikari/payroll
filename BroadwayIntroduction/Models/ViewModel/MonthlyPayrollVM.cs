namespace BroadwayIntroduction.Models.ViewModel
{
    public class MonthlyPayrollVM
    {
        public int EmployeeId { get; set; }
        public string Fullname { get; set; }
        public string FullnameWithId { get; set; }
        public decimal BasicSalary{ get; set; }
        public int TotalAllowance{ get; set; }
        public int TotalDeduction{ get; set; }
        public decimal MonthlySalary{ get; set; }
    }
}
