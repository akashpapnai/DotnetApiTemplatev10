using System;
using System.ComponentModel.DataAnnotations;

namespace QrKawach.Models;

public class GenderMaster
{
  [Key]
  public int Id { get; set; }
  [Required]
  public string GenderName { get; set; } = "";
}
