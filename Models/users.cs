using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotNet_first_application.Models
{

    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int userId { get; set; }
        [Required]
        public string name { get; set; } = "";
        [Required]
        public string email { get; set; } = "";
        [Required]

        public string address { get; set; } = "";


    }
}