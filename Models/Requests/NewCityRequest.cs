namespace DotnetApiTemplatev10.Models.Requests;

public class NewCityRequest
{
  public int id { get; set; }
  public int countryId { get; set; }
  public int stateId { get; set; }
  public string name { get; set; } = string.Empty;
  public string stateIso2 { get; set; } = string.Empty;
  public string countryIso2 { get; set; } = string.Empty;
  public string latitude { get; set; } = string.Empty;
  public string longitude { get; set; } = string.Empty;
}
