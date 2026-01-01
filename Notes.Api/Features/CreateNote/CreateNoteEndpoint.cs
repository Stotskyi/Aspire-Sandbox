using System.Numerics;
using Microsoft.AspNetCore.Mvc;
using Notes.Api.Data;
using Sandbox.Shared.Contracts;

namespace Notes.Api.Features.CreateNote;

internal static class CreateNoteEndpoint
{
    public record Request(string Title, string Content);

    public record Response(Guid Id, string Title, string Content, DateTime CreatedAtUtc, List<TagResponse> Tags);
    
    public static async Task<IResult> CreateNote([FromBody] Request request, NotesDbContext dbContext, ILogger<Program> logger, IHttpClientFactory httpClientFactory)
    {
        try
        {
            var note = new Note
            {
                Id = Guid.CreateVersion7(),
                Title = request.Title,
                Content = request.Content,
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.Notes.Add(note);

            await dbContext.SaveChangesAsync();

            var analyzeNoteRequest = new AnalyzeNoteRequest(note.Id, note.Title, note.Content);

            var tags = await AnalyzeNoteForTags(analyzeNoteRequest, httpClientFactory, logger);
            
            var response = new Response(note.Id, note.Title, note.Content, note.CreatedAtUtc, tags);

            return Results.Created($"notes/{note.Id}", response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating note");
            return Results.Problem("An error occured while creating the note");
        }

    }

    private static async Task<List<TagResponse>> AnalyzeNoteForTags(
        AnalyzeNoteRequest request,
        IHttpClientFactory httpClientFactory,
        ILogger logger)
    {
        try
        {
            var client = httpClientFactory.CreateClient("TagsApi");
            var response = await client.PostAsJsonAsync("tags/analyze", request);

            if (response.IsSuccessStatusCode)
            {
                var tags = await response.Content.ReadFromJsonAsync<AnalyzeNoteResponse>();
                return tags?.Tags ?? [];
            }
            
            logger.LogWarning("Failed to analyze note for tags. Status Code {StatusCode}", response.StatusCode);
            return [];
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error analyzing note for tags");
            return[];
        }
    }
}