namespace DotnetApiTemplatev10.Models.Requests;

public class ProfileUpdateRequest
{
  public string? FirstName { get; set; }
  public string? MiddleName { get; set; }
  public string? LastName { get; set; }
  public string? Email { get; set; }
  public string? MobileNumber { get; set; }
  public string? Address { get; set; }
  public int? CountryId { get; set; }
  public int? StateId { get; set; }
  public int? CityId { get; set; }
  public string? PinCode { get; set; }
  public int? GenderId { get; set; }
}
