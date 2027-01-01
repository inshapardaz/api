using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Exception;
using Inshapardaz.Domain.Helpers;
using Inshapardaz.Domain.Models;
using Inshapardaz.Domain.Ports.Command.File;
using Paramore.Brighter;

namespace Inshapardaz.Domain.Ports.Command.Library.BookTemplate;

public class UpdateBookTemplateFileRequest(int libraryId, int templateId) : LibraryBaseCommand(libraryId)
{
    public int TemplateId { get; } = templateId;

    public FileModel File { get; set; }

    public RequestResult Result { get; set; } = new RequestResult();

    public class RequestResult
    {
        public FileModel File { get; set; }

        public bool HasAddedNew { get; set; }
    }
}

public class UpdateBookTemplateFileRequestHandler(IBookTemplateRepository bookTemplateRepository, IAmACommandProcessor commandProcessor)
    : RequestHandlerAsync<UpdateBookTemplateFileRequest>
{
    [LibraryAuthorize(1, Role.LibraryAdmin)]
    public override async Task<UpdateBookTemplateFileRequest> HandleAsync(UpdateBookTemplateFileRequest command, CancellationToken cancellationToken = new CancellationToken())
    {
        var template = await bookTemplateRepository.GetBookTemplateById(command.LibraryId, command.TemplateId, cancellationToken);

        if (template == null)
        {
            throw new NotFoundException();
        }

        var fileName = FilePathHelper.GetBookTemplateFileName(command.File.FileName);
        var filePath = FilePathHelper.GetBookTemplatePath(command.LibraryId, command.TemplateId, fileName);

        var saveContentCommand = new SaveFileCommand(fileName, filePath, command.File.Contents)
        {
            MimeType = command.File.MimeType,
            ExistingFileId = template.FileId,
            IsPublic = false,
        };

        await commandProcessor.SendAsync(saveContentCommand, cancellationToken: cancellationToken);
        command.Result.File = saveContentCommand.Result;

        if (!template.FileId.HasValue)
        {
            command.Result.HasAddedNew = true;
            await bookTemplateRepository.UpdateBookTemplateFile(command.LibraryId, command.TemplateId, command.Result.File.Id, cancellationToken);
        }

        return await base.HandleAsync(command, cancellationToken);
    }
}
