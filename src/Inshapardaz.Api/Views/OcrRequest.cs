using System.ComponentModel.DataAnnotations;

namespace Inshapardaz.Api.Views;

public class OcrRequest
{
    [Required]
    public string Key { get; set; }

    public bool CleanUp { get; set; }

    public string Language { get; set; }
}
