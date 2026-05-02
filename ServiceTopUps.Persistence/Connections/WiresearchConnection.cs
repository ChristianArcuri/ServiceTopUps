using System;
using System.Data;
using System.Data.SqlClient;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class WiresearchConnection : Connection, IWiresearchConnection
    {
		public WiresearchConnection(string connectionString) : base(connectionString)
		{
		}
    }
}

