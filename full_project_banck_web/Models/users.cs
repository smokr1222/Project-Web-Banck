using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace full_project_banck_web.Models
{
    public class users
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage ="can not be empty ?? ")]
        [MaxLength(5,ErrorMessage ="error can not by adding for 5 ")]
        public string accuntnumber { get; set; }
        [Required(ErrorMessage = "can not be empty ?? ")]
        [MaxLength(10, ErrorMessage = "error can not by adding for 10 ")]
        public string pincode { get; set; }
        [Required(ErrorMessage = "can not be empty ?? ")]
        [MaxLength(15, ErrorMessage = "error can not by adding for 5 ")]
        [DataType(DataType.PhoneNumber)]
        public string? phone { get; set; }
        [Required(ErrorMessage = "can not be empty ?? ")]
        [MaxLength(20, ErrorMessage = "error can not by adding for 5 ")]
        public string name { get; set; }
        [Required(ErrorMessage = "can not be empty ?? ")]
        public double balens { get; set; }
        [NotMapped]
        public double transaction_doler { get; set; }






    }
}
