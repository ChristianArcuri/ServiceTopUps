using System;
using System.Data;
using System.Data.SqlClient;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class TopUpsTransactionalConnection : Connection, ITopUpsTransactionalConnection
    {
        public TopUpsTransactionalConnection(string connectionString) : base(connectionString)
        {
        }
    }
}

