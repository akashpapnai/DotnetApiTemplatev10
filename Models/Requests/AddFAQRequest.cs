using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models.Requests;

public class AddFAQRequest
{
  [Required]
  [MaxLength(100)]
  public string Question { get; set; } = string.Empty;
  [Required]
  [MaxLength(500)]
  public string Answer { get; set; } = string.Empty;
}
