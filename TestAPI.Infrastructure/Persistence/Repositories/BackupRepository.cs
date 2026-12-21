using IronNet.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Dac;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class BackupRepository : AsyncRepository<ApplicationDbContext, Backup, Guid>, IBackupRepository
{
    private readonly ApplicationDbContext _context;

    public BackupRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task BackupDatabaseAsync(string filePath, CancellationToken cancellationToken = default)
    {
        // Read the connection details from the active DbContext.
        string connectionString = _context.Database.GetConnectionString()!;
        string databaseName = _context.Database.GetDbConnection().Database;

        // Export schema and data as a .bacpac file on the application's machine.
        // DacFx is synchronous, so it runs on a background thread and is awaited until the file is fully written.
        await Task.Run(() =>
        {
            DacServices services = new(connectionString);
            services.ExportBacpac(filePath, databaseName, cancellationToken: cancellationToken);
        }, cancellationToken);
    }
}