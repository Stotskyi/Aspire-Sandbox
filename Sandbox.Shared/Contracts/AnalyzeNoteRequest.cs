namespace Sandbox.Shared.Contracts;

public record AnalyzeNoteRequest(Guid NoteId, string Title, string Content);