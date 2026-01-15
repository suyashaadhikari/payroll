using System.ComponentModel.DataAnnotations;

namespace BroadwayIntroduction.Models
{
    public class DeductionHead
    {

        [Key]
        public int DeductionHeadId { get; set; }


        public string DeductionHeadName { get; set; }


        public string DeductionHeadCode { get; set; }

        public int OrderKey { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
