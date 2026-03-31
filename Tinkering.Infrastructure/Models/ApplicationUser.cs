using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Infrastructure.Models
{
    [Table("Sys_User")]
    public class ApplicationUser : IdentityUser, IBaseModel
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [StringLength(255)]
        public string? WardId { get; set; }

        [StringLength(255)]
        public string? ProvinceId { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(10)]
        [RegularExpression(@"^(MALE|FEMALE|OTHER)$", ErrorMessage = "Giới tính chỉ được chọn trong MALE, FEMALE, OTHER")]
        public string? Sex { get; set; }

        [StringLength(20)]
        public string? GovID { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Description { get; set; } = string.Empty; // For teacher using field about me
        public string? AvatarUrl { get; set; }
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        
        // Email verification fields
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationTokenExpiryTime { get; set; }
        
        // Password reset fields
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiryTime { get; set; }
    }
}
