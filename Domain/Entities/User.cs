using System.ComponentModel.DataAnnotations;

namespace UserApi.Entities
{
    public class User
    {
        public int Id { get; set; }
       
        [Required,]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Mail { get; set; } = string.Empty;

        [Phone, MaxLength(30)]
        public string? PhoneNumber { get; set; }

        public string? SkillsetsCsv { get; set; }

        [MaxLength(200)]
        public string? Hobby { get; set; }
    }
}
