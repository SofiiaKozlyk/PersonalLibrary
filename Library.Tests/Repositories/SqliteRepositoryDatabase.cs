using ClassLibrary;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests.Repositories;

internal sealed class SqliteRepositoryDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;

    public IDbContextFactory<ApplicationContext> ContextFactory => _contextFactory;

    public SqliteRepositoryDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseSqlite(_connection)
            .Options;
        _contextFactory = new SqliteContextFactory(options);

        using var db = _contextFactory.CreateDbContext();
        db.Database.EnsureCreated();
    }

    public void Seed(Action<ApplicationContext> seed)
    {
        using var db = _contextFactory.CreateDbContext();
        seed(db);
        db.SaveChanges();
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private sealed class SqliteContextFactory(DbContextOptions<ApplicationContext> options)
        : IDbContextFactory<ApplicationContext>
    {
        public ApplicationContext CreateDbContext() => new(options);

        public Task<ApplicationContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(CreateDbContext());
        }
    }
}
