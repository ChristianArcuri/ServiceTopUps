using System;
using System.Data;

namespace ServiceTopUps.Core.Application.DataAccess.Connections
{
	public interface IConnection : IDbConnection
    {
        IDbTransaction GetTransaction(bool beginTransaction);
        void Commit();
        void Rollback();
    }
}

