using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models.Requests;

public class AddCustomerReviewRequest
{
  [Required]
  public string CustomerName { get; set; } = string.Empty;
  public decimal Rating { get; set; }
  [MaxLength(500)]
  public string? Comment { get; set; }
}
