using SQLite;
using ButceTakip.Models;

namespace ButceTakip.Data;

public class ButceDatabase
{
    SQLiteAsyncConnection Database;

    async Task Init()
    {
        if (Database is not null) return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "ButceTakip.db3");
        Database = new SQLiteAsyncConnection(dbPath, 
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await Database.CreateTableAsync<Islem>();
    }

 
    public async Task<List<Islem>> GetIslemlerAsync()
    {
        await Init();
        return await Database.Table<Islem>().OrderByDescending(x => x.Tarih).ToListAsync();
    }


    public async Task<int> SaveIslemAsync(Islem islem)
    {
        await Init();
        if (islem.Id != 0) return await Database.UpdateAsync(islem);
        return await Database.InsertAsync(islem);
    }
    
    
    public async Task<int> DeleteIslemAsync(Islem islem)
    {
        await Init();
        return await Database.DeleteAsync(islem);
    }
}