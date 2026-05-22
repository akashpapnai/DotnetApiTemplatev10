using System;
using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models;

public class CityMaster
{
  [Key]
  public int id { get; set; }
  [Required]
  public string name { get; set; } = "";
  [Required]
  public string latitude { get; set; } = "";
  [Required]
  public string longitude { get; set; } = "";
  [Required]
  public int countryId { get; set; }
  [Required]
  public string countryIso2 { get; set; } = "";
  [Required]
  public int stateId { get; set; }
  [Required]
  public string stateIso2 { get; set; } = "";
}
