using System;
using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models.Requests;

public class NewStateRequest
{
  public int id { get; set; }
  [Required]
  public int countryId { get; set; }
  [Required]
  public string name { get; set; } = string.Empty;
  [Required]
  public string iso2 { get; set; } = string.Empty;
  [Required]
  public string countryIso2 { get; set; } = string.Empty;
}
