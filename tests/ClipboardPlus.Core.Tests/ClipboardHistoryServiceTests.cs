using ClipboardPlus.Core;
namespace ClipboardPlus.Core.Tests;
public sealed class ClipboardHistoryServiceTests
{
    [Fact] public async Task RejectsEmptyAndOverlongText() { var store = new FakeStore(); var service = new ClipboardHistoryService(store); Assert.False(await service.RecordAsync("")); Assert.False(await service.RecordAsync(new string('x', 100001))); }
    private sealed class FakeStore : IClipboardHistoryStore { public Task InitializeAsync(CancellationToken c = default) => Task.CompletedTask; public Task<bool> AddAsync(string c, CancellationToken t = default) => Task.FromResult(true); public Task<IReadOnlyList<ClipboardEntry>> GetRecentAsync(int l = 500, CancellationToken c = default) => Task.FromResult<IReadOnlyList<ClipboardEntry>>([]); }
}
