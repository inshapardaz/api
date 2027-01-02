using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Models.Library;
using Paramore.Darker;

namespace Inshapardaz.Domain.Ports.Query.Library.BookTemplate;

public class GetBookTemplateByIdQuery(int libraryId, int templateId) : LibraryBaseQuery<BookTemplateModel>(libraryId)
{
    public int TemplateId { get; } = templateId;
}

public class GetBookTemplateByIdQueryHandler(IBookTemplateRepository bookTemplateRepository)
    : QueryHandlerAsync<GetBookTemplateByIdQuery, BookTemplateModel>
{
    [LibraryAuthorize(1)]
    public override async Task<BookTemplateModel> ExecuteAsync(GetBookTemplateByIdQuery query, CancellationToken cancellationToken = new CancellationToken())
    {
        return await bookTemplateRepository.GetBookTemplateById(query.LibraryId, query.TemplateId, cancellationToken);
    }
}
