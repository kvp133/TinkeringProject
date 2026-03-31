using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.Auth
{
    public class RegisterRequest
    {
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(2)]
        [MaxLength(50)]
        [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Tên người dùng chỉ được chứa chữ cái và dấu cách")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MinLength(2)]
        [MaxLength(50)]
        [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Tên người dùng chỉ được chứa chữ cái và dấu cách")]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Số điện thoại chỉ được chứa số")]
        [MinLength(10)]
        [MaxLength(11)]
        public string? PhoneNumber { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? GovID { get; set; }

        [StringLength(100)]
        public string? Religion { get; set; }

        [StringLength(10)]
        // Chỉ chấp nhận MALE, FEMALE, OTHER
        [RegularExpression(@"^(MALE|FEMALE|OTHER)$", ErrorMessage = "Giới tính chỉ được chọn trong MALE, FEMALE, OTHER")]
        public string? Sex { get; set; }

        [StringLength(20)]
        public string? Tax { get; set; }

        [StringLength(255)]
        public string? WardId { get; set; }

        [StringLength(255)]
        public string? ProvinceId { get; set; }
        //Date of birth
        [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Ngày sinh phải được nhập theo định dạng yyyy-MM-dd")]
        public string? Dob { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Tên người dùng chỉ được chứa chữ cái và số")]
        [StringLength(255)]
        public string UserName { get; set; } = string.Empty;


    }
}
