using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models.Requests;

public class NewGenderRequest
{
  [Required]
  public int GenderId { get; set; }
  [Required]
  public string GenderName { get; set; } = string.Empty;
}
