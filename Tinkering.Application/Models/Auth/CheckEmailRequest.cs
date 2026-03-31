using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.Auth
{
    public class CheckEmailRequest
    {
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; } = string.Empty;
    }
}

