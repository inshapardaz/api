using System.Data;
using FluentMigrator;

namespace Inshapardaz.Database.Migrations;

// Per-library Word publish templates: an uploaded .docx (built from Word's Normal.dotx)
// whose styles/headers/footers get cloned when publishing a book to Word, instead of
// always writing a bare document from scratch.
[Migration(000016)]
public class Migration000016_AddBookTemplates : Migration
{
    public override void Up()
    {
        Create.Table(Tables.BookTemplate).InSchema(Schemas.Library)
            .WithColumn(Columns.Id).AsInt32().PrimaryKey().Identity()
            .WithColumn(Columns.Name).AsString(256).NotNullable()
            .WithColumn(Columns.Description).AsString(int.MaxValue).Nullable()
            .WithColumn(Columns.FileId).AsInt64().Nullable()
                .ForeignKey("FK_BookTemplate_File", Schemas.Library, Tables.File, Columns.Id).OnDelete(Rule.SetNull)
            .WithColumn("LibraryId").AsInt32()
                .ForeignKey("FK_BookTemplate_Library", Schemas.Library, Tables.Library, Columns.Id).OnDeleteOrUpdate(Rule.Cascade)
            .WithColumn(Columns.DateCreated).AsDateTime2().WithDefaultValue(SystemMethods.CurrentDateTime);
    }

    public override void Down()
    {
        Delete.Table(Tables.BookTemplate).InSchema(Schemas.Library);
    }
}
