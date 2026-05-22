using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models.Requests
{
    public class LoginRequest
    {
        /// <summary>
        /// User's Mobile Number
        /// </summary>
        [Required]
        [MinLength(10, ErrorMessage = "Minimum of 10 digit Mobile Number is Required")]
        public string MobileNumber { get; set; } = string.Empty;
    }
}
