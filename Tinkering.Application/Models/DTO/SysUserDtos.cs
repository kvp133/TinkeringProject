using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    public class SysUserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? WardId { get; set; }
        public string? WardName { get; set; }
        public string? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public string? Address { get; set; }
        public string? GovID { get; set; }
        public string? Dob { get; set; }
        public string? Religion { get; set; }
        public string? Sex { get; set; }
        public string? Tax { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Description { get; set; }
        
        public bool FlagActive { get; set; }
        public bool? EmailConfirmed { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class SysUserCreateRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? WardId { get; set; }
        public string? ProvinceId { get; set; }
        public string? Address { get; set; }
        public string? GovID { get; set; }
        public string? Religion { get; set; }
        public string? Sex { get; set; }
        public string? Tax { get; set; }
        public string? AvatarUrl { get; set; }
        public bool FlagActive { get; set; } = true;
        /// <summary>
        /// Single role name (1 user chỉ có 1 role).
        /// </summary>
        public string? Role { get; set; }
    }

    public class SysUserUpdateRequest
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        
        [EmailAddress]
        public string? Email { get; set; }
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? WardId { get; set; }
        public string? ProvinceId { get; set; }
        public string? Address { get; set; }
        public string? GovID { get; set; }
        public string? Religion { get; set; }
        public string? Sex { get; set; }
        public string? Tax { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Dob { get; set; }
        public string? Description { get; set; }
        public bool FlagActive { get; set; } = true;
        /// <summary>
        /// Single role name (1 user chỉ có 1 role).
        /// </summary>
        public string? Role { get; set; }
    }

    public class SysUserChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;
        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class SysUserSelfUpdateRequest
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        
        [EmailAddress]
        public string? Email { get; set; }
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? WardId { get; set; }
        public string? ProvinceId { get; set; }
        public string? Address { get; set; }
        public string? GovID { get; set; }
        public string? Religion { get; set; }
        public string? Dob { get; set; }
        public string? Sex { get; set; }
        public string? Tax { get; set; }
        public string? AvatarUrl { get; set; }
        public bool FlagActive { get; set; } = true;
        public string? Description { get; set; }
    }

    public class UserFilterRequest
    {
        public bool? FlagActive { get; set; }
        public string? RoleName { get; set; }
        public bool? EmailConfirmed { get; set; }
    }

    /// <summary>
    /// Internal model for instructor profile candidate selection
    /// </summary>
    internal sealed class InstructorProfileCandidate
    {
        public string Id { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
