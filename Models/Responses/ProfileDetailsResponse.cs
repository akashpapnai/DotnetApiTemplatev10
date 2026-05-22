using System;

namespace DotnetApiTemplatev10.Models.Responses;

public class ProfileDetailsResponse
{
  public int UserId { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? Email { get; set; }
  public string? MobileNumber { get; set; }
  public string? Address { get; set; }
  public int? CountryId { get; set; }
  public string? CountryName { get; set; }
  public int? StateId { get; set; }
  public string? StateName { get; set; }
  public int? CityId { get; set; }
  public string? CityName { get; set; }
  public string? PinCode { get; set; }
  public int? GenderId { get; set; }
  public string? GenderName { get; set; }
}
