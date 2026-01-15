using BroadwayIntroduction.Models;
using Microsoft.EntityFrameworkCore;

namespace BroadwayIntroduction.DAO
{
    public class ApplicationDbContext : DbContext
    {

        // 1, Properties      2, Methods

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        
        public DbSet<UserGroup> UserGroup { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<Users> Users { get; set; }

        public DbSet<EmployeeDeductionInfo> EmployeeDeductionInfo { get; set; }
        public DbSet<DeductionHead> DeductionHead { get; set; }
        public DbSet<EmployeeHead> EmployeeHead { get; set; }

        public DbSet<Allowance> Allowance  { get; set; }

        public DbSet<EmployeeAllowanceInfo> EmployeeAllowanceInfo { get; set; }
        public DbSet<Employee> Employee  { get; set; }



    }


}
