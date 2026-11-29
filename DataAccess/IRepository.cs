using System.Collections.Generic;
using System.Data.SqlClient;

namespace Stock_Forgeeee.DataAccess
{
    public interface ISoftDeletable
    {
        bool IsActive { get; set; }
    }

    public interface IRepository<T> where T : class
    {
        IList<T> GetAll();
        T GetById(int id);
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }

    public interface ITransactionalRepository<T> : IRepository<T> where T : class
    {
        T GetById(int id, SqlConnection connection, SqlTransaction transaction);
        int Add(T entity, SqlConnection connection, SqlTransaction transaction);
        bool Update(T entity, SqlConnection connection, SqlTransaction transaction);
        bool Delete(int id, SqlConnection connection, SqlTransaction transaction);
    }

    public interface ISoftDeleteRepository<T> : ITransactionalRepository<T> where T : class
    {
        IList<T> GetAllActive();
        bool SetActiveStatus(int id, bool isActive);
    }
}
