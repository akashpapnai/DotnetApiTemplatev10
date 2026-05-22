using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models
{
    public class LoginMaster
    {
        [Key]
        public int? ID { get; set; }
        [Required]
        public string? UserName { get; set; }
        [MaxLength(20, ErrorMessage = "Mobile number cannot exceed 20 characters")]
        [Required]
        public string? MobileNumber { get; set; }
        public string? Password { get; set; }
        public string? VerificationGuid { get; set; }
        public DateTime? ExpiryTime { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string? PinCode { get; set; }
        public int? Gender { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool? IsActive { get; set; }
        public int? RoleId { get; set; }
    }
}
