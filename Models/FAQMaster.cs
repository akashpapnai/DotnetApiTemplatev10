using System.ComponentModel.DataAnnotations;
using Pgvector;

namespace DotnetApiTemplatev10.Models;

public class FAQMaster
{
  [Key]
  public int Id { get; set; }
  [Required]
  public string Question { get; set; } = string.Empty;
  [Required]
  public string Answer { get; set; } = string.Empty;
  [Required]
  public Vector? Embedding { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
