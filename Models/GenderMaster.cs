using System;
using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models;

public class GenderMaster
{
  [Key]
  public int Id { get; set; }
  [Required]
  public string GenderName { get; set; } = "";
}
