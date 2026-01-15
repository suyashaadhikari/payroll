using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BroadwayIntroduction.Models
{
    public class EmployeeAllowanceInfo
    {
        [Key]
        public int EmployeeAllowanceID { get; set; }
        public int EmployeeID { get; set; }
        public int AllowanceHeadId { get; set; }
        public int AllowanceYear { get; set; }
        public int AllowanceMonth { get; set; }
        public int Amount { get; set; }
        public bool isActive { get; set; }



        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }


        [ForeignKey("AllowanceHeadId")]
        public virtual Allowance Allowance { get; set; }

    }
}
