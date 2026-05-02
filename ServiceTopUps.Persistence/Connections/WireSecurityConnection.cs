using System;
using ServiceTopUps.Core.Application.DataAccess.Connections;

namespace ServiceTopUps.Persistence.Connections
{
	public class WireSecurityConnection : Connection, IWireSecurityConnection
	{
		public WireSecurityConnection(string connectionString) : base(connectionString)
		{
		}
	}
}

