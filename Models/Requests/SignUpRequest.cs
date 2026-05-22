using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models.Requests;

public class SignUpRequest
{
    [Required]
    public string? UserName { get; set; }
    [Required]
    public string? MobileNumber { get; set; }
    [Required]
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    [Required]
    public string? LastName { get; set; }
    [Required]
    [EmailAddress]
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int CountryId { get; set; }
    public int StateId { get; set; }
    public int CityId { get; set; }
    public string? PinCode { get; set; }
    public int GenderId { get; set; }
}
