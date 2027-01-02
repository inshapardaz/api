using Dapper;
using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Models.Library;

namespace Inshapardaz.Adapters.Database.MySql.Repositories.Library;

public class BookTemplateRepository(MySqlConnectionProvider connectionProvider) : IBookTemplateRepository
{
    public async Task<BookTemplateModel> AddBookTemplate(int libraryId, BookTemplateModel template, CancellationToken cancellationToken)
    {
        int id;
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"Insert Into BookTemplate (`Name`, `Description`, FileId, LibraryId)
                            VALUES (@Name, @Description, @FileId, @LibraryId);
                            SELECT LAST_INSERT_ID();";
            var parameter = new { LibraryId = libraryId, Name = template.Name, Description = template.Description, FileId = template.FileId };
            var command = new CommandDefinition(sql, parameter, cancellationToken: cancellationToken);
            id = await connection.ExecuteScalarAsync<int>(command);
        }

        return await GetBookTemplateById(libraryId, id, cancellationToken);
    }

    public async Task UpdateBookTemplate(int libraryId, BookTemplateModel template, CancellationToken cancellationToken)
    {
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"UPDATE BookTemplate
                            SET `Name` = @Name,
                                `Description` = @Description
                            WHERE Id = @Id
                                AND LibraryId = @LibraryId";
            var parameter = new { LibraryId = libraryId, Name = template.Name, Description = template.Description, Id = template.Id };
            var command = new CommandDefinition(sql, parameter, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }
    }

    public async Task UpdateBookTemplateFile(int libraryId, int templateId, long fileId, CancellationToken cancellationToken)
    {
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"UPDATE BookTemplate SET FileId = @FileId WHERE Id = @Id AND LibraryId = @LibraryId";
            var command = new CommandDefinition(sql, new { Id = templateId, LibraryId = libraryId, FileId = fileId }, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }
    }

    public async Task DeleteBookTemplate(int libraryId, int templateId, CancellationToken cancellationToken)
    {
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"DELETE FROM BookTemplate WHERE LibraryId = @LibraryId AND Id = @Id";
            var command = new CommandDefinition(sql, new { LibraryId = libraryId, Id = templateId }, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }
    }

    public async Task<IEnumerable<BookTemplateModel>> GetBookTemplates(int libraryId, CancellationToken cancellationToken)
    {
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"SELECT t.Id, t.Name, t.Description, t.FileId, f.FilePath AS FileUrl
                            FROM BookTemplate AS t
                                LEFT OUTER JOIN `File` f ON f.Id = t.FileId
                            WHERE t.LibraryId = @LibraryId
                            ORDER BY t.Name ASC";
            var command = new CommandDefinition(sql, new { LibraryId = libraryId }, cancellationToken: cancellationToken);

            return await connection.QueryAsync<BookTemplateModel>(command);
        }
    }

    public async Task<BookTemplateModel> GetBookTemplateById(int libraryId, int templateId, CancellationToken cancellationToken)
    {
        using (var connection = connectionProvider.GetLibraryConnection())
        {
            var sql = @"SELECT t.Id, t.Name, t.Description, t.FileId, f.FilePath AS FileUrl
                            FROM BookTemplate AS t
                                LEFT OUTER JOIN `File` f ON f.Id = t.FileId
                            WHERE t.LibraryId = @LibraryId AND t.Id = @Id";
            var command = new CommandDefinition(sql, new { LibraryId = libraryId, Id = templateId }, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<BookTemplateModel>(command);
        }
    }
}
