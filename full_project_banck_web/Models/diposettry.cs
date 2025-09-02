using System.ComponentModel.DataAnnotations;

namespace full_project_banck_web.Models
{
    public class diposettry
    {
        [Key]
        public int id {  get; set; }
        [Required]
        public string accunt_diposet {  get; set; }
        [Required]
        public string diposet_name { get; set; }
        [Required]
        public double diposet {  get; set; }
        public string diposet_description { get; set; }

    }
}
