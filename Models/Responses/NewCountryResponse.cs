using System;

namespace QrKawach.Models.Responses;

public class NewCountryResponse
{
  public int CountryId { get; set; }
  public string CountryName { get; set; } = "";
  public string Capital { get; set; } = "";
  public string Currency { get; set; } = "";
}
