using System;
using System.Data;
using System.Data.SqlClient;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class Connection : IConnection
    {
        private IDbConnection _connection;
        private IDbTransaction _transaction;

        public Connection(string connectionString) => _connection = new SqlConnection(connectionString);

        public string ConnectionString
        {
            get => _connection.ConnectionString;
            set
            {
                _connection.ConnectionString = value;
            }
        }

        public int ConnectionTimeout => _connection.ConnectionTimeout;

        public string Database => _connection.Database;

        public ConnectionState State => _connection.State;

        public IDbTransaction GetTransaction(bool beginTransaction)
        {
            if (_transaction is not null) return _transaction;

            if (_connection.State != ConnectionState.Open) _connection.Open();

            if(beginTransaction)
            {
                _transaction = _connection.BeginTransaction();
            }
            return _transaction;
        }

        public IDbTransaction BeginTransaction()
        {
            return _connection.BeginTransaction();
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            return _connection.BeginTransaction(il);
        }

        public void ChangeDatabase(string databaseName)
        {
            _connection.ChangeDatabase(databaseName);
        }

        public void Close()
        {
            _connection.Close();
        }

        public IDbCommand CreateCommand()
        {
            return _connection.CreateCommand();
        }

        public void Dispose()
        {
            if (_transaction is not null)
            {
                _transaction.Connection?.Close();
                _transaction.Connection?.Dispose();
                _transaction.Dispose();
            }
            _connection.Dispose();
        }

        public void Open()
        {
            _connection.Open();
        }

        public void Commit()
        {
            _transaction?.Commit();
            _transaction = default;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction = default;
        }

    }
}

