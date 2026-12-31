using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace CandidateManagement.DAL.Repositories;

public interface IGenericRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    T? GetById(params object[] keyValues);
    IReadOnlyList<T> Find(Expression<Func<T, bool>> predicate);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}
