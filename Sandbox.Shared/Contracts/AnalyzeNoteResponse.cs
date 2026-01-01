namespace Sandbox.Shared.Contracts;

public record AnalyzeNoteResponse(Guid NoteId, List<TagResponse> Tags);