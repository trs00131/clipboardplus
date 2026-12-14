namespace ClipboardPlus.Core;
public interface IClipboardMonitor : IDisposable { event EventHandler<string>? TextCopied; void Start(); void Stop(); }
