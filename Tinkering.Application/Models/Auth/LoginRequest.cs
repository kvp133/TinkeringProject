using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.Auth
{
    public class LoginRequest
    {
        [Required]
        [StringLength(255)]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Tên người dùng chỉ được chứa chữ cái và số")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
