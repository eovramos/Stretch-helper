using SQLite;

namespace StretchHelper.Data;

public class MusclePointRecord
{
    [PrimaryKey]
    public string Name { get; set; } = "";
    public int DailyPoints  { get; set; }
    public int WeeklyPoints { get; set; }
    public int MonthlyPoints { get; set; }
}

public class PointsDatabase
{
    private readonly SQLiteAsyncConnection m_db;

    public PointsDatabase()
    {
        string path = Path.Combine(FileSystem.AppDataDirectory, "points.db3");
        m_db = new SQLiteAsyncConnection(path);
        Task.Run(() => m_db.CreateTableAsync<MusclePointRecord>()).Wait();
    }

    public Task<List<MusclePointRecord>> LoadAllAsync()
        => m_db.Table<MusclePointRecord>().ToListAsync();

    public Task SaveAsync(string name, int daily, int weekly, int monthly)
        => m_db.InsertOrReplaceAsync(new MusclePointRecord
        {
            Name          = name,
            DailyPoints   = daily,
            WeeklyPoints  = weekly,
            MonthlyPoints = monthly,
        });
}
