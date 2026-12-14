namespace ClipboardPlus.Core;
public interface IClipboardHistoryStore { Task InitializeAsync(CancellationToken cancellationToken = default); Task<bool> AddAsync(string content, CancellationToken cancellationToken = default); Task<IReadOnlyList<ClipboardEntry>> GetRecentAsync(int limit = 500, CancellationToken cancellationToken = default); }
