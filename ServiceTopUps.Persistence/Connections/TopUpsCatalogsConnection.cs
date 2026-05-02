using System;
using System.Data;
using System.Data.SqlClient;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class TopUpsCatalogsConnection : Connection, ITopUpsCatalogsConnection
    {
        public TopUpsCatalogsConnection(string connectionString) : base(connectionString)
        {

        }
    }
}

