using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models.Requests;

public class AddCustomerReviewRequest
{
  [Required]
  public string CustomerName { get; set; } = string.Empty;
  public decimal Rating { get; set; }
  [MaxLength(500)]
  public string? Comment { get; set; }
}
