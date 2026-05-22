using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models.Requests;

public class NewCountryRequest
{
  public int id { get; set; } = 0;
  [Required]
  public string name { get; set; } = "";
  [Required]
  public string iso2 { get; set; } = "";
  [Required]
  public string iso3 { get; set; } = "";
  [Required]
  public string phonecode { get; set; } = "";
  [Required]
  public string capital { get; set; } = "";
  [Required]
  public string currency { get; set; } = "";
  public string? native { get; set; }
  public string? emoji { get; set; }
}
