using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace full_project_banck_web.Models
{
    public class accunt
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="error plesee enter for user name")]
        public string username { get; set; }
        [Required(ErrorMessage = "error plesee enter for password ")]
        public string password { get; set; }

        [Required]
        public int permission {  get; set; }




        [NotMapped]
        public string? Acsess_all { get; set; }
        [NotMapped]
        public string? showe_clint { get; set; }
        [NotMapped]

        public string? add_new_clint { get; set; }
        [NotMapped]

        public string? delete_clint { get; set; }
        [NotMapped] 

        public string? update_clint { get; set; }
        [NotMapped]

        public string? transaction { get; set; }
        [NotMapped]

        public string? mange_user { get; set; }
     








    }
}
