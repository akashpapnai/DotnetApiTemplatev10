using System.ComponentModel.DataAnnotations;

namespace qr_kawach.Models.Requests
{
    public class VerifyOTPRequest
    {
        /// <summary>
        /// User's Mobile Number
        /// </summary>
        [Required]
        [MaxLength(20, ErrorMessage = "Mobile number cannot exceed 20 characters")]
        public string MobileNumber { get; set; } = "";
        /// <summary>
        /// One Time Password
        /// </summary>
        [Required]
        public string? OTP { get; set; }
    }
}