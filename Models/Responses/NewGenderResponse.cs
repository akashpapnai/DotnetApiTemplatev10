using System;

namespace QrKawach.Models.Responses;

public class NewGenderResponse
{
  public int GenderId { get; set; }
  public string GenderName { get; set; } = string.Empty;
}
