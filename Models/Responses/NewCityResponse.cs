using System;

namespace DotnetApiTemplatev10.Models.Responses;

public class NewCityResponse
{
  public int CityId { get; set; }
  public string CityName { get; set; } = string.Empty;
  public string StateIso2 { get; set; } = string.Empty;
  public string CountryIso2 { get; set; } = string.Empty;
}
