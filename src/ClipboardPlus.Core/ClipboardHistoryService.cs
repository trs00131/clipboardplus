namespace ClipboardPlus.Core;
public sealed class ClipboardHistoryService(IClipboardHistoryStore store)
{
    private string? _lastContent;
    public Task InitializeAsync(CancellationToken cancellationToken = default) => store.InitializeAsync(cancellationToken);
    public async Task<bool> RecordAsync(string content, CancellationToken cancellationToken = default)
    { if (string.IsNullOrWhiteSpace(content) || content.Length > 100000 || content == _lastContent) return false; var saved = await store.AddAsync(content, cancellationToken); if (saved) _lastContent = content; return saved; }
    public Task<IReadOnlyList<ClipboardEntry>> GetRecentAsync(int limit = 500, CancellationToken cancellationToken = default) => store.GetRecentAsync(limit, cancellationToken);
}
