using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Exception;
using Inshapardaz.Domain.Models;
using Inshapardaz.Domain.Models.Library;
using Paramore.Brighter;

namespace Inshapardaz.Domain.Ports.Command.Library.BookTemplate;

public class UpdateBookTemplateRequest(int libraryId, BookTemplateModel template) : LibraryBaseCommand(libraryId)
{
    public BookTemplateModel Template { get; } = template;

    public BookTemplateModel Result { get; set; }
}

public class UpdateBookTemplateRequestHandler(IBookTemplateRepository bookTemplateRepository) : RequestHandlerAsync<UpdateBookTemplateRequest>
{
    [LibraryAuthorize(1, Role.LibraryAdmin)]
    public override async Task<UpdateBookTemplateRequest> HandleAsync(UpdateBookTemplateRequest command, CancellationToken cancellationToken = new CancellationToken())
    {
        var template = await bookTemplateRepository.GetBookTemplateById(command.LibraryId, command.Template.Id, cancellationToken);

        if (template == null)
        {
            throw new NotFoundException();
        }

        template.Name = command.Template.Name;
        template.Description = command.Template.Description;

        await bookTemplateRepository.UpdateBookTemplate(command.LibraryId, template, cancellationToken);
        command.Result = template;

        return await base.HandleAsync(command, cancellationToken);
    }
}
