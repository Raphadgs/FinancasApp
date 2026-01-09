using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domian.Interfaces.Repositories
{
    /// <summary>
    /// Repositório genérico base para operações CRUD.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        List<TEntity> GetAll();
        TEntity? GetById(Guid id);
    }
}
