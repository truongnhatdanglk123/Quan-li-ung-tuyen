using System;

namespace CandidateManagement.DAL.Repositories;

public interface IUnitOfWork : IDisposable
{
    ICandidateRepository Candidates { get; }
    ISkillRepository Skills { get; }
    IJobRepository Jobs { get; }

    int SaveChanges();
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
}

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
