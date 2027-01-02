using Inshapardaz.Domain.Models.Library;
using Inshapardaz.Api.Views.Library;

namespace Inshapardaz.Api.Mappings;

public static class BookTemplateMapper
{
    public static BookTemplateView Map(this BookTemplateModel source)
        => new BookTemplateView
        {
            Id = source.Id,
            Name = source.Name,
            Description = source.Description
        };

    public static BookTemplateModel Map(this BookTemplateView source)
        => new BookTemplateModel
        {
            Id = source.Id,
            Name = source.Name,
            Description = source.Description
        };
}
