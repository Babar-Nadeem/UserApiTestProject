using System.ComponentModel.DataAnnotations;

namespace UserMvcApp.Models
{
    public class User
    {
        public int Id { get; set; }
       
        [Required]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        [Display(Name = "Email")]
        public string Mail { get; set; } = string.Empty;

        [Phone]
        [MaxLength(30)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Skills (comma separated)")]
        public string? SkillsetsCsv { get; set; }

        [MaxLength(200)]
        [Display(Name = "Hobby")]
        public string? Hobby { get; set; }
    }
}
