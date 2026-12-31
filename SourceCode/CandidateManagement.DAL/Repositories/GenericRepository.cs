using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using CandidateManagement.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.DAL.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly CandidatesDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(CandidatesDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual IReadOnlyList<T> GetAll()
    {
        return DbSet.AsNoTracking().ToList();
    }

    public virtual T? GetById(params object[] keyValues)
    {
        return DbSet.Find(keyValues);
    }

    public virtual IReadOnlyList<T> Find(Expression<Func<T, bool>> predicate)
    {
        return DbSet.AsNoTracking().Where(predicate).ToList();
    }

    public virtual void Add(T entity)
    {
        DbSet.Add(entity);
    }

    public virtual void Update(T entity)
    {
        DbSet.Update(entity);
    }

    public virtual void Remove(T entity)
    {
        DbSet.Remove(entity);
    }

    public virtual void RemoveRange(IEnumerable<T> entities)
    {
        DbSet.RemoveRange(entities);
    }
}
