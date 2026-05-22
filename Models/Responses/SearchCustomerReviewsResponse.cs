using System;

namespace DotnetApiTemplatev10.Models.Responses;

public class SearchCustomerReviewsResponse
{
  public string CustomerName { get; set; } = string.Empty;
  public string? RelevantComments { get; set; }
  public decimal Ratings { get; set; }
  public double Score { get; set; }
}
