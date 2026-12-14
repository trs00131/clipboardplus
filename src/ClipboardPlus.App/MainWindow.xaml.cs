using System.Windows;
using System.IO;
using ClipboardPlus.Core;
using ClipboardPlus.Platform;
using ClipboardPlus.Storage;
namespace ClipboardPlus.App;
public partial class MainWindow : Window
{
    private readonly ClipboardHistoryService _history;
    private readonly WindowsClipboardMonitor _monitor;
    public MainWindow()
    {
        InitializeComponent();
        var store = new EncryptedClipboardHistoryStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClipboardPlus"));
        _history = new ClipboardHistoryService(store); _monitor = new WindowsClipboardMonitor(); _monitor.TextCopied += OnTextCopied; Loaded += OnLoaded; Closed += OnClosed;
    }
    private async void OnLoaded(object sender, RoutedEventArgs e) { try { await _history.InitializeAsync(); _monitor.Start(); await RefreshAsync(); } catch (Exception ex) { MessageBox.Show("ClipboardPlus could not start safely.", "ClipboardPlus", MessageBoxButton.OK, MessageBoxImage.Error); System.Diagnostics.Debug.WriteLine(ex.GetType().Name); } }
    private async void OnTextCopied(object? sender, string text) { try { if (await _history.RecordAsync(text)) await RefreshAsync(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.GetType().Name); } }
    private async Task RefreshAsync() => HistoryList.ItemsSource = await _history.GetRecentAsync();
    private void OnClosed(object? sender, EventArgs e) => _monitor.Dispose();
}
