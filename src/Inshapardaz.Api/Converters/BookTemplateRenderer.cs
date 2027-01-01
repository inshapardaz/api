using Inshapardaz.Api.Controllers;
using Inshapardaz.Api.Mappings;
using Inshapardaz.Api.Views;
using Inshapardaz.Api.Views.Library;
using Inshapardaz.Domain.Adapters;
using Inshapardaz.Domain.Models.Library;

namespace Inshapardaz.Api.Converters;

public interface IRenderBookTemplate
{
    IEnumerable<BookTemplateView> Render(IEnumerable<BookTemplateModel> source, int libraryId);

    BookTemplateView Render(BookTemplateModel template, int libraryId);
}

public class BookTemplateRenderer(IRenderLink linkRenderer, IUserHelper userHelper)
    : IRenderBookTemplate
{
    public IEnumerable<BookTemplateView> Render(IEnumerable<BookTemplateModel> source, int libraryId)
        => source.Select(x => Render(x, libraryId));

    public BookTemplateView Render(BookTemplateModel template, int libraryId)
    {
        var view = template.Map();

        view.Links.Add(linkRenderer.Render(new Link
        {
            ActionName = nameof(BookTemplateController.GetBookTemplateById),
            Method = HttpMethod.Get,
            Rel = RelTypes.Self,
            Parameters = new { libraryId = libraryId, templateId = template.Id }
        }));

        if (template.FileId.HasValue)
        {
            view.Links.Add(linkRenderer.Render(new Link
            {
                ActionName = nameof(FileController.GetLibraryFile),
                Method = HttpMethod.Get,
                Rel = RelTypes.Content,
                Parameters = new { libraryId = libraryId, fileId = template.FileId.Value }
            }));
        }

        if (userHelper.IsLibraryAdmin(libraryId) || userHelper.IsAdmin)
        {
            view.Links.Add(linkRenderer.Render(new Link
            {
                ActionName = nameof(BookTemplateController.UpdateBookTemplate),
                Method = HttpMethod.Put,
                Rel = RelTypes.Update,
                Parameters = new { libraryId = libraryId, templateId = template.Id }
            }));

            view.Links.Add(linkRenderer.Render(new Link
            {
                ActionName = nameof(BookTemplateController.DeleteBookTemplate),
                Method = HttpMethod.Delete,
                Rel = RelTypes.Delete,
                Parameters = new { libraryId = libraryId, templateId = template.Id }
            }));

            view.Links.Add(linkRenderer.Render(new Link
            {
                ActionName = nameof(BookTemplateController.UpdateBookTemplateFile),
                Method = HttpMethod.Put,
                Rel = RelTypes.FileUpload,
                Parameters = new { libraryId = libraryId, templateId = template.Id }
            }));
        }

        return view;
    }
}
