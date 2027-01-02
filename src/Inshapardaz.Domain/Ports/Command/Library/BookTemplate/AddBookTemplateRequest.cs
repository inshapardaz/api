using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Models;
using Inshapardaz.Domain.Models.Library;
using Paramore.Brighter;

namespace Inshapardaz.Domain.Ports.Command.Library.BookTemplate;

public class AddBookTemplateRequest(int libraryId, BookTemplateModel template) : LibraryBaseCommand(libraryId)
{
    public BookTemplateModel Template { get; } = template;

    public BookTemplateModel Result { get; set; }
}

public class AddBookTemplateRequestHandler(IBookTemplateRepository bookTemplateRepository) : RequestHandlerAsync<AddBookTemplateRequest>
{
    [LibraryAuthorize(1, Role.LibraryAdmin)]
    public override async Task<AddBookTemplateRequest> HandleAsync(AddBookTemplateRequest command, CancellationToken cancellationToken = new CancellationToken())
    {
        command.Result = await bookTemplateRepository.AddBookTemplate(command.LibraryId, command.Template, cancellationToken);
        return await base.HandleAsync(command, cancellationToken);
    }
}
