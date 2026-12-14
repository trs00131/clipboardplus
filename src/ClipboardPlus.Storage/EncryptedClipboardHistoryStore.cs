using System.Security.Cryptography;
using System.Text;
using ClipboardPlus.Core;
using Microsoft.Data.Sqlite;

namespace ClipboardPlus.Storage;
public sealed class EncryptedClipboardHistoryStore(string dataDirectory) : IClipboardHistoryStore
{
    private readonly string _databasePath = Path.Combine(dataDirectory, "clipboardplus.db");
    private readonly string _keyPath = Path.Combine(dataDirectory, "encryption.key");
    private byte[]? _key;
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(dataDirectory); _key = LoadOrCreateKey();
        await using var connection = new SqliteConnection($"Data Source={_databasePath}"); await connection.OpenAsync(cancellationToken);
        var command = connection.CreateCommand(); command.CommandText = "CREATE TABLE IF NOT EXISTS ClipboardHistory (Id INTEGER PRIMARY KEY AUTOINCREMENT, Content BLOB NOT NULL, Nonce BLOB NOT NULL, AuthenticationTag BLOB NOT NULL, CreatedAt TEXT NOT NULL, IsFavorite INTEGER NOT NULL DEFAULT 0); CREATE INDEX IF NOT EXISTS IX_ClipboardHistory_CreatedAt ON ClipboardHistory(CreatedAt DESC);"; await command.ExecuteNonQueryAsync(cancellationToken);
    }
    public async Task<bool> AddAsync(string content, CancellationToken cancellationToken = default)
    {
        if (_key is null) throw new InvalidOperationException("Store is not initialized.");
        var plaintext = Encoding.UTF8.GetBytes(content); var nonce = RandomNumberGenerator.GetBytes(12); var ciphertext = new byte[plaintext.Length]; var tag = new byte[16];
        try { using var aes = new AesGcm(_key, tag.Length); aes.Encrypt(nonce, plaintext, ciphertext, tag); } finally { CryptographicOperations.ZeroMemory(plaintext); }
        await using var connection = new SqliteConnection($"Data Source={_databasePath}"); await connection.OpenAsync(cancellationToken); var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO ClipboardHistory(Content, Nonce, AuthenticationTag, CreatedAt) SELECT $content, $nonce, $tag, $created WHERE NOT EXISTS (SELECT 1 FROM ClipboardHistory WHERE Content = $content);";
        command.Parameters.AddWithValue("$content", ciphertext); command.Parameters.AddWithValue("$nonce", nonce); command.Parameters.AddWithValue("$tag", tag); command.Parameters.AddWithValue("$created", DateTimeOffset.UtcNow.ToString("O"));
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }
    public async Task<IReadOnlyList<ClipboardEntry>> GetRecentAsync(int limit = 500, CancellationToken cancellationToken = default)
    {
        if (_key is null) throw new InvalidOperationException("Store is not initialized."); await using var connection = new SqliteConnection($"Data Source={_databasePath}"); await connection.OpenAsync(cancellationToken); var command = connection.CreateCommand(); command.CommandText = "SELECT Id, Content, Nonce, AuthenticationTag, CreatedAt, IsFavorite FROM ClipboardHistory ORDER BY CreatedAt DESC LIMIT $limit"; command.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 500));
        var result = new List<ClipboardEntry>(); await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) { var ciphertext = (byte[])reader[1]; var nonce = (byte[])reader[2]; var tag = (byte[])reader[3]; var plaintext = new byte[ciphertext.Length]; try { using var aes = new AesGcm(_key, tag.Length); aes.Decrypt(nonce, ciphertext, tag, plaintext); result.Add(new ClipboardEntry(reader.GetInt64(0), Encoding.UTF8.GetString(plaintext), DateTimeOffset.Parse(reader.GetString(4)), reader.GetInt64(5) != 0)); } finally { CryptographicOperations.ZeroMemory(plaintext); } }
        return result;
    }
    private byte[] LoadOrCreateKey()
    {
        if (File.Exists(_keyPath)) return ProtectedData.Unprotect(File.ReadAllBytes(_keyPath), null, DataProtectionScope.CurrentUser);
        var key = RandomNumberGenerator.GetBytes(32); var protectedKey = ProtectedData.Protect(key, null, DataProtectionScope.CurrentUser); File.WriteAllBytes(_keyPath, protectedKey); CryptographicOperations.ZeroMemory(protectedKey); return key;
    }
}
