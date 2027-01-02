using Inshapardaz.Api.Converters;
using Inshapardaz.Api.Extensions;
using Inshapardaz.Api.Mappings;
using Inshapardaz.Api.Views.Library;
using Inshapardaz.Domain.Models;
using Inshapardaz.Domain.Ports.Command.Library.BookTemplate;
using Inshapardaz.Domain.Ports.Query.Library.BookTemplate;
using Microsoft.AspNetCore.Mvc;
using Paramore.Brighter;
using Paramore.Darker;

namespace Inshapardaz.Api.Controllers;

public class BookTemplateController(
    IAmACommandProcessor commandProcessor,
    IQueryProcessor queryProcessor,
    IRenderBookTemplate templateRenderer,
    IRenderFile fileRenderer)
    : Controller
{
    [HttpGet("libraries/{libraryId}/booktemplates", Name = nameof(BookTemplateController.GetBookTemplates))]
    public async Task<IActionResult> GetBookTemplates(int libraryId, CancellationToken token = default(CancellationToken))
    {
        var query = new GetBookTemplatesQuery(libraryId);
        var templates = await queryProcessor.ExecuteAsync(query, cancellationToken: token);

        return new OkObjectResult(templateRenderer.Render(templates, libraryId));
    }

    [HttpGet("libraries/{libraryId}/booktemplates/{templateId}", Name = nameof(BookTemplateController.GetBookTemplateById))]
    public async Task<IActionResult> GetBookTemplateById(int libraryId, int templateId, CancellationToken token = default(CancellationToken))
    {
        var query = new GetBookTemplateByIdQuery(libraryId, templateId);
        var template = await queryProcessor.ExecuteAsync(query, token);

        if (template == null)
        {
            return new NotFoundResult();
        }

        return new OkObjectResult(templateRenderer.Render(template, libraryId));
    }

    [HttpPost("libraries/{libraryId}/booktemplates", Name = nameof(BookTemplateController.CreateBookTemplate))]
    public async Task<IActionResult> CreateBookTemplate(int libraryId, [FromBody] BookTemplateView template, CancellationToken token = default(CancellationToken))
    {
        if (!ModelState.IsValid)
        {
            return new BadRequestObjectResult(ModelState);
        }

        var request = new AddBookTemplateRequest(libraryId, template.Map());
        await commandProcessor.SendAsync(request, cancellationToken: token);

        var renderResult = templateRenderer.Render(request.Result, libraryId);
        return new CreatedResult(renderResult.Links.Self(), renderResult);
    }

    [HttpPut("libraries/{libraryId}/booktemplates/{templateId}", Name = nameof(BookTemplateController.UpdateBookTemplate))]
    public async Task<IActionResult> UpdateBookTemplate(int libraryId, int templateId, [FromBody] BookTemplateView template, CancellationToken token = default(CancellationToken))
    {
        if (!ModelState.IsValid)
        {
            return new BadRequestObjectResult(ModelState);
        }

        template.Id = templateId;
        var request = new UpdateBookTemplateRequest(libraryId, template.Map());
        await commandProcessor.SendAsync(request, cancellationToken: token);

        return new OkObjectResult(templateRenderer.Render(request.Result, libraryId));
    }

    [HttpDelete("libraries/{libraryId}/booktemplates/{templateId}", Name = nameof(BookTemplateController.DeleteBookTemplate))]
    public async Task<IActionResult> DeleteBookTemplate(int libraryId, int templateId, CancellationToken token = default(CancellationToken))
    {
        var request = new DeleteBookTemplateRequest(libraryId, templateId);
        await commandProcessor.SendAsync(request, cancellationToken: token);
        return new NoContentResult();
    }

    [HttpPut("libraries/{libraryId}/booktemplates/{templateId}/file", Name = nameof(BookTemplateController.UpdateBookTemplateFile))]
    public async Task<IActionResult> UpdateBookTemplateFile(int libraryId, int templateId, IFormFile file, CancellationToken token = default(CancellationToken))
    {
        var content = new byte[file.Length];
        using (var stream = new MemoryStream(content))
        {
            await file.CopyToAsync(stream);
        }

        var request = new UpdateBookTemplateFileRequest(libraryId, templateId)
        {
            File = new FileModel
            {
                FileName = file.FileName,
                MimeType = file.ContentType,
                Contents = content
            }
        };

        await commandProcessor.SendAsync(request, cancellationToken: token);

        if (request.Result.HasAddedNew)
        {
            var response = fileRenderer.Render(libraryId, request.Result.File);
            return new CreatedResult(response.Links.Self(), response);
        }

        return new OkResult();
    }
}
