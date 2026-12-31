using CandidateManagement.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CandidateManagement.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CandidatesDbContext _context;
    private IDbContextTransaction? _currentTransaction;
    private bool _disposed;

    public UnitOfWork(CandidatesDbContext context)
    {
        _context = context;
        Candidates = new CandidateRepository(_context);
        Skills = new SkillRepository(_context);
        Jobs = new JobRepository(_context);
    }

    public ICandidateRepository Candidates { get; }
    public ISkillRepository Skills { get; }
    public IJobRepository Jobs { get; }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public void BeginTransaction()
    {
        if (_currentTransaction == null)
        {
            _currentTransaction = _context.Database.BeginTransaction();
        }
    }

    public void CommitTransaction()
    {
        if (_currentTransaction != null)
        {
            _currentTransaction.Commit();
            _currentTransaction.Dispose();
            _currentTransaction = null;
        }
    }

    public void RollbackTransaction()
    {
        if (_currentTransaction != null)
        {
            _currentTransaction.Rollback();
            _currentTransaction.Dispose();
            _currentTransaction = null;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
            _disposed = true;
        }
    }
}

public class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly DbContextOptions<CandidatesDbContext> _options;

    public UnitOfWorkFactory(string connectionString)
    {
        var builder = new DbContextOptionsBuilder<CandidatesDbContext>();
        builder.UseSqlServer(connectionString);
        _options = builder.Options;
    }

    public IUnitOfWork Create()
    {
        var context = new CandidatesDbContext(_options);
        return new UnitOfWork(context);
    }
}
