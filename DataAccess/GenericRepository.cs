using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Stock_Forgeeee.DataAccess
{
    public class GenericRepository<T> : ITransactionalRepository<T> where T : class
    {
        protected readonly DatabaseService Db;
        protected readonly ISqlEntityMapper<T> Mapper;

        protected string ConnectionString
        {
            get { return Db.ConnectionString; }
        }

        public GenericRepository(ISqlEntityMapper<T> mapper)
            : this(new DatabaseService(), mapper)
        {
        }

        public GenericRepository(string connectionString, ISqlEntityMapper<T> mapper)
            : this(new DatabaseService(connectionString), mapper)
        {
        }

        public GenericRepository(DatabaseService databaseService, ISqlEntityMapper<T> mapper)
        {
            Db = databaseService ?? throw new ArgumentNullException("databaseService");
            Mapper = mapper ?? throw new ArgumentNullException("mapper");
        }

        public virtual IList<T> GetAll()
        {
            return Db.ExecuteReader(
                Mapper.SelectAllSql,
                Mapper.Map,
                operationName: GetType().Name + ".GetAll");
        }

        public virtual IList<T> GetAllActive()
        {
            var softDeleteMapper = Mapper as ISoftDeleteSqlEntityMapper<T>;
            string sql = softDeleteMapper != null ? softDeleteMapper.SelectActiveSql : Mapper.SelectAllSql;
            return Db.ExecuteReader(
                sql,
                Mapper.Map,
                operationName: GetType().Name + ".GetAllActive");
        }

        public virtual T GetById(int id)
        {
            return GetById(id, null, null);
        }

        public virtual T GetById(int id, SqlConnection connection, SqlTransaction transaction)
        {
            return Db.ExecuteSingle(
                Mapper.SelectByIdSql,
                Mapper.Map,
                cmd => cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id,
                connection,
                transaction,
                GetType().Name + ".GetById");
        }

        public virtual int Add(T entity)
        {
            return Add(entity, null, null);
        }

        public virtual int Add(T entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            object result = Db.ExecuteScalar(
                Mapper.InsertSql,
                cmd => Mapper.AddInsertParameters(cmd, entity),
                connection,
                transaction,
                GetType().Name + ".Add");

            if (result == null || result == DBNull.Value)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Unknown,
                    "The insert command did not return a generated identifier.");
            }

            return Convert.ToInt32(result);
        }

        public virtual bool Update(T entity)
        {
            return Update(entity, null, null);
        }

        public virtual bool Update(T entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            int affected = Db.ExecuteNonQuery(
                Mapper.UpdateSql,
                cmd => Mapper.AddUpdateParameters(cmd, entity),
                connection,
                transaction,
                GetType().Name + ".Update");

            return affected > 0;
        }

        public virtual bool Delete(int id)
        {
            return Delete(id, null, null);
        }

        public virtual bool Delete(int id, SqlConnection connection, SqlTransaction transaction)
        {
            int affected = Db.ExecuteNonQuery(
                Mapper.DeleteSql,
                cmd => cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id,
                connection,
                transaction,
                GetType().Name + ".Delete");

            return affected > 0;
        }

        public virtual bool SetActiveStatus(int id, bool isActive)
        {
            return SetActiveStatus(id, isActive, null, null);
        }

        public virtual bool SetActiveStatus(int id, bool isActive, SqlConnection connection, SqlTransaction transaction)
        {
            var softDeleteMapper = Mapper as ISoftDeleteSqlEntityMapper<T>;
            if (softDeleteMapper == null)
            {
                throw new NotSupportedException(typeof(T).Name + " does not support IsActive soft-delete status.");
            }

            int affected = Db.ExecuteNonQuery(
                softDeleteMapper.SetActiveStatusSql,
                cmd =>
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                },
                connection,
                transaction,
                GetType().Name + ".SetActiveStatus");

            return affected > 0;
        }
    }
}
