using System;
using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models;

public class CountryMaster
{
  [Key]
  public int id { get; set; }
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
