using System.Runtime.InteropServices;
using System.Windows.Interop;
using ClipboardPlus.Core;
namespace ClipboardPlus.Platform;
public sealed class WindowsClipboardMonitor : IClipboardMonitor
{
    private const int WmClipboardUpdate = 0x031D; private HwndSource? _source; public event EventHandler<string>? TextCopied;
    public void Start() { if (_source is not null) return; var parameters = new HwndSourceParameters("ClipboardPlusListener") { Width = 0, Height = 0, WindowStyle = unchecked((int)0x80000000) }; _source = new HwndSource(parameters); _source.AddHook(WndProc); if (!AddClipboardFormatListener(_source.Handle)) throw new InvalidOperationException("Unable to register clipboard listener."); }
    public void Stop() { if (_source is null) return; RemoveClipboardFormatListener(_source.Handle); _source.RemoveHook(WndProc); _source.Dispose(); _source = null; }
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) { if (msg == WmClipboardUpdate) { try { if (System.Windows.Clipboard.ContainsText()) TextCopied?.Invoke(this, System.Windows.Clipboard.GetText()); } catch (ExternalException) { } handled = true; } return IntPtr.Zero; }
    public void Dispose() => Stop();
    [DllImport("user32.dll", SetLastError = true)] private static extern bool AddClipboardFormatListener(IntPtr hwnd);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
}
