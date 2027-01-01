namespace Inshapardaz.Domain.Models.Library;

public class BookTemplateModel
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public long? FileId { get; set; }

    public string FileUrl { get; set; }
}
