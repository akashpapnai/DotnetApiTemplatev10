using System;

namespace DotnetApiTemplatev10.Models.Responses;

public class NewStateResponse
{
  public int StateId { get; set; }
  public string StateName { get; set; } = string.Empty;
  public string CountryIso2 { get; set; } = string.Empty;
}
