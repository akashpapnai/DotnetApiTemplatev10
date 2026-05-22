using System.ComponentModel.DataAnnotations;
using Pgvector;

namespace DotnetApiTemplatev10.Models;

public class CustomerReviewMaster
{
  [Key]
  public int ReviewId { get; set; }
  [Required]
  public string CustomerName { get; set; } = string.Empty;
  [Required]
  public decimal Rating { get; set; }
  public string? Comment { get; set; }
  public Vector? CommentEmbedding { get; set; }
  [Required]
  public DateTime CreatedOn { get; set; }
}
