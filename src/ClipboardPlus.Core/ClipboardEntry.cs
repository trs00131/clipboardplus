namespace ClipboardPlus.Core;
public sealed record ClipboardEntry(long Id, string Content, DateTimeOffset CreatedAt, bool IsFavorite);
