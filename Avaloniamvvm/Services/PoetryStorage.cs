using System.Collections.Generic;
using System.Threading.Tasks;
using Avaloniamvvm.Helpers;
using Avaloniamvvm.Models;
using SQLite;

namespace Avaloniamvvm.Services;

public class PoetryStorage : IPoetryStorage
{
    public const string DBName = "poetrydb.sqlite3";
    public static readonly string PoetryDbPath = PathHelper.GetLocalFilePath(DBName);

    private SQLiteAsyncConnection? _connection;

    private SQLiteAsyncConnection connection => _connection ??= new SQLiteAsyncConnection(PoetryDbPath);

    public async Task CreateTableAsync()
    {
        await connection.CreateTableAsync<Poetry>();
    }

    public async Task InsertAsync(Poetry poetry)
    {
        await connection.InsertAsync(poetry);
    }

    public async Task<IList<Poetry>> ListAsync() => await connection.Table<Poetry>().ToListAsync();


    public async Task<IList<Poetry>> QueryAsync(string keyword)
    {
        return await connection.Table<Poetry>()
            .Where(p => p.Name.Contains(keyword))
            .ToListAsync();
    }
}