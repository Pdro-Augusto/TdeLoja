using SQLite;
using TdeLoja.Models;

namespace TdeLoja.Data;

public class DatabaseContext
{
    private const string NomeBanco = "TdeLoja.db3";
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<SQLiteAsyncConnection> GetAsync()
    {
        if (_db != null) return _db;

        await _lock.WaitAsync();
        try
        {
            if (_db != null) return _db;

            var caminho = Path.Combine(FileSystem.AppDataDirectory, NomeBanco);
            var db = new SQLiteAsyncConnection(caminho,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await db.CreateTableAsync<Cliente>();
            await db.CreateTableAsync<Produto>();
            await db.CreateTableAsync<Compra>();
            await db.CreateTableAsync<ItemCompra>();

            _db = db;
            return _db;
        }
        finally { _lock.Release(); }
    }
}
