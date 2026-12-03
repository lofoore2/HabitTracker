using HabitTracker.Core;
using SQLite;

namespace HabitTracker.Data;

public class SqliteHabitRepository : IHabitRepository
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    
    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        await _initLock.WaitAsync();
        try
        {
            if (_database is not null)
                return _database;

            var connection = new SQLiteAsyncConnection(DatabaseConstants.DatabasePath, DatabaseConstants.Flags);
            await connection.CreateTableAsync<Habit>();
            _database = connection;      
            return _database;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<IReadOnlyList<Habit>> GetAllAsync()
    {
        try
        {
            var db = await GetConnectionAsync();
            return await db.Table<Habit>().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage, HabitTexts.LoadFailed, inner: ex);
        }
    }

    public async Task<Habit?> GetByIdAsync(int id)
    {
        try
        {
            var db = await GetConnectionAsync();
            return await db.FindAsync<Habit>(id);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage, HabitTexts.LoadFailed, inner: ex);
        }
    }

    public async Task<int> InsertAsync(Habit habit)
    {
        try
        {
            var db = await GetConnectionAsync();
            await db.InsertAsync(habit);
            return habit.Id;
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage, HabitTexts.SaveFailed, inner: ex);
        }
    }

    public async Task UpdateAsync(Habit habit)
    {
        try
        {
            var db = await GetConnectionAsync();
            int rows = await db.UpdateAsync(habit);
            if (rows == 0)
                throw new HabitException(HabitErrorKind.NotFound, HabitTexts.NotFound);
        }
        catch (HabitException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage, HabitTexts.SaveFailed, inner: ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var db = await GetConnectionAsync();
            await db.DeleteAsync<Habit>(id);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage, HabitTexts.SaveFailed, inner: ex);
        }
    }
}