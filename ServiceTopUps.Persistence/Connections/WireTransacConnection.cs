using System;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class WireTransacConnection : Connection, IWireTransacConnection
    {
		public WireTransacConnection(string connectionString) : base(connectionString)
		{
		}
	}
}

