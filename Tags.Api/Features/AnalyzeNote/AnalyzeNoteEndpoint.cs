using Microsoft.AspNetCore.Mvc;
using Sandbox.Shared.Contracts;
using Tags.Api.Data;

namespace Tags.Api.Features.AnalyzeNote;

internal static class AnalyzeNoteEndpoint
{
    public static async Task<IResult> AnalyzeNote([FromBody] AnalyzeNoteRequest request, TagsDbContext dbContext,
        ILogger<Program> logger)
    {
        try
        {
            var tags = AnalyzeContentForTags(request.Title, request.Content);

            var tagEntities = tags.Select(tag => new Tag
            {
                Id = Guid.NewGuid(),
                Name = tag.Name,
                Color = tag.Color,
                NoteId = request.NoteId,
                CreatedAtUtc = DateTime.UtcNow
            }).ToList();
            
            dbContext.Tags.AddRange(tagEntities);

            await dbContext.SaveChangesAsync();
            
            var response = new AnalyzeNoteResponse(request.NoteId, tags);
            return Results.Ok(response);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error analyzing note {NoteId}", request.NoteId);
            return Results.Problem("An error occured while analyzing the note");
        }
    }

    private static List<TagResponse> AnalyzeContentForTags(string title, string content)
    {
        var tags = new List<TagResponse>();
        var allText = $"{title} {content}".ToLowerInvariant();

        var tagKeywords = new Dictionary<string, (string name, string color)>
        {
            { "work", ("Work", "#3B82F6") }
        };

        foreach (var keyword in tagKeywords)
        {
            if (allText.Contains(keyword.Key))
            {
                tags.Add(new TagResponse(Guid.NewGuid(), keyword.Value.name, keyword.Value.color, DateTime.UtcNow));
            }
        }

        if (!tags.Any())
        {
            tags.Add(new TagResponse(new Guid(), "general", "#000000", DateTime.UtcNow));
        }

        return tags;
    }
}