using System.ComponentModel.DataAnnotations;

namespace Inshapardaz.Api.Views.Library;

public class BookTemplateView : ViewWithLinks
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    public string Description { get; set; }
}
