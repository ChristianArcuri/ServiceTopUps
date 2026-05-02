using System;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface IBundlesRepository : IRepository<Bundle>
	{
		Task<BundleType> TypeAsync(int bundleTypeId);
	}
}

