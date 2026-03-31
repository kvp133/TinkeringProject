using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.Auth
{
    public class CheckUserNameRequest
    {
        [Required(ErrorMessage = "Username không được để trống")]
        [StringLength(255)]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Tên người dùng chỉ được chứa chữ cái và số")]
        public string UserName { get; set; } = string.Empty;
    }
}

