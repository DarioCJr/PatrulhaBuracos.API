using System.ComponentModel.DataAnnotations;

namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public class LoginModel
    {
        [Required(ErrorMessage = "User Name is required")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "User Password is required")]
        public string? Password { get; set; }
    }
}
