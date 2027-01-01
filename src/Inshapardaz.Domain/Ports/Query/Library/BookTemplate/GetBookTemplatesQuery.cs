using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Models.Library;
using Paramore.Darker;

namespace Inshapardaz.Domain.Ports.Query.Library.BookTemplate;

public class GetBookTemplatesQuery(int libraryId) : LibraryBaseQuery<IEnumerable<BookTemplateModel>>(libraryId)
{
}

public class GetBookTemplatesQueryHandler(IBookTemplateRepository bookTemplateRepository)
    : QueryHandlerAsync<GetBookTemplatesQuery, IEnumerable<BookTemplateModel>>
{
    [LibraryAuthorize(1)]
    public override async Task<IEnumerable<BookTemplateModel>> ExecuteAsync(GetBookTemplatesQuery query, CancellationToken cancellationToken = new CancellationToken())
    {
        return await bookTemplateRepository.GetBookTemplates(query.LibraryId, cancellationToken);
    }
}
