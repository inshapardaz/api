using Inshapardaz.Domain.Adapters.Repositories;
using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Models;
using Paramore.Brighter;

namespace Inshapardaz.Domain.Ports.Command.Library.BookTemplate;

public class DeleteBookTemplateRequest(int libraryId, int templateId) : LibraryBaseCommand(libraryId)
{
    public int TemplateId { get; } = templateId;
}

public class DeleteBookTemplateRequestHandler(IBookTemplateRepository bookTemplateRepository, IFileRepository fileRepository, IFileStorage fileStorage)
    : RequestHandlerAsync<DeleteBookTemplateRequest>
{
    [LibraryAuthorize(1, Role.LibraryAdmin)]
    public override async Task<DeleteBookTemplateRequest> HandleAsync(DeleteBookTemplateRequest command, CancellationToken cancellationToken = new CancellationToken())
    {
        var template = await bookTemplateRepository.GetBookTemplateById(command.LibraryId, command.TemplateId, cancellationToken);

        if (template != null && template.FileId.HasValue)
        {
            var file = await fileRepository.GetFileById(template.FileId.Value, cancellationToken);
            if (file != null)
            {
                await fileStorage.DeleteFile(file.FilePath, cancellationToken);
                await fileRepository.DeleteFile(file.Id, cancellationToken);
            }
        }

        await bookTemplateRepository.DeleteBookTemplate(command.LibraryId, command.TemplateId, cancellationToken);

        return await base.HandleAsync(command, cancellationToken);
    }
}
