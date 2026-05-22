using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models;

public class StateMaster
{
  [Key]
  public int id { get; set; }
  [Required]
  public string name { get; set; } = "";
  [Required]
  public string iso2 { get; set; } = "";
  [Required]
  public int countryId { get; set; }
  [Required]
  public string countryIso2 { get; set; } = "";
}
