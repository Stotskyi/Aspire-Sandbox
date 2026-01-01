using Microsoft.EntityFrameworkCore;
using Notes.Api.Data;
using Notes.Api.Features.CreateNote;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("sandbox-notes")));

builder.EnrichNpgsqlDbContext<NotesDbContext>();

builder.Services.AddHttpClient("TagsApi", client =>
{
    client.BaseAddress = new Uri("https+http://tags-api");
});

builder.Services.AddOpenApi("v1");

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //apply EF Migrations
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

app.MapPost("notes", CreateNoteEndpoint.CreateNote);

app.Run();