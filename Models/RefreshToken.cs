using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Token { get; set; }
        [Required]
        public DateTime Expires { get; set; }
        [Required]
        public DateTime CreatedOn { get; set; }
        [Required]
        public int? CreatedBy { get; set; }
        public DateTime? Revoked { get; set; }
        public string? ReplacedByToken { get; set; }
        public bool IsActive => Revoked == null && !IsExpired;
        public bool IsExpired => DateTime.UtcNow >= Expires;
    }
}
