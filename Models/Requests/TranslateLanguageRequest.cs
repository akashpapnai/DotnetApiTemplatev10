using System.ComponentModel.DataAnnotations;

namespace DotnetApiTemplatev10.Models.Requests;

public class TranslateLanguageRequest
{
  [Required]
  public string Text { get; set; } = string.Empty;
  [Required]
  public string SourceLanguage { get; set; } = "English";
  [Required]
  public string TargetLanguage { get; set; } = "Hindi";
}
