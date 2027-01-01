using Inshapardaz.Domain.Models.Library;

namespace Inshapardaz.Domain.Adapters.Repositories.Library;

public interface IBookTemplateRepository
{
    Task<BookTemplateModel> AddBookTemplate(int libraryId, BookTemplateModel template, CancellationToken cancellationToken);

    Task UpdateBookTemplate(int libraryId, BookTemplateModel template, CancellationToken cancellationToken);

    Task UpdateBookTemplateFile(int libraryId, int templateId, long fileId, CancellationToken cancellationToken);

    Task DeleteBookTemplate(int libraryId, int templateId, CancellationToken cancellationToken);

    Task<IEnumerable<BookTemplateModel>> GetBookTemplates(int libraryId, CancellationToken cancellationToken);

    Task<BookTemplateModel> GetBookTemplateById(int libraryId, int templateId, CancellationToken cancellationToken);
}
