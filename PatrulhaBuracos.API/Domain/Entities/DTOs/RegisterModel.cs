using System.ComponentModel.DataAnnotations;

namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "User Name is required")]
        public string? Username { get; set; }
        [EmailAddress]
        [Required(ErrorMessage = "User Email is required")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "User Password is required")]
        public string? Password { get; set; }
    }
}
